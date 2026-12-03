const RestaurantSearchForm = document.getElementById("RestaurantSearchForm");
const RestaurantResults = document.getElementById("RestaurantResults");
const ClearRestaurantSearch = document.getElementById("ClearRestaurantSearch");
const RestaurantSearchStatus = document.getElementById("RestaurantSearchStatus");

let SearchController;

async function SearchRestaurants() {

    if (SearchController) {
        SearchController.abort();
    }

    const Controller = new AbortController();
    SearchController = Controller;

    const FormDataValues = new FormData(RestaurantSearchForm);
    const SearchParameters = new URLSearchParams(FormDataValues);
    const SearchURL = new URL(RestaurantSearchForm.action);

    SearchURL.search = SearchParameters.toString();

    RestaurantResults.classList.add("RestaurantLoading");
    RestaurantResults.setAttribute("aria-busy", "true");
    RestaurantSearchStatus.textContent = "";

    try {

        const Response = await fetch(SearchURL, {
            method: "GET",
            headers: {
                "X-Requested-With": "XMLHttpRequest"
            },
            signal: Controller.signal,
            cache: "no-store"
        });

        if (!Response.ok) {
            throw new Error("Unable to retrieve restaurants");
        }

        const Html = await Response.text();

        // short delay to allow the loading animation to be visible
        await new Promise(resolve => setTimeout(resolve, 400));

        if (Controller.signal.aborted) {
            return;
        }

        RestaurantResults.innerHTML = Html;

        window.history.replaceState(null, "", SearchURL);

    }
    catch (Error) {

        if (Error.name !== "AbortError") {
            RestaurantSearchStatus.textContent = "Unable to retrieve restaurants";
            console.error(Error);
        }

    }
    finally {

        if (SearchController === Controller) {
            RestaurantResults.classList.remove("RestaurantLoading");
            RestaurantResults.setAttribute("aria-busy", "false");
        }

    }

}

RestaurantSearchForm.addEventListener("submit", function (Event) {

    Event.preventDefault();

    SearchRestaurants();

});

ClearRestaurantSearch.addEventListener("click", function () {

    RestaurantSearchForm.elements["city"].value = "";
    RestaurantSearchForm.elements["state"].value = "";
    RestaurantSearchForm.elements["cuisines"].value = "";

    SearchRestaurants();

});