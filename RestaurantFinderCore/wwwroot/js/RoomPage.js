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

const votingList = document.getElementById("VotingList");
const totalVotesElement = document.getElementById("TotalVotes");

const restaurantDialog = document.getElementById("RestaurantDialog");
const restaurantSearchForm = document.getElementById("RestaurantSearchForm");
const restaurantSearchInput = document.getElementById("RestaurantSearchInput");
const restaurantSearchResults = document.getElementById("RestaurantSearchResults");
const restaurantSearchStatus = document.getElementById("RestaurantSearchStatus");

const reactionRequests = new Set();
const reactionRefreshVersions = new Map();

let participantRefreshVersion = 0;
let restaurantRefreshVersion = 0;
let restaurantSearchVersion = 0;
let isUpdatingRestaurants = false;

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

        await channel.subscribe("reaction-changed", async function (event) {

            try {

                const data = typeof event.data === "string" ? JSON.parse(event.data) : event.data;

                await RefreshMessageReactions(data.messageID);

            } catch (error) {

                console.error(error);

            }

        });

        await channel.subscribe("restaurants-changed", async function () {

            try {

                await RefreshRestaurants();

            } catch (error) {

                console.error(error);

            }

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

async function SearchRestaurants() {

    const version = ++restaurantSearchVersion;

    restaurantSearchStatus.textContent = "Searching...";
    restaurantSearchResults.replaceChildren();

    try {

        const url = new URL(roomContainer.dataset.restaurantSearchUrl, window.location.href);

        url.searchParams.set("search", restaurantSearchInput.value.trim());

        const response = await fetch(url, {
            cache: "no-store"
        });

        if (!response.ok || response.redirected) {
            throw new Error("Unable to search restaurants");
        }

        const restaurants = await response.json();

        if (version !== restaurantSearchVersion) {
            return;
        }

        restaurantSearchStatus.textContent = restaurants.length === 0
            ? "No restaurants found"
            : "";

        for (const restaurant of restaurants) {

            const card = document.createElement("div");
            card.className = "RestaurantSearchCard";

            const details = document.createElement("div");

            const name = document.createElement("h3");
            name.textContent = restaurant.restaurantName;

            const location = document.createElement("span");
            location.textContent = `${restaurant.city}, ${restaurant.state}`;

            const button = document.createElement("button");

            button.type = "button";
            button.dataset.restaurantId = restaurant.restaurantID;
            button.textContent = "Suggest";

            details.append(name, location);
            card.append(details, button);

            restaurantSearchResults.appendChild(card);

        }

    } catch (error) {

        if (version === restaurantSearchVersion) {
            restaurantSearchStatus.textContent = "Unable to search restaurants";
        }

        console.error(error);

    }

}

document.getElementById("SuggestRestaurantButton").addEventListener("click", function () {

    restaurantDialog.showModal();

    restaurantSearchInput.value = "";

    SearchRestaurants();

});

document.getElementById("CloseRestaurantDialog").addEventListener("click", function () {

    restaurantDialog.close();

});

restaurantSearchForm.addEventListener("submit", function (event) {

    event.preventDefault();

    SearchRestaurants();

});

async function RefreshRestaurants() {

    const version = ++restaurantRefreshVersion;

    const response = await fetch(roomContainer.dataset.restaurantsUrl, {
        cache: "no-store"
    });

    if (!response.ok || response.redirected) {
        throw new Error("Unable to retrieve restaurants");
    }

    const restaurants = await response.json();

    if (version !== restaurantRefreshVersion) {
        return;
    }

    RenderRestaurants(restaurants);

}

function RenderRestaurants(restaurants) {

    votingList.replaceChildren();

    let totalVotes = 0;

    for (const restaurant of restaurants) {

        totalVotes += restaurant.votes;

    }

    totalVotesElement.textContent = `${totalVotes} ${totalVotes === 1 ? "vote" : "votes"}`;

    if (restaurants.length === 0) {

        const empty = document.createElement("div");

        empty.className = "EmptyRestaurants";
        empty.textContent = "No restaurants suggested yet";

        votingList.appendChild(empty);

        return;

    }

    for (const restaurant of restaurants) {

        const percentage = totalVotes === 0 ? 0 : Math.floor(restaurant.votes * 100 / totalVotes);

        const card = document.createElement("div");

        card.className = "VotingCard";
        card.dataset.restaurantId = restaurant.restaurantID;

        const name = document.createElement("h3");
        name.textContent = restaurant.restaurantName;

        const location = document.createElement("span");
        location.textContent = `${restaurant.city}, ${restaurant.state}`;

        const progress = document.createElement("div");
        progress.className = "VoteProgress";

        const bar = document.createElement("div");

        bar.className = "VoteBar";
        bar.style.width = `${percentage}%`;

        progress.appendChild(bar);

        const actions = document.createElement("div");
        actions.className = "VoteActions";

        const count = document.createElement("span");
        count.textContent = `${restaurant.votes} ${restaurant.votes === 1 ? "vote" : "votes"}`;

        const button = document.createElement("button");

        button.type = "button";
        button.className = restaurant.isVoted ? "VoteButton ActiveVote" : "VoteButton";

        button.setAttribute("aria-pressed", restaurant.isVoted ? "true" : "false");

        const icon = document.createElement("i");
        icon.className = restaurant.isVoted ? "bi bi-check-lg" : "bi bi-hand-thumbs-up";

        button.append(icon, restaurant.isVoted ? " Voted" : " Vote");

        actions.append(count, button);

        card.append(name, location, progress, actions);

        votingList.appendChild(card);

    }

}

async function UpdateRestaurants(url, method, body = null) {

    if (isUpdatingRestaurants) {
        return false;
    }

    isUpdatingRestaurants = true;
    chatStatus.textContent = "";

    try {

        const response = await fetch(url, {

            method: method,

            headers: {
                "Content-Type": "application/json",
                "RequestVerificationToken": antiForgeryToken
            },

            body: body === null ? null : JSON.stringify(body)

        });

        if (!response.ok || response.redirected) {
            throw new Error("Unable to update restaurants");
        }

        try {

            await RefreshRestaurants();

            if (response.headers.get("X-Realtime-Status") === "failed") {
                chatStatus.textContent = "Update saved but realtime delivery failed";
            }

        } catch (error) {

            chatStatus.textContent = "Update saved but unable to refresh";

            console.error(error);

        }

        return true;

    } catch (error) {

        chatStatus.textContent = "Unable to update restaurants";

        console.error(error);

        return false;

    } finally {

        isUpdatingRestaurants = false;

    }

}

restaurantSearchResults.addEventListener("click", async function (event) {

    const button = event.target.closest("button[data-restaurant-id]");

    if (!button || isUpdatingRestaurants) {
        return;
    }

    const restaurantID = Number(button.dataset.restaurantId);

    button.disabled = true;

    const success = await UpdateRestaurants(
        roomContainer.dataset.restaurantsUrl,
        "POST",
        { restaurantID: restaurantID }
    );

    button.disabled = false;

    if (success) {

        restaurantDialog.close();

    } else {

        restaurantSearchStatus.textContent = "Unable to suggest restaurant";

    }

});

votingList.addEventListener("click", async function (event) {

    const button = event.target.closest(".VoteButton");

    if (!button || isUpdatingRestaurants) {
        return;
    }

    const card = button.closest(".VotingCard");
    const restaurantID = Number(card.dataset.restaurantId);

    const isVoted = button.classList.contains("ActiveVote");

    const url = new URL(`votes/${restaurantID}`, new URL(roomContainer.dataset.restaurantsUrl, window.location.href));

    button.disabled = true;

    await UpdateRestaurants(url, isVoted ? "DELETE" : "PUT");

    button.disabled = false;

});

InitializeRoom();