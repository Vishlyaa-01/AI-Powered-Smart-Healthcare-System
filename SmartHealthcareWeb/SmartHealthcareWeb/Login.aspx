
<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SmartHealthcareWeb.Login" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="auth-section">
        <div class="container">

            <div class="auth-shell animate-fade-in">

                <div class="row g-0">

                    <!-- Left Side: Healthcare Photograph -->
                    <div class="col-lg-6">

                        <div class="auth-visual">

                            <img runat="server"
                                 src="~/Content/Images/healthcare-login.jpg"
                                 class="auth-visual-image"
                                 alt="Healthcare professional" />

                            <div class="auth-visual-overlay">

                                <div class="mb-3">

                                    <svg width="48"
                                         height="48"
                                         viewBox="0 0 24 24"
                                         fill="none"
                                         stroke="currentColor"
                                         stroke-width="1.6"
                                         stroke-linecap="round"
                                         stroke-linejoin="round"
                                         aria-hidden="true">

                                        <path d="M20.8 4.6
                                                 a5.5 5.5 0 0 0-7.8 0
                                                 L12 5.7l-1.1-1.1
                                                 a5.5 5.5 0 0 0-7.8 7.8
                                                 L12 21l8.8-8.6
                                                 a5.5 5.5 0 0 0 0-7.8Z"/>

                                        <path d="M3 12h5l2-4
                                                 3 8 2-4h6"/>

                                    </svg>

                                </div>

                                <h2>
                                    Your Healthcare Journey
                                    Starts Here.
                                </h2>

                                <p class="mt-3">
                                    Connecting patients, doctors
                                    and hospitals through intelligent
                                    digital healthcare.
                                </p>

                                <div class="small mt-3">
                                    &#10003; Role-based Access
                                    <br />
                                    &#10003; Digital Healthcare Records
                                    <br />
                                    &#10003; AI-Assisted Guidance
                                </div>

                            </div>

                        </div>

                    </div>

                    <!-- Right Side: Login Form -->
                    <div class="col-lg-6">

                        <div class="auth-form-panel animate-slide-up">

                            <div class="mb-3">

                                <span class="public-page-tag">
                                    ACCOUNT ACCESS
                                </span>

                                <h1 class="auth-heading">
                                    Welcome Back!
                                </h1>

                                <p class="auth-subtitle">
                                    Sign in to your SmartHealthcare
                                    account.
                                </p>

                            </div>

                            <!-- Login Identifier -->
                            <div class="mb-4">

                                <asp:Label ID="lblIdentifier"
                                    runat="server"
                                    AssociatedControlID="txtIdentifier"
                                    CssClass="form-label fw-semibold"
                                    Text="Unique Login Code / Admin Email">
                                </asp:Label>

                                <asp:TextBox ID="txtIdentifier"
                                    runat="server"
                                    CssClass="form-control"
                                    TextMode="SingleLine"
                                    placeholder="Enter login code or Admin email"
                                    autocomplete="username"
                                    MaxLength="254">
                                </asp:TextBox>

                                <asp:RequiredFieldValidator
                                    ID="rfvIdentifier"
                                    runat="server"
                                    ControlToValidate="txtIdentifier"
                                    ErrorMessage="Login code or Admin email is required."
                                    CssClass="text-danger small"
                                    Display="Dynamic"
                                    ValidationGroup="LoginGroup">
                                </asp:RequiredFieldValidator>

                                <div class="form-text">
                                    Patients, Doctors and Hospital
                                    Managers should enter their
                                    unique PAT, DOC or HOSP code.
                                    Administrators can use their
                                    registered email.
                                </div>

                            </div>

                            <!-- Password -->
                            <div class="mb-4">

                                <asp:Label ID="lblPassword"
                                    runat="server"
                                    AssociatedControlID="txtPassword"
                                    CssClass="form-label fw-semibold"
                                    Text="Password">
                                </asp:Label>

                                <div class="password-wrapper">

                                    <asp:TextBox ID="txtPassword"
                                        runat="server"
                                        CssClass="form-control"
                                        TextMode="Password"
                                        autocomplete="current-password"
                                        placeholder="Enter your password">
                                    </asp:TextBox>

                                    <button type="button"
                                            id="togglePassword"
                                            class="password-toggle"
                                            aria-controls="<%= txtPassword.ClientID %>"
                                            aria-label="Show password"
                                            aria-pressed="false"
                                            onclick="toggleLoginPassword(this)">
                                        Show
                                    </button>

                                </div>

                                <asp:RequiredFieldValidator
                                    ID="rfvPassword"
                                    runat="server"
                                    ControlToValidate="txtPassword"
                                    ErrorMessage="Password is required."
                                    CssClass="text-danger small"
                                    Display="Dynamic"
                                    ValidationGroup="LoginGroup">
                                </asp:RequiredFieldValidator>

                            </div>

                            <!-- Authentication Message -->
                            <asp:Label ID="lblMessage"
                                runat="server"
                                CssClass="text-danger small d-block mb-3"
                                Visible="false">
                            </asp:Label>

                            <!-- Login Button -->
                            <asp:Button ID="btnLogin"
                                runat="server"
                                Text="Sign In"
                                CssClass="btn btn-healthcare auth-submit w-100"
                                ValidationGroup="LoginGroup"
                                OnClick="btnLogin_Click" />

                            <hr class="my-4" />

                            <!-- Registration Link -->
                            <div class="text-center">

                                <p class="text-muted mb-2">
                                    Don't have an account?
                                </p>

                                <a runat="server"
                                   href="~/ChooseRegistration.aspx"
                                   class="auth-link">
                                    Create an Account &#8594;
                                </a>

                            </div>

                            <p class="text-muted small
                                      text-center mt-4 mb-0">
                                Access is restricted to authorized
                                SmartHealthcare users.
                            </p>

                        </div>

                    </div>

                </div>

            </div>

        </div>
    </section>

    <!-- Password Visibility Script -->
    <script>
        function toggleLoginPassword(button) {

            var passwordInput = document.getElementById(
                '<%= txtPassword.ClientID %>'
            );

            if (!passwordInput) {
                return;
            }

            var showPassword =
                passwordInput.type === "password";

            passwordInput.type =
                showPassword ? "text" : "password";

            button.textContent =
                showPassword ? "Hide" : "Show";

            button.setAttribute(
                "aria-label",
                showPassword ? "Hide password" : "Show password"
            );

            button.setAttribute(
                "aria-pressed",
                showPassword ? "true" : "false"
            );
        }
    </script>

</asp:Content>
