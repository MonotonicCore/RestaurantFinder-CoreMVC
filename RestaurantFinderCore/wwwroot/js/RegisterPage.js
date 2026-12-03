const registerForm = document.getElementById("RegisterForm");

const accountFields = document.getElementById("AccountFields");
const securityFields = document.getElementById("SecurityFields");

const registerTitle = document.getElementById("RegisterTitle");
const registerStep = document.getElementById("RegisterStep");
const registerProgress = document.getElementById("RegisterProgress");

const progressSteps = document.querySelectorAll(".ProgressStep");

const nextButton = document.getElementById("NextButton");
const backButton = document.getElementById("BackButton");
const signUpButton = document.getElementById("SignUpButton");

const password = document.getElementById("Password");
const confirmPassword = document.getElementById("ConfirmPassword");

let currentStep = 1;

function ShowRegisterStep(step) {

    currentStep = step;

    accountFields.hidden = step !== 1;
    securityFields.hidden = step !== 2;

    nextButton.hidden = step !== 1;
    backButton.hidden = step !== 2;
    signUpButton.hidden = step !== 2;

    registerTitle.textContent = step === 1
        ? "Sign Up"
        : "Security Questions";

    registerStep.textContent = `Step ${step} of 2`;

    progressSteps.forEach(function (element, index) {

        element.classList.toggle("ActiveStep", index < step);

    });

}

function ValidatePasswords() {

    confirmPassword.setCustomValidity(
        password.value !== confirmPassword.value
            ? "Passwords do not match"
            : ""
    );

}

function ValidateFields(section) {

    const fields = section.querySelectorAll("input, select, textarea");

    for (const field of fields) {

        if (!field.checkValidity()) {

            field.reportValidity();

            return false;

        }

    }

    return true;

}

password.addEventListener("input", ValidatePasswords);
confirmPassword.addEventListener("input", ValidatePasswords);

nextButton.addEventListener("click", function () {

    ValidatePasswords();

    if (!ValidateFields(accountFields)) {
        return;
    }

    ShowRegisterStep(2);

});

backButton.addEventListener("click", function () {

    ShowRegisterStep(1);

});

registerForm.addEventListener("submit", function (event) {

    ValidatePasswords();

    if (currentStep === 1) {

        event.preventDefault();

        if (ValidateFields(accountFields)) {

            ShowRegisterStep(2);

        }

        return;

    }

    if (!accountFields.querySelector(":invalid") &&
        ValidateFields(securityFields)) {

        return;

    }

    event.preventDefault();

    if (accountFields.querySelector(":invalid")) {

        ShowRegisterStep(1);

        ValidateFields(accountFields);

    }

});

registerForm.noValidate = true;
registerProgress.hidden = false;

if (securityFields.querySelector(".field-validation-error") &&
    !accountFields.querySelector(".field-validation-error")) {

    ShowRegisterStep(2);

} else {

    ShowRegisterStep(1);

}