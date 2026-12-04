const foodRating = document.getElementById("FoodRating");
const serviceRating = document.getElementById("ServiceRating");
const atmosphereRating = document.getElementById("AtmosphereRating");

const calculatedRating = document.getElementById("CalculatedRating");
const calculatedStars = document.getElementById("CalculatedStars");

function updateOverallRating() {
    const food = Number(foodRating.value);
    const service = Number(serviceRating.value);
    const atmosphere = Number(atmosphereRating.value);

    calculatedStars.innerHTML = "";

    if (food < 1 || food > 5 || service < 1 || service > 5 || atmosphere < 1 || atmosphere > 5) {
        calculatedRating.textContent = "N/A";

        return;
    }

    const overall = (food + service + atmosphere) / 3;
    const starRating = Math.round(overall * 2) / 2;

    calculatedRating.textContent = overall.toFixed(1) + " / 5";

    for (let i = 1; i <= 5; i++) {
        const star = document.createElement("i");

        if (starRating >= i) {
            star.className = "bi bi-star-fill";
        }
        else if (starRating >= i - 0.5) {
            star.className = "bi bi-star-half";
        }
        else {
            star.className = "bi bi-star";
        }

        calculatedStars.appendChild(star);
    }
}

if (foodRating && serviceRating && atmosphereRating && calculatedRating && calculatedStars) {
    foodRating.addEventListener("change", updateOverallRating);
    serviceRating.addEventListener("change", updateOverallRating);
    atmosphereRating.addEventListener("change", updateOverallRating);

    updateOverallRating();
}