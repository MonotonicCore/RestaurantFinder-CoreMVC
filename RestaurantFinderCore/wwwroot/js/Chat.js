const container = document.getElementById("chatContainer");
const messages = document.getElementById("chatMessages");
const input = document.getElementById("messageInput");
const status = document.getElementById("connectionStatus");
const sendButton = document.getElementById("sendButton");
const form = document.getElementById("chatForm");

const url = new URL(container.dataset.endpoint, window.location.href);

url.protocol = location.protocol === "https:" ? "wss:" : "ws:";

const socket = new WebSocket(url);

socket.onopen = function () {
    status.textContent = "Connected";
    sendButton.disabled = false;
};

socket.onmessage = function (event) {
    const data = JSON.parse(event.data);

    const message = document.createElement("div");
    message.className = "chat-message";

    const username = document.createElement("strong");
    username.textContent = data.Username;

    const text = document.createElement("p");
    text.textContent = data.Message;

    const time = document.createElement("small");
    time.textContent = new Date(data.Timestamp).toLocaleTimeString();

    message.appendChild(username);
    message.appendChild(text);
    message.appendChild(time);

    messages.appendChild(message);
    messages.scrollTop = messages.scrollHeight;
};

form.addEventListener("submit", function (event) {
    event.preventDefault();

    const message = input.value.trim();

    if (message && socket.readyState === WebSocket.OPEN) {
        socket.send(message);
        input.value = "";
    }
});

socket.onclose = function () {
    status.textContent = "Disconnected - Refresh to reconnect";
    sendButton.disabled = true;
};

socket.onerror = function () {
    status.textContent = "Connection error";
    sendButton.disabled = true;
};