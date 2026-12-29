
<%@ Page Title="Doctor Dashboard"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Dashboard.aspx.cs"
    Inherits="SmartHealthcareWeb.Doctor.Dashboard" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="portal-dashboard">

        <div class="container">

            <!-- Personalized Welcome Banner -->

            <div class="portal-welcome animate-fade-in">

                <div class="row align-items-center g-4">

                    <div class="col-lg-8">

                        <span class="portal-tag">
                            SMARTHEALTHCARE | DOCTOR PORTAL
                        </span>

                        <h1 class="mb-3">

                            <asp:Label ID="lblWelcome"
                                runat="server"
                                Text="Welcome, Doctor!"
                                CssClass="portal-welcome-title" />

                        </h1>

                        <p class="portal-welcome-description">

                            Deliver better care through connected
                            healthcare. Manage patient appointments,
                            consultation records, digital prescriptions
                            and your professional information.

                        </p>

                        <a runat="server"
                           href="~/Doctor/MyProfile.aspx"
                           class="btn btn-healthcare px-4 py-3 mt-2">

                            My Professional Profile &#8594;

                        </a>

                    </div>

                    <div class="col-lg-4">

                        <img runat="server"
                             src="~/Content/Images/doctor-dashboard.jpg"
                             class="portal-welcome-image"
                             alt="Medical professional in a healthcare facility" />

                    </div>

                </div>

            </div>

            <!-- Unique Doctor Identification Code -->

            <div class="portal-identity-card animate-slide-up">

                <div class="row align-items-center g-3">

                    <div class="col-auto">

                        <div class="portal-service-icon mb-0">

                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.7"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <rect x="2" y="4"
                                      width="20" height="16"
                                      rx="3"/>

                                <circle cx="8" cy="10" r="2"/>

                                <path d="M5 16v-1a3 3 0 0 1 6 0v1"/>

                                <path d="M14 9h5M14 13h5M14 17h3"/>

                            </svg>

                        </div>

                    </div>

                    <div class="col">

                        <div class="text-muted small fw-semibold mb-1">

                            MY UNIQUE DOCTOR CODE

                        </div>

                        <asp:Label ID="lblDoctorCode"
                            runat="server"
                            CssClass="portal-identity-code" />

                        <p class="text-muted small mt-2 mb-0">

                            Use this code along with your
                            password to sign in.

                        </p>

                    </div>

                    <div class="col-md-auto">

                        <button type="button"
                            id="btnCopyDoctorCode"
                            class="btn portal-copy-btn"
                            onclick="copyDoctorCode()">

                            Copy Code

                        </button>

                        <span id="copyDoctorCodeStatus"
                              class="small text-muted d-block mt-2"
                              role="status"
                              aria-live="polite"></span>

                    </div>

                </div>

            </div>

            <!-- Verification Pending -->

            <asp:Panel ID="pnlVerificationPending"
                runat="server"
                Visible="false"
                CssClass="alert alert-warning mt-4 p-4 animate-slide-up">

                <div class="d-flex align-items-start gap-3">

                    <div class="flex-shrink-0">

                        <svg width="32" height="32"
                             viewBox="0 0 24 24"
                             fill="none"
                             stroke="currentColor"
                             stroke-width="1.7"
                             stroke-linecap="round"
                             stroke-linejoin="round"
                             aria-hidden="true">

                            <circle cx="12" cy="12" r="9"/>

                            <path d="M12 7v5l3 2"/>

                        </svg>

                    </div>

                    <div>

                        <h5 class="alert-heading fw-bold">

                            Verification Pending

                        </h5>

                        <p class="mb-0">

                            Your Doctor registration is awaiting
                            administrator verification. Clinical
                            features will become available after
                            your registration is approved.

                        </p>

                    </div>

                </div>

            </asp:Panel>

            <!-- Verification Approved -->

            <asp:Panel ID="pnlVerificationApproved"
                runat="server"
                Visible="false"
                CssClass="alert alert-success mt-4 p-4 animate-slide-up">

                <div class="d-flex align-items-start gap-3">

                    <div class="flex-shrink-0">

                        <svg width="32" height="32"
                             viewBox="0 0 24 24"
                             fill="none"
                             stroke="currentColor"
                             stroke-width="1.7"
                             stroke-linecap="round"
                             stroke-linejoin="round"
                             aria-hidden="true">

                            <path d="M12 3l8 3v6
                                     c0 5-8 9-8 9
                                     s-8-4-8-9V6z"/>

                            <path d="m8 12 3 3 5-6"/>

                        </svg>

                    </div>

                    <div>

                        <h5 class="alert-heading fw-bold">

                            Verified Doctor Account

                        </h5>

                        <p class="mb-0">

                            Your Doctor registration has been
                            approved by the administrator.

                        </p>

                    </div>

                </div>

            </asp:Panel>

            <!-- Professional Services Heading -->

            <div class="mt-5 mb-4">

                <h2 class="portal-section-heading">

                    Professional Healthcare Services

                </h2>

                <p class="text-muted mb-0">

                    Manage your clinical responsibilities
                    and professional healthcare account.

                </p>

            </div>

            <!-- Service Cards -->

            <div class="row g-4">

                <!-- Appointment Management -->

                <div class="col-md-6 animate-slide-up">

                    <div class="portal-service-card">

                        <div class="portal-service-icon">

                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.7"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <rect x="3" y="5"
                                      width="18" height="16"
                                      rx="2"/>

                                <path d="M7 3v4M17 3v4M3 10h18"/>

                                <path d="m8 15 3 3 5-6"/>

                            </svg>

                        </div>

                        <h4>Appointment Management</h4>

                        <p>

                            View scheduled patient appointments,
                            review appointment requests and
                            manage consultation activities.

                        </p>

                        <a runat="server"
                           href="~/Doctor/Appointments.aspx"
                           class="portal-service-link">

                            View My Appointments &#8594;

                        </a>

                    </div>

                </div>

                <!-- Medical Records -->

                <div class="col-md-6 animate-slide-up
                            animation-delay-1">

                    <div class="portal-service-card">

                        <div class="portal-service-icon">

                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.7"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <rect x="5" y="4"
                                      width="14" height="18"
                                      rx="2"/>

                                <rect x="9" y="2"
                                      width="6" height="4"
                                      rx="1" fill="#e0f4f5"/>

                                <path d="M12 10v8M8 14h8"/>

                            </svg>

                        </div>

                        <h4>Patient Medical Records</h4>

                        <p>

                            Create medical records for patient
                            consultations and document clinical
                            observations and follow-up details.

                        </p>

                        <a runat="server"
                           href="~/Doctor/CreateMedicalRecord.aspx"
                           class="portal-service-link">

                            Create Medical Record &#8594;

                        </a>

                    </div>

                </div>

                <!-- Digital Prescriptions -->

                <div class="col-md-6 animate-slide-up
                            animation-delay-2">

                    <div class="portal-service-card">

                        <div class="portal-service-icon">

                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.7"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <path d="M4.5 19.5
                                         a5 5 0 0 1 0-7
                                         l8-8a5 5 0 0 1 7 7
                                         l-8 8a5 5 0 0 1-7 0z"/>

                                <path d="m8.5 8.5 7 7"/>

                            </svg>

                        </div>

                        <h4>Digital Prescriptions</h4>

                        <p>

                            Issue digital prescriptions containing
                            medication details, instructions and
                            follow-up recommendations.

                        </p>

                        <a runat="server"
                           href="~/Doctor/CreatePrescription.aspx"
                           class="portal-service-link">

                            Create Prescription &#8594;

                        </a>

                    </div>

                </div>

                <!-- Professional Profile -->

                <div class="col-md-6 animate-slide-up
                            animation-delay-3">

                    <div class="portal-service-card">

                        <div class="portal-service-icon">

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

                                <path d="M12 15v5M9.5 17.5h5"/>

                            </svg>

                        </div>

                        <h4>Professional Profile</h4>

                        <p>

                            View your registered information,
                            complete your professional profile
                            and manage supporting documents.

                        </p>

                        <a runat="server"
                           href="~/Doctor/MyProfile.aspx"
                           class="portal-service-link">

                            Manage Profile &#8594;

                        </a>

                    </div>

                </div>

            </div>

        </div>

    </section>

    <!-- Doctor Code Clipboard Function -->

    <script>

function copyDoctorCode() {

    var codeElement = document.getElementById(
                '<%= lblDoctorCode.ClientID %>'
            );

            var copyButton = document.getElementById(
                "btnCopyDoctorCode"
            );

            var status = document.getElementById(
                "copyDoctorCodeStatus"
            );

            if (!codeElement || !copyButton || !status) {
                return;
            }

            var code = codeElement.textContent.trim();

            if (!code) {

                status.textContent =
                    "Doctor code unavailable.";

                return;
            }

            if (navigator.clipboard && window.isSecureContext) {

                navigator.clipboard.writeText(code)

                    .then(function () {

                        copyButton.textContent = "Copied!";

                        status.textContent =
                            "Doctor code copied.";

                        setTimeout(function () {

                            copyButton.textContent = "Copy Code";
                            status.textContent = "";

                        }, 2000);

                    })

                    .catch(function () {

                        status.textContent =
                            "Please select and copy your code manually.";

                    });

            } else {

                status.textContent =
                    "Please select and copy your code manually.";

            }

        }

    </script>

</asp:Content>
