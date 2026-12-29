
<%@ Page Title="Admin Dashboard"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Dashboard.aspx.cs"
    Inherits="SmartHealthcareWeb.Admin.Dashboard" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="portal-dashboard">

        <div class="container">

            <!-- Administrator Welcome Banner -->

            <div class="portal-welcome animate-fade-in">

                <div class="row align-items-center g-4">

                    <div class="col-lg-8">

                        <span class="portal-tag">

                            SMARTHEALTHCARE | ADMIN PORTAL

                        </span>

                        <h1 class="portal-welcome-title mb-3">

                            Welcome,

                            <asp:Label ID="lblAdminName"
                                runat="server" />!

                        </h1>

                        <p class="portal-welcome-description">

                            Manage the SmartHealthcare platform,
                            monitor registered users, verify
                            healthcare institutions and review
                            medical professional credentials.

                        </p>

                        <div class="d-flex align-items-center
                                    gap-2 mt-3">

                            <svg width="26" height="26"
                                 viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="#087f8c"
                                 stroke-width="1.7"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <path d="M12 3l8 3v6
                                         c0 5-8 9-8 9
                                         s-8-4-8-9V6z"/>

                                <path d="m8 12 3 3 5-6"/>

                            </svg>

                            <span class="fw-semibold"
                                  style="color:#087f8c;">

                                Administration Portal

                            </span>

                        </div>

                    </div>

                    <div class="col-lg-4">

                        <img runat="server"
                             src="~/Content/Images/admin-dashboard.jpg"
                             class="portal-welcome-image"
                             alt="Healthcare administration office" />

                    </div>

                </div>

            </div>

            <!-- Administration Services Heading -->

            <div class="mt-5 mb-4">

                <h2 class="portal-section-heading">

                    Platform Administration

                </h2>

                <p class="text-muted mb-0">

                    Manage user accounts, healthcare verification
                    and administrative services.

                </p>

            </div>

            <!-- Administration Service Cards -->

            <div class="row g-4">

                <!-- Registered Users -->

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

                                <circle cx="9" cy="7" r="3"/>

                                <path d="M2 21v-3
                                         a7 7 0 0 1 14 0v3"/>

                                <path d="M16 4a3 3 0 0 1 0 6"/>

                                <path d="M18 14
                                         a5 5 0 0 1 4 5v2"/>

                            </svg>

                        </div>

                        <h4>Registered Users</h4>

                        <p>

                            View registered patients, doctors,
                            hospital representatives and other
                            SmartHealthcare user accounts.

                        </p>

                        <a runat="server"
                           href="~/Admin/ViewUsers.aspx"
                           class="portal-service-link">

                            View Registered Users &#8594;

                        </a>

                    </div>

                </div>

                <!-- Hospital Verification -->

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

                                <rect x="5" y="3"
                                      width="14" height="18"
                                      rx="2"/>

                                <path d="M12 6v6M9 9h6"/>

                                <path d="M9 21v-5h6v5"/>

                                <path d="M2 21h20"/>

                            </svg>

                        </div>

                        <h4>Hospital Verification</h4>

                        <p>

                            Review registered hospitals,
                            evaluate hospital representative
                            information and approve eligible
                            healthcare institution accounts.

                        </p>

                        <a runat="server"
                           href="~/Admin/VerifyHospitals.aspx"
                           class="portal-service-link">

                            Verify Hospitals &#8594;

                        </a>

                    </div>

                </div>

                <!-- Doctor Verification -->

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

                                <path d="M5 3v2M11 3v2"/>

                                <path d="M3 5v4
                                         a5 5 0 0 0 10 0V5"/>

                                <path d="M8 14v2
                                         a5 5 0 0 0 10 0v-3"/>

                                <circle cx="18" cy="10" r="3"/>

                            </svg>

                        </div>

                        <h4>Doctor Verification</h4>

                        <p>

                            Review doctor registrations,
                            professional qualifications,
                            medical credentials and
                            supporting certificates.

                        </p>

                        <a runat="server"
                           href="~/Admin/VerifyDoctors.aspx"
                           class="portal-service-link">

                            Verify Doctors &#8594;

                        </a>

                    </div>

                </div>

                <!-- Laboratory Management -->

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

                        <h4>Laboratory Management</h4>

                        <p>

                            Review and verify registered
                            laboratories and maintain
                            laboratory payment methods
                            and payment information.

                        </p>

                        <a runat="server"
                           href="~/Admin/VerifyLaboratories.aspx"
                           class="portal-service-link">

                            Manage Laboratories &#8594;

                        </a>

                    </div>

                </div>

            </div>

            <!-- Experimental AI and Machine Learning -->

            <div class="portal-ai-banner mt-5 animate-fade-in">

                <div class="row align-items-center g-4">

                    <div class="col-lg-9">

                        <span class="portal-tag">

                            RESEARCH &amp; INNOVATION

                        </span>

                        <h2>

                            AI &amp; Machine Learning

                        </h2>

                        <p class="mt-3">

                            Explore the SmartHealthcare
                            experimental machine-learning
                            demonstration trained using
                            CDC NHANES healthcare data.

                        </p>

                        <!-- Research Safety Disclaimer -->

                        <div class="alert alert-warning
                                    small mt-4 mb-3">

                            <div class="d-flex
                                        align-items-start gap-3">

                                <div class="flex-shrink-0">

                                    <svg width="26" height="26"
                                         viewBox="0 0 24 24"
                                         fill="none"
                                         stroke="currentColor"
                                         stroke-width="1.7"
                                         stroke-linecap="round"
                                         stroke-linejoin="round"
                                         aria-hidden="true">

                                        <path d="M10.3 3.9
                                                 L2.6 17.2
                                                 A2 2 0 0 0 4.3 20
                                                 h15.4
                                                 a2 2 0 0 0 1.7-2.8
                                                 L13.7 3.9
                                                 a2 2 0 0 0-3.4 0z"/>

                                        <path d="M12 9v4M12 16h.01"/>

                                    </svg>

                                </div>

                                <div>

                                    <strong>

                                        Research demonstration only.

                                    </strong>

                                    <div class="mt-1">

                                        Uses fictional measurements
                                        and does not provide medical
                                        diagnoses or validated
                                        disease-risk estimates.

                                    </div>

                                </div>

                            </div>

                        </div>

                        <a runat="server"
                           href="~/Admin/MLDemo.aspx"
                           class="btn btn-healthcare px-4 py-3 mt-2">

                            Open ML Demonstration &#8594;

                        </a>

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

                                <!-- Neural Network Connections -->

                                <path d="M30 35L60 25
                                         M30 35L60 60
                                         M30 35L60 95"/>

                                <path d="M30 85L60 25
                                         M30 85L60 60
                                         M30 85L60 95"/>

                                <path d="M60 25L90 45
                                         M60 25L90 75
                                         M60 60L90 45
                                         M60 60L90 75
                                         M60 95L90 45
                                         M60 95L90 75"/>

                                <!-- Neural Network Nodes -->

                                <g fill="#124c5c"
                                   stroke-width="2.5">

                                    <circle cx="30" cy="35" r="7"/>
                                    <circle cx="30" cy="85" r="7"/>

                                    <circle cx="60" cy="25" r="7"/>
                                    <circle cx="60" cy="60" r="7"/>
                                    <circle cx="60" cy="95" r="7"/>

                                    <circle cx="90" cy="45" r="7"/>
                                    <circle cx="90" cy="75" r="7"/>

                                </g>

                            </svg>

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </section>

</asp:Content>
