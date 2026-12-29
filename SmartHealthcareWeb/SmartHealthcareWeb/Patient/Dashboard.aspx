
<%@ Page Title="Patient Dashboard"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Dashboard.aspx.cs"
    Inherits="SmartHealthcareWeb.Patient.Dashboard" %>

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
                            SMARTHEALTHCARE | PATIENT PORTAL
                        </span>

                        <h1 class="mb-3">

                            <asp:Label ID="lblWelcome"
                                runat="server"
                                CssClass="portal-welcome-title" />

                        </h1>

                        <p class="portal-welcome-description">
                            Your health. Your records. Your care.
                            Manage appointments, access medical
                            information and receive intelligent
                            healthcare guidance in one place.
                        </p>

                        <a runat="server"
                           href="~/Patient/BookAppointment.aspx"
                           class="btn btn-healthcare px-4 py-3 mt-2">

                            Book an Appointment &#8594;

                        </a>

                    </div>

                    <div class="col-lg-4">

                        <img runat="server"
                             src="~/Content/Images/patient-dashboard.jpg"
                             class="portal-welcome-image"
                             alt="Doctor consulting a patient" />

                    </div>

                </div>

            </div>

            <!-- Unique Patient Identification Code -->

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

                            MY UNIQUE PATIENT CODE

                        </div>

                        <asp:Label ID="lblPatientCode"
                            runat="server"
                            CssClass="portal-identity-code" />

                        <p class="text-muted small mt-2 mb-0">

                            Use this code along with your
                            password to sign in.

                        </p>

                    </div>

                    <div class="col-md-auto">

                        <button type="button"
                            id="btnCopyPatientCode"
                            class="btn portal-copy-btn"
                            onclick="copyPatientCode()">

                            Copy Code

                        </button>

                        <span id="copyCodeStatus"
                              class="small text-muted d-block mt-2"
                              role="status"
                              aria-live="polite"></span>

                    </div>

                </div>

            </div>

            <!-- Healthcare Services Heading -->

            <div class="mt-5 mb-4">

                <h2 class="portal-section-heading">
                    Your Healthcare Services
                </h2>

                <p class="text-muted mb-0">
                    Everything you need to manage your
                    healthcare journey.
                </p>

            </div>

            <!-- Healthcare Service Cards -->

            <div class="row g-4">

                <!-- Book Appointment -->

                <div class="col-md-6 col-lg-4 animate-slide-up">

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

                                <path d="M12 13v5M9.5 15.5h5"/>

                            </svg>

                        </div>

                        <h4>Book Appointment</h4>

                        <p>
                            Find available doctors and book
                            appointments for your healthcare needs.
                        </p>

                        <a runat="server"
                           href="~/Patient/BookAppointment.aspx"
                           class="portal-service-link">

                            Book Appointment &#8594;

                        </a>

                    </div>

                </div>

                <!-- My Appointments -->

                <div class="col-md-6 col-lg-4
                            animate-slide-up animation-delay-1">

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

                        <h4>My Appointments</h4>

                        <p>
                            View your booked appointments
                            and track their current status.
                        </p>

                        <a runat="server"
                           href="~/Patient/MyAppointments.aspx"
                           class="portal-service-link">

                            View Appointments &#8594;

                        </a>

                    </div>

                </div>

                <!-- Medical History -->

                <div class="col-md-6 col-lg-4
                            animate-slide-up animation-delay-2">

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

                                <path d="M8 10h8M8 14h8M8 18h5"/>

                            </svg>

                        </div>

                        <h4>Medical History</h4>

                        <p>
                            Access previous consultations
                            and medical records created
                            by your doctors.
                        </p>

                        <a runat="server"
                           href="~/Patient/MedicalHistory.aspx"
                           class="portal-service-link">

                            View Medical History &#8594;

                        </a>

                    </div>

                </div>

                <!-- Digital Prescriptions -->

                <div class="col-md-6 col-lg-4 animate-slide-up">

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

                        <h4>My Prescriptions</h4>

                        <p>
                            View digital prescriptions,
                            medication instructions and
                            follow-up information.
                        </p>

                        <a runat="server"
                           href="~/Patient/MyPrescriptions.aspx"
                           class="portal-service-link">

                            View Prescriptions &#8594;

                        </a>

                    </div>

                </div>

                <!-- Laboratory Reports -->

                <div class="col-md-6 col-lg-4
                            animate-slide-up animation-delay-1">

                    <div class="portal-service-card">

                        <div class="portal-service-icon">

                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.7"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <path d="M9 3h6M10 3v7L4 19
                                         a1.5 1.5 0 0 0 1.3 2h13.4
                                         a1.5 1.5 0 0 0 1.3-2
                                         l-6-9V3"/>

                                <path d="M7 15h10"/>

                                <circle cx="11" cy="18" r="0.7"/>

                            </svg>

                        </div>

                        <h4>Laboratory Reports</h4>

                        <p>
                            Access diagnostic laboratory
                            reports associated with your
                            patient account.
                        </p>

                        <a runat="server"
                           href="~/Patient/MyLabReports.aspx"
                           class="portal-service-link">

                            View Lab Reports &#8594;

                        </a>

                    </div>

                </div>

                <!-- Patient Profile -->

                <div class="col-md-6 col-lg-4
                            animate-slide-up animation-delay-2">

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

                            </svg>

                        </div>

                        <h4>My Profile</h4>

                        <p>
                            View your registered information
                            and maintain your personal
                            healthcare profile.
                        </p>

                        <a runat="server"
                           href="~/Patient/MyProfile.aspx"
                           class="portal-service-link">

                            Manage Profile &#8594;

                        </a>

                    </div>

                </div>

            </div>

            <!-- AI-Assisted Recommendation -->

            <div class="portal-ai-banner mt-5 animate-fade-in">

                <div class="row align-items-center g-4">

                    <div class="col-lg-9">

                        <span class="portal-tag">

                            AI-ASSISTED HEALTHCARE

                        </span>

                        <h2>

                            Not Sure Which Doctor to Consult?

                        </h2>

                        <p class="mt-3">

                            Select your symptoms and let our
                            rule-based recommendation engine
                            suggest a suitable medical
                            specialization and eligible doctors.

                        </p>

                        <a runat="server"
                           href="~/Patient/SymptomAssessment.aspx"
                           class="btn btn-healthcare px-4 py-3 mt-2">

                            Start Symptom Assessment &#8594;

                        </a>

                        <div class="portal-ai-disclaimer">

                            Recommendations are intended for
                            preliminary healthcare guidance.
                            They do not replace professional
                            medical diagnosis or treatment.

                        </div>

                    </div>

                    <div class="col-lg-3 d-none d-lg-block">

                        <div class="portal-ai-symbol">

                            <svg viewBox="0 0 120 120"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="2"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <circle cx="60" cy="60"
                                        r="53" opacity="0.2"/>

                                <circle cx="60" cy="60"
                                        r="43" opacity="0.4"/>

                                <rect x="35" y="35"
                                      width="50" height="50"
                                      rx="12"/>

                                <path d="M45 25v10M60 25v10M75 25v10"/>

                                <path d="M45 85v10M60 85v10M75 85v10"/>

                                <path d="M25 45h10M25 60h10M25 75h10"/>

                                <path d="M85 45h10M85 60h10M85 75h10"/>

                                <path d="M42 60h10l5-12
                                         7 24 5-12h9"
                                      stroke-width="3"/>

                            </svg>

                        </div>

                    </div>

                </div>

            </div>

            <!-- Logout -->

            <div class="d-flex justify-content-end mt-4">

                <asp:Button ID="btnLogout"
                    runat="server"
                    Text="Logout"
                    CssClass="btn btn-outline-danger px-4"
                    CausesValidation="false"
                    OnClick="btnLogout_Click" />

            </div>

        </div>

    </section>

    <!-- Patient Code Clipboard Function -->

    <script>

function copyPatientCode() {

    var codeElement = document.getElementById(
                '<%= lblPatientCode.ClientID %>'
            );

            var copyButton = document.getElementById(
                "btnCopyPatientCode"
            );

            var status = document.getElementById(
                "copyCodeStatus"
            );

            if (!codeElement || !copyButton || !status) {
                return;
            }

            var code = codeElement.textContent.trim();

            if (!code) {
                status.textContent = "Patient code unavailable.";
                return;
            }

            if (navigator.clipboard && window.isSecureContext) {

                navigator.clipboard.writeText(code)

                    .then(function () {

                        copyButton.textContent = "Copied!";
                        status.textContent = "Patient code copied.";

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
