const publicRoomList = document.getElementById("PublicRoomList");
const loadMoreButton = document.getElementById("LoadMoreButton");
const loadRoomStatus = document.getElementById("LoadRoomStatus");

if (publicRoomList && loadMoreButton) {

    loadMoreButton.addEventListener("click", async function () {

        const offset = publicRoomList.querySelectorAll(".PublicRoomCard").length;

        loadMoreButton.disabled = true;
        loadMoreButton.textContent = "Loading...";
        loadRoomStatus.textContent = "";

        try {

            const response = await fetch(
                `${loadMoreButton.dataset.url}?offset=${offset}`
            );

            if (!response.ok || response.redirected) {
                throw new Error("Unable to load rooms");
            }

            const html = await response.text();

            const template = document.createElement("template");
            template.innerHTML = html;

            const rooms = template.content.querySelectorAll(".PublicRoomCard");

            publicRoomList.appendChild(template.content);

            if (rooms.length < 50) {
                loadMoreButton.remove();
            }

        } catch (error) {

            loadRoomStatus.textContent = "Unable to load more rooms";

        } finally {

            loadMoreButton.disabled = false;
            loadMoreButton.textContent = "Load More";

        }

    });

}