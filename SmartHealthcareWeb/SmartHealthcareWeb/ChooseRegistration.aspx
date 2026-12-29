
<%@ Page Title="Choose Registration"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ChooseRegistration.aspx.cs"
    Inherits="SmartHealthcareWeb.ChooseRegistration" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="auth-section">

        <div class="container">

            <!-- Page Heading -->
            <div class="text-center mb-5 animate-slide-up">

                <span class="public-page-tag">
                    JOIN SMARTHEALTHCARE
                </span>

                <h1 class="public-page-title">
                    Choose Your Account Type
                </h1>

                <p class="public-page-description mt-3">
                    Three dedicated registration options.
                    One connected healthcare platform.
                </p>

            </div>

            <div class="row g-4 justify-content-center">

                <!-- Patient Registration -->
                <div class="col-md-6 col-lg-4
                            animate-slide-up">

                    <div class="role-selection-card">

                        <div class="role-icon">

                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.7"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <circle cx="12" cy="7" r="4"/>

                                <path d="M4 21v-2
                                         a8 8 0 0 1 16 0v2"/>

                            </svg>

                        </div>

                        <h4>Patient</h4>

                        <p class="text-muted">
                            Manage your personal healthcare
                            information through one digital
                            account.
                        </p>

                        <ul class="role-feature-list">

                            <li>Book doctor appointments</li>

                            <li>Access medical records</li>

                            <li>View digital prescriptions</li>

                            <li>Access laboratory reports</li>

                            <li>AI-assisted recommendations</li>

                        </ul>

                        <div class="mt-auto">

                            <div class="role-note">
                                Personal healthcare account
                            </div>

                            <a runat="server"
                               href="~/Patient/Register.aspx"
                               class="btn btn-healthcare
                                      w-100 py-3">
                                Register as Patient &#8594;
                            </a>

                        </div>

                    </div>

                </div>

                <!-- Doctor Registration -->
                <div class="col-md-6 col-lg-4
                            animate-slide-up animation-delay-1">

                    <div class="role-selection-card">

                        <div class="role-icon">

                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.7"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <path d="M4 3v6a5 5 0 0 0
                                         10 0V3"/>

                                <path d="M4 3h2M12 3h2"/>

                                <path d="M9 14v2a6 6 0 0 0
                                         12 0v-2"/>

                                <circle cx="21" cy="12" r="2"/>

                            </svg>

                        </div>

                        <h4>Doctor</h4>

                        <p class="text-muted">
                            Manage professional healthcare
                            activities through your dedicated
                            doctor account.
                        </p>

                        <ul class="role-feature-list">

                            <li>Manage professional profile</li>

                            <li>Manage patient appointments</li>

                            <li>Create medical records</li>

                            <li>Issue digital prescriptions</li>

                            <li>Upload professional certificates</li>

                        </ul>

                        <div class="mt-auto">

                            <div class="role-note">
                                Administrator verification required
                            </div>

                            <a runat="server"
                               href="~/Doctor/Register.aspx"
                               class="btn btn-healthcare
                                      w-100 py-3">
                                Register as Doctor &#8594;
                            </a>

                        </div>

                    </div>

                </div>

                <!-- Hospital Representative Registration -->
                <div class="col-md-6 col-lg-4
                            animate-slide-up animation-delay-2">

                    <div class="role-selection-card">

                        <div class="role-icon">

                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.7"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <rect x="3" y="3"
                                      width="18" height="18"
                                      rx="2"/>

                                <path d="M12 6v6M9 9h6"/>

                                <path d="M9 21v-5h6v5"/>

                            </svg>

                        </div>

                        <h4>Hospital Representative</h4>

                        <p class="text-muted">
                            Register your hospital and request
                            access to a dedicated Hospital
                            Manager account.
                        </p>

                        <ul class="role-feature-list">

                            <li>Access hospital information</li>

                            <li>View affiliated doctors</li>

                            <li>View hospital appointments</li>

                            <li>Create laboratory reports</li>

                            <li>Maintain payment information</li>

                        </ul>

                        <div class="mt-auto">

                            <div class="role-note">
                                Administrator verification required
                            </div>

                            <a runat="server"
                               href="~/HospitalManager/Register.aspx"
                               class="btn btn-healthcare
                                      w-100 py-3">
                                Register as Hospital Representative
                                &#8594;
                            </a>

                        </div>

                    </div>

                </div>

            </div>

            <!-- Existing User -->
            <div class="text-center mt-5">

                <p class="text-muted">

                    Already registered?

                    <a runat="server"
                       href="~/Login.aspx"
                       class="auth-link">
                        Sign In &#8594;
                    </a>

                </p>

            </div>

            <div class="text-center mt-3">

                <p class="text-muted small">
                    Choose the account type that corresponds
                    to your role in the healthcare system.
                </p>

            </div>

        </div>

    </section>

</asp:Content>
