document.querySelectorAll(".review-vote-bar").forEach(function (bar) {

    const card = bar.closest(".review-card");
    const toggle = bar.querySelector(".review-vote-toggle");
    const panel = bar.querySelector(".review-vote-panel");
    const form = bar.querySelector(".review-vote-form");

    const helpfulButton = form.querySelector('button[value="1"]');
    const notHelpfulButton = form.querySelector('button[value="-1"]');

    const helpfulCount = form.querySelector(".review-helpful-count");
    const notHelpfulCount = form.querySelector(".review-not-helpful-count");

    const summaryHelpfulCount = card.querySelector(".review-summary-helpful-count");
    const summaryNotHelpfulCount = card.querySelector(".review-summary-not-helpful-count");

    const errorMessage = form.querySelector(".review-vote-error");

    let mouseInside = false;
    let submitting = false;

    function setExpanded(expanded, restoreFocus = true) {

        if (!expanded && restoreFocus && panel.contains(document.activeElement)) {
            toggle.focus({ preventScroll: true });
        }

        bar.classList.toggle("is-expanded", expanded);

        toggle.setAttribute("aria-expanded", String(expanded));

        panel.inert = !expanded;
    }

    bar.addEventListener("pointerenter", function (event) {

        if (event.pointerType === "mouse") {
            mouseInside = true;

            setExpanded(true);
        }

    });

    bar.addEventListener("pointerleave", function (event) {

        if (event.pointerType === "mouse") {
            mouseInside = false;

            if (!panel.contains(document.activeElement) || !document.activeElement.matches(":focus-visible")) {
                setExpanded(false);
            }
        }

    });

    toggle.addEventListener("click", function () {

        setExpanded(!bar.classList.contains("is-expanded"));

    });

    bar.addEventListener("focusout", function (event) {

        if (!mouseInside && !bar.contains(event.relatedTarget)) {
            setExpanded(false, false);
        }

    });

    bar.addEventListener("keydown", function (event) {

        if (event.key === "Escape") {
            setExpanded(false);
        }

    });

    form.addEventListener("submit", async function (event) {

        event.preventDefault();

        const button = event.submitter;

        if (!button || button.disabled || submitting) {
            return;
        }

        submitting = true;

        form.setAttribute("aria-busy", "true");

        errorMessage.textContent = "";

        try {

            const formData = new FormData(form);

            formData.set("voteValue", button.value);

            const response = await fetch(form.action, {
                method: "POST",
                body: formData,
                credentials: "same-origin",
                headers: {
                    "X-Requested-With": "XMLHttpRequest",
                    "Accept": "application/json"
                }
            });

            if (response.redirected || response.status === 401 || response.status === 403) {
                errorMessage.textContent = "Please sign in again to vote.";

                return;
            }

            if (!response.ok) {
                throw new Error("Unable to submit vote.");
            }

            const result = await response.json();

            helpfulCount.textContent = result.helpfulCount;
            notHelpfulCount.textContent = result.notHelpfulCount;

            summaryHelpfulCount.textContent = result.helpfulCount;
            summaryNotHelpfulCount.textContent = result.notHelpfulCount;

            helpfulButton.setAttribute("aria-pressed", String(result.userVote === 1));
            notHelpfulButton.setAttribute("aria-pressed", String(result.userVote === -1));

        }
        catch (error) {

            errorMessage.textContent = "Unable to confirm vote. Refresh before trying again.";

            console.error(error);

        }
        finally {

            submitting = false;

            form.removeAttribute("aria-busy");

        }

    });

});