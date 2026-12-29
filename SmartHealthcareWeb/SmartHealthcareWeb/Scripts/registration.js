
function toggleRegistrationPassword(button) {

    var wrapper = button.closest(".password-wrapper");

    if (!wrapper) {
        return;
    }

    var passwordInput = wrapper.querySelector("input");

    if (!passwordInput) {
        return;
    }

    var showPassword = passwordInput.type === "password";

    passwordInput.type = showPassword ? "text" : "password";

    button.textContent = showPassword ? "Hide" : "Show";

    button.setAttribute(
        "aria-label",
        showPassword ? "Hide password" : "Show password"
    );

    button.setAttribute(
        "aria-pressed",
        showPassword ? "true" : "false"
    );
}
