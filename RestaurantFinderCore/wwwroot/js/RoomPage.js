const roomContainer = document.querySelector(".DiningRoomContainer");

const roomID = Number(roomContainer.dataset.roomId);
const currentUserID = Number(roomContainer.dataset.userId);

const chatForm = document.getElementById("ChatForm");
const chatMessages = document.getElementById("ChatMessages");
const messageInput = document.getElementById("MessageInput");
const sendMessageButton = document.getElementById("SendMessageButton");
const connectionStatus = document.getElementById("ConnectionStatus");
const chatStatus = document.getElementById("ChatStatus");

const participantList = document.getElementById("ParticipantList");
const participantCount = document.getElementById("ParticipantCount");
const maxParticipants = Number(roomContainer.dataset.maxParticipants);

const reactionRequests = new Set();
const reactionRefreshVersions = new Map();

let participantRefreshVersion = 0;

const antiForgeryToken = chatForm.querySelector(
    'input[name="__RequestVerificationToken"]'
).value;

const reactionIcons = {
    Like: "bi-hand-thumbs-up",
    Love: "bi-heart",
    Favorite: "bi-star",
    Fire: "bi-fire",
    Agree: "bi-check-circle",
    Disagree: "bi-hand-thumbs-down"
};

let isSending = false;
let isSubscribed = false;

const realtime = AblyPubSub.createClient({
    authUrl: roomContainer.dataset.tokenUrl
});

const channel = realtime.channels.get(
    `groupdining:room:${roomID}`
);

function UpdateConnectionStatus() {

    const state = realtime.connection.state;

    connectionStatus.textContent =
        state.charAt(0).toUpperCase() + state.slice(1);

    sendMessageButton.disabled =
        state !== "connected" || !isSubscribed || isSending;

}

realtime.connection.on(UpdateConnectionStatus);

async function InitializeRoom() {

    try {

        await channel.subscribe("message-sent", function (event) {

            const message = typeof event.data === "string"
                ? JSON.parse(event.data)
                : event.data;

            AppendMessage(message);

        });

        isSubscribed = true;

        UpdateConnectionStatus();
        ScrollToBottom();

        await InitializePresence();

    } catch (error) {

        connectionStatus.textContent = "Connection Failed";
        chatStatus.textContent = "Unable to connect to room";

        console.error(error);

    }

}

chatForm.addEventListener("submit", async function (event) {

    event.preventDefault();

    const content = messageInput.value.trim();

    if (!content || isSending) {
        return;
    }

    isSending = true;
    chatStatus.textContent = "";

    UpdateConnectionStatus();

    try {

        const response = await fetch(roomContainer.dataset.messageUrl, {

            method: "POST",

            headers: {
                "Content-Type": "application/json",
                "RequestVerificationToken": antiForgeryToken
            },

            body: JSON.stringify({
                content: content
            })

        });

        if (!response.ok || response.redirected) {
            throw new Error("Unable to send message");
        }

        const message = await response.json();

        AppendMessage(message);

        if (messageInput.value.trim() === content) {
            messageInput.value = "";
        }

        if (response.headers.get("X-Realtime-Status") === "failed") {
            chatStatus.textContent =
                "Message saved but realtime delivery failed";
        }

    } catch (error) {

        chatStatus.textContent = "Unable to send message";

        console.error(error);

    } finally {

        isSending = false;

        UpdateConnectionStatus();

        messageInput.focus();

    }

});

function AppendMessage(message) {

    if (chatMessages.querySelector(
        `[data-message-id="${message.messageID}"]`
    )) {
        return;
    }

    const isOwnMessage = message.userID === currentUserID;

    const messageElement = document.createElement("div");

    messageElement.className = isOwnMessage
        ? "ChatMessage OwnMessage"
        : "ChatMessage";

    messageElement.dataset.messageId = message.messageID;

    const header = document.createElement("div");
    header.className = "MessageHeader";

    const username = document.createElement("strong");
    username.textContent = isOwnMessage ? "You" : message.username;

    const time = document.createElement("span");

    time.dataset.sentAt = message.sentAt;
    time.textContent = FormatMessageTime(message.sentAt);

    header.append(username, time);

    const content = document.createElement("div");

    content.className = "MessageContent";
    content.textContent = message.content;

    const reactions = document.createElement("div");
    reactions.className = "MessageReactions";

    const addReactionButton = document.createElement("button");

    addReactionButton.type = "button";
    addReactionButton.className = "AddReactionButton";
    addReactionButton.title = "Add Reaction";
    addReactionButton.setAttribute("aria-label", "Add Reaction");

    const addIcon = document.createElement("i");
    addIcon.className = "bi bi-plus-lg";

    addReactionButton.appendChild(addIcon);
    reactions.appendChild(addReactionButton);

    const reactionMenu = document.createElement("div");

    reactionMenu.className = "ReactionMenu";
    reactionMenu.hidden = true;

    for (const [type, icon] of Object.entries(reactionIcons)) {

        const button = document.createElement("button");

        button.type = "button";
        button.dataset.reaction = type;
        button.title = type;
        button.setAttribute("aria-label", type);

        const reactionIcon = document.createElement("i");
        reactionIcon.className = `bi ${icon}`;

        button.appendChild(reactionIcon);
        reactionMenu.appendChild(button);

    }

    messageElement.append(
        header,
        content,
        reactions,
        reactionMenu
    );

    chatMessages.appendChild(messageElement);

    ScrollToBottom();

}

function FormatMessageTime(sentAt) {

    return new Date(sentAt).toLocaleTimeString([], {
        hour: "numeric",
        minute: "2-digit"
    });

}

function ScrollToBottom() {

    chatMessages.scrollTop = chatMessages.scrollHeight;

}

document.querySelectorAll("[data-sent-at]").forEach(function (element) {

    element.textContent = FormatMessageTime(element.dataset.sentAt);

});

document.getElementById("CopyCodeButton").addEventListener(
    "click", async function () {

        try {

            const roomCode = document.getElementById("RoomCode")
                .textContent.trim();

            await navigator.clipboard.writeText(roomCode);

            chatStatus.textContent = "Room code copied";

        } catch (error) {

            chatStatus.textContent = "Unable to copy room code";

        }

    }
);

chatMessages.addEventListener("click", async function (event) {

    const button = event.target.closest("button");

    if (!button) {
        return;
    }

    const message = button.closest(".ChatMessage");

    if (!message) {
        return;
    }

    const reactionMenu = message.querySelector(".ReactionMenu");

    if (button.classList.contains("AddReactionButton")) {

        reactionMenu.hidden = !reactionMenu.hidden;

        return;

    }

    const reactionType = button.dataset.reaction;

    if (!reactionType) {
        return;
    }

    const messageID = Number(message.dataset.messageId);

    if (reactionRequests.has(messageID)) {
        return;
    }

    const existingReaction = message.querySelector(`.MessageReactions button[data-reaction="${reactionType}"]`);

    const isReacted = existingReaction?.classList.contains("ActiveReaction") ?? false;

    reactionRequests.add(messageID);

    chatStatus.textContent = "";

    try {

        const response = await fetch(roomContainer.dataset.reactionsUrl, {

            method: "PUT",

            headers: {
                "Content-Type": "application/json",
                "RequestVerificationToken": antiForgeryToken
            },

            body: JSON.stringify({
                messageID: messageID,
                reactionType: reactionType,
                isReacted: !isReacted
            })

        });

        if (!response.ok || response.redirected) {
            throw new Error("Unable to update reaction");
        }

        reactionMenu.hidden = true;

        try {

            await RefreshMessageReactions(messageID);

            if (response.headers.get("X-Realtime-Status") === "failed") {
                chatStatus.textContent = "Reaction saved but realtime delivery failed";
            }

        } catch (error) {

            chatStatus.textContent = "Reaction saved but unable to refresh";

            console.error(error);

        }

    } catch (error) {

        chatStatus.textContent = "Unable to update reaction";

        console.error(error);

    } finally {

        reactionRequests.delete(messageID);

    }

});

async function InitializePresence() {

    try {

        await channel.presence.subscribe(function () {

            RefreshParticipants();

        });

        await channel.presence.enter();

        await RefreshParticipants();

        setInterval(RefreshParticipants, 15000);

    } catch (error) {

        console.error("Unable to initialize presence", error);

    }

}

async function RefreshParticipants() {

    if (realtime.connection.state !== "connected") {
        return;
    }

    const version = ++participantRefreshVersion;

    try {

        const response = await fetch(roomContainer.dataset.participantsUrl, {
            cache: "no-store"
        });

        if (!response.ok || response.redirected) {
            throw new Error("Unable to retrieve participants");
        }

        const participants = await response.json();
        const presenceMembers = await channel.presence.get();

        const onlineUsers = new Set(
            presenceMembers.map(member => Number(member.clientId))
        );

        if (version !== participantRefreshVersion) {
            return;
        }

        RenderParticipants(participants, onlineUsers);

    } catch (error) {

        console.error(error);

    }

}

function RenderParticipants(participants, onlineUsers) {

    participantList.replaceChildren();

    for (const participant of participants) {

        const isOnline = onlineUsers.has(participant.userID);

        const element = document.createElement("div");

        element.className = "Participant";
        element.dataset.userId = participant.userID;

        const iconContainer = document.createElement("div");
        iconContainer.className = "ParticipantIcon";

        const icon = document.createElement("i");
        icon.className = "bi bi-person-circle";

        const indicator = document.createElement("span");

        indicator.className = isOnline
            ? "PresenceIndicator Online"
            : "PresenceIndicator Offline";

        indicator.title = isOnline ? "Online" : "Offline";

        iconContainer.append(icon, indicator);

        const username = document.createElement("span");

        username.textContent = participant.userID === currentUserID
            ? "You"
            : participant.username;

        element.append(iconContainer, username);

        if (participant.isHost) {

            const hostLabel = document.createElement("span");
            hostLabel.className = "HostLabel";

            const hostIcon = document.createElement("i");
            hostIcon.className = "bi bi-star-fill";

            hostLabel.append(hostIcon, " Host");

            element.appendChild(hostLabel);

        }

        participantList.appendChild(element);

    }

    participantCount.textContent = `${participants.length}/${maxParticipants}`;

}

async function RefreshMessageReactions(messageID) {

    const message = chatMessages.querySelector(`[data-message-id="${messageID}"]`);

    if (!message) {
        return;
    }

    const version = (reactionRefreshVersions.get(messageID) ?? 0) + 1;

    reactionRefreshVersions.set(messageID, version);

    const url = new URL(roomContainer.dataset.reactionsUrl, window.location.href);

    url.searchParams.set("beforeMessageID", messageID + 1);

    const response = await fetch(url, {
        cache: "no-store"
    });

    if (!response.ok || response.redirected) {
        throw new Error("Unable to retrieve reactions");
    }

    const reactions = await response.json();

    if (reactionRefreshVersions.get(messageID) !== version) {
        return;
    }

    const messageReactions = reactions.filter(reaction => reaction.messageID === messageID);

    RenderMessageReactions(message, messageReactions);

}

function RenderMessageReactions(message, reactions) {

    const reactionContainer = message.querySelector(".MessageReactions");
    const addReactionButton = reactionContainer.querySelector(".AddReactionButton");

    reactionContainer.querySelectorAll("button[data-reaction]").forEach(function (button) {

        button.remove();

    });

    for (const reaction of reactions) {

        if (reaction.reactionCount <= 0 || !reactionIcons[reaction.reactionType]) {
            continue;
        }

        const button = document.createElement("button");

        button.type = "button";
        button.dataset.reaction = reaction.reactionType;
        button.title = reaction.reactionType;

        button.setAttribute("aria-label", reaction.reactionType);
        button.setAttribute("aria-pressed", reaction.isReacted ? "true" : "false");

        if (reaction.isReacted) {

            button.classList.add("ActiveReaction");

        }

        const icon = document.createElement("i");
        icon.className = `bi ${reactionIcons[reaction.reactionType]}`;

        const count = document.createElement("span");
        count.textContent = reaction.reactionCount;

        button.append(icon, " ", count);

        reactionContainer.insertBefore(button, addReactionButton);

    }

}

InitializeRoom();