const communityTokenUrl = document.currentScript.dataset.tokenUrl;
const onlineUserCount = document.getElementById("OnlineUserCount");

const communityRealtime = AblyPubSub.createClient({
    authUrl: communityTokenUrl
});

const communityChannel = communityRealtime.channels.get("groupdining:community");

let communityRefreshVersion = 0;
let communityInitialized = false;

async function InitializeCommunity() {

    try {

        if (onlineUserCount) {

            await communityChannel.presence.subscribe(function () {

                RefreshOnlineUsers();

            });

        }

        await communityChannel.presence.enter();

        communityInitialized = true;

        await RefreshOnlineUsers();

    } catch (error) {

        console.error("Unable to initialize community presence", error);

    }

}

async function RefreshOnlineUsers() {

    if (!onlineUserCount || communityRealtime.connection.state !== "connected") {
        return;
    }

    const version = ++communityRefreshVersion;

    try {

        const members = await communityChannel.presence.get();

        const onlineUsers = new Set(members.map(member => member.clientId));

        if (version !== communityRefreshVersion) {
            return;
        }

        onlineUserCount.textContent = onlineUsers.size;

    } catch (error) {

        console.error(error);

    }

}

communityRealtime.connection.on(function () {

    if (communityRealtime.connection.state === "connected") {

        if (communityInitialized) {

            RefreshOnlineUsers();

        }

    } else {

        communityRefreshVersion++;

        if (onlineUserCount) {

            onlineUserCount.textContent = "—";

        }

    }

});

InitializeCommunity();