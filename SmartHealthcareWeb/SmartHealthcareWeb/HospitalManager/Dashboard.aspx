
<%@ Page Title="Hospital Manager Dashboard"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Dashboard.aspx.cs"
    Inherits="SmartHealthcareWeb.HospitalManager.Dashboard" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="portal-dashboard">

        <div class="container">

            <!-- Personalized Welcome Banner -->

            <div class="portal-welcome animate-fade-in">

                <div class="row align-items-center g-4">

                    <div class="col-lg-8">

                        <span class="portal-tag">
                            SMARTHEALTHCARE | HOSPITAL PORTAL
                        </span>

                        <h1 class="portal-welcome-title mb-3">

                            Welcome,

                            <asp:Label ID="lblManagerName"
                                runat="server" />!

                        </h1>

                        <div class="fs-5 fw-semibold mb-3"
                             style="color:#087f8c; overflow-wrap:anywhere;">

                            <asp:Label ID="lblHospitalName"
                                runat="server" />

                        </div>

                        <p class="portal-welcome-description">

                            Manage your healthcare institution,
                            affiliated medical professionals,
                            patient appointments and laboratory
                            services through one connected platform.

                        </p>

                        <a runat="server"
                           href="~/HospitalManager/ViewHospital.aspx"
                           class="btn btn-healthcare px-4 py-3 mt-2">

                            View Hospital Profile &#8594;

                        </a>

                    </div>

                    <div class="col-lg-4">

                        <img runat="server"
                             src="~/Content/Images/hospital-dashboard.jpg"
                             class="portal-welcome-image"
                             alt="Healthcare hospital facility" />

                    </div>

                </div>

            </div>

            <!-- Unique Hospital Identification Code -->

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

                            MY UNIQUE HOSPITAL CODE

                        </div>

                        <asp:Label ID="lblHospitalCode"
                            runat="server"
                            CssClass="portal-identity-code" />

                        <p class="text-muted small mt-2 mb-0">

                            Use this code along with your
                            password to sign in.

                        </p>

                    </div>

                    <div class="col-md-auto">

                        <button type="button"
                            id="btnCopyHospitalCode"
                            class="btn portal-copy-btn"
                            onclick="copyHospitalCode()">

                            Copy Code

                        </button>

                        <span id="copyHospitalCodeStatus"
                              class="small text-muted d-block mt-2"
                              role="status"
                              aria-live="polite"></span>

                    </div>

                </div>

            </div>

            <!-- Hospital Verification Status -->

            <div class="portal-identity-card animate-slide-up
                        animation-delay-1">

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

                                <path d="M12 3l8 3v6
                                         c0 5-8 9-8 9
                                         s-8-4-8-9V6z"/>

                                <path d="M12 8v5M12 16h.01"/>

                            </svg>

                        </div>

                    </div>

                    <div class="col">

                        <h5 class="fw-bold mb-1">

                            Hospital Verification Status

                        </h5>

                        <p class="text-muted small mb-0">

                            Administrator verification of your
                            registered hospital and representative
                            account.

                        </p>

                    </div>

                    <div class="col-md-auto">

                        <asp:Label ID="lblVerificationStatus"
                            runat="server" />

                    </div>

                </div>

            </div>

            <!-- Hospital Management Heading -->

            <div class="mt-5 mb-4">

                <h2 class="portal-section-heading">

                    Hospital Management Services

                </h2>

                <p class="text-muted mb-0">

                    Manage your hospital's operational
                    and healthcare services.

                </p>

            </div>

            <!-- Hospital Management Service Cards -->

            <div class="row g-4">

                <!-- Hospital Profile -->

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

                                <rect x="5" y="3"
                                      width="14" height="18"
                                      rx="2"/>

                                <path d="M12 6v6M9 9h6"/>

                                <path d="M9 21v-5h6v5"/>

                                <path d="M2 21h20"/>

                            </svg>

                        </div>

                        <h4>Hospital Profile</h4>

                        <p>

                            View registered hospital information
                            and manage accepted payment methods,
                            UPI details and payment instructions.

                        </p>

                        <a runat="server"
                           href="~/HospitalManager/ViewHospital.aspx"
                           class="portal-service-link">

                            View Hospital Profile &#8594;

                        </a>

                    </div>

                </div>

                <!-- Affiliated Doctors -->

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

                                <circle cx="9" cy="7" r="3"/>

                                <path d="M2 21v-3
                                         a7 7 0 0 1 14 0v3"/>

                                <path d="M16 4a3 3 0 0 1 0 6"/>

                                <path d="M18 14
                                         a5 5 0 0 1 4 5v2"/>

                            </svg>

                        </div>

                        <h4>Affiliated Doctors</h4>

                        <p>

                            View doctors associated with your
                            registered hospital and access
                            their professional information.

                        </p>

                        <a runat="server"
                           href="~/HospitalManager/ViewDoctors.aspx"
                           class="portal-service-link">

                            View Hospital Doctors &#8594;

                        </a>

                    </div>

                </div>

                <!-- Hospital Appointments -->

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

                                <rect x="3" y="5"
                                      width="18" height="16"
                                      rx="2"/>

                                <path d="M7 3v4M17 3v4M3 10h18"/>

                                <path d="m8 15 3 3 5-6"/>

                            </svg>

                        </div>

                        <h4>Hospital Appointments</h4>

                        <p>

                            Monitor patient appointments
                            scheduled with doctors at your
                            registered healthcare institution.

                        </p>

                        <a runat="server"
                           href="~/HospitalManager/ViewAppointments.aspx"
                           class="portal-service-link">

                            View Appointments &#8594;

                        </a>

                    </div>

                </div>

                <!-- Laboratory Reports -->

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

                            Create digital laboratory reports
                            for registered patients and make
                            diagnostic information accessible
                            through their healthcare accounts.

                        </p>

                        <a runat="server"
                           href="~/HospitalManager/CreateLabReport.aspx"
                           class="portal-service-link">

                            Create Laboratory Report &#8594;

                        </a>

                    </div>

                </div>

            </div>

        </div>

    </section>

    <!-- Hospital Code Clipboard Function -->

    <script>

function copyHospitalCode() {

    var codeElement = document.getElementById(
                '<%= lblHospitalCode.ClientID %>'
            );

            var copyButton = document.getElementById(
                "btnCopyHospitalCode"
            );

            var status = document.getElementById(
                "copyHospitalCodeStatus"
            );

            if (!codeElement || !copyButton || !status) {
                return;
            }

            var code = codeElement.textContent.trim();

            if (!code) {

                status.textContent =
                    "Hospital code unavailable.";

                return;
            }

            if (navigator.clipboard && window.isSecureContext) {

                navigator.clipboard.writeText(code)

                    .then(function () {

                        copyButton.textContent = "Copied!";

                        status.textContent =
                            "Hospital code copied.";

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
