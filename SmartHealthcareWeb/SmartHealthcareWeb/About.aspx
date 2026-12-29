
<%@ Page Title="About Us" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="SmartHealthcareWeb.About" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <!-- About Hero -->
    <section class="public-page-hero">
        <div class="container">
            <div class="row align-items-center g-5">

                <div class="col-lg-7 animate-slide-up">

                    <span class="public-page-tag">
                        ABOUT SMARTHEALTHCARE
                    </span>

                    <h1 class="public-page-title">
                        Connecting Healthcare
                        Through Technology
                    </h1>

                    <p class="public-page-description mt-4">
                        SmartHealthcare is an AI-powered
                        healthcare monitoring and recommendation
                        system designed to connect patients,
                        doctors, hospitals and administrators
                        through one integrated digital platform.
                    </p>

                    <p class="public-page-description">
                        Our system simplifies appointment
                        management, medical record access,
                        digital prescriptions, laboratory reports
                        and intelligent healthcare guidance.
                    </p>

                    <a href="#our-mission"
                       class="btn btn-healthcare btn-lg mt-3">
                        Discover Our Platform &#8595;
                    </a>

                </div>

                <div class="col-lg-5 animate-fade-in">

                    <img runat="server"
                         src="~/Content/Images/healthcare-about.jpg"
                         class="public-page-image"
                         alt="Healthcare professionals working together" />

                </div>

            </div>
        </div>
    </section>

    <!-- Mission and Vision -->
    <section id="our-mission"
             class="public-section"
             style="scroll-margin-top: 100px;">

        <div class="container">

            <div class="text-center mb-5">
                <span class="public-page-tag">
                    OUR PURPOSE
                </span>

                <h2 class="public-section-heading">
                    Mission and Vision
                </h2>
            </div>

            <div class="row g-4">

                <div class="col-md-6">
                    <div class="info-card animate-slide-up">

                        <div class="info-icon">
                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.8"
                                 aria-hidden="true">
                                <circle cx="12" cy="12" r="9"/>
                                <circle cx="12" cy="12" r="5"/>
                                <circle cx="12" cy="12" r="1"/>
                            </svg>
                        </div>

                        <h4>Our Mission</h4>

                        <p class="text-muted">
                            To simplify healthcare information
                            management by providing a common
                            digital platform with role-based
                            access, connected records and
                            explainable recommendations.
                        </p>

                    </div>
                </div>

                <div class="col-md-6">
                    <div class="info-card animate-slide-up animation-delay-1">

                        <div class="info-icon">
                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.8"
                                 aria-hidden="true">
                                <path d="M2 12s4-7 10-7
                                         10 7 10 7
                                         -4 7-10 7
                                         -10-7-10-7z"/>
                                <circle cx="12" cy="12" r="3"/>
                            </svg>
                        </div>

                        <h4>Our Vision</h4>

                        <p class="text-muted">
                            To explore a connected healthcare
                            ecosystem where digital technology
                            and artificial intelligence support
                            accessible and organized healthcare
                            services.
                        </p>

                    </div>
                </div>

            </div>
        </div>
    </section>

    <!-- User Roles -->
    <section class="public-section public-accent-section">
        <div class="container">

            <div class="text-center mb-5">
                <span class="public-page-tag">
                    CONNECTED HEALTHCARE
                </span>

                <h2 class="public-section-heading">
                    Our Healthcare Ecosystem
                </h2>

                <p class="text-muted">
                    Four dedicated user roles.
                    One integrated platform.
                </p>
            </div>

            <div class="row g-4">

                <div class="col-md-6 col-lg-3">
                    <div class="info-card">

                        <div class="info-icon">
                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.8"
                                 aria-hidden="true">
                                <circle cx="12" cy="7" r="4"/>
                                <path d="M4 21v-2a8 8 0 0 1
                                         16 0v2"/>
                            </svg>
                        </div>

                        <h5>Patient</h5>

                        <p class="text-muted">
                            Manage personal profiles,
                            book appointments, access
                            medical records and receive
                            symptom-based recommendations.
                        </p>

                    </div>
                </div>

                <div class="col-md-6 col-lg-3">
                    <div class="info-card">

                        <div class="info-icon">
                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.8"
                                 aria-hidden="true">
                                <path d="M4 3v6a5 5 0 0 0
                                         10 0V3"/>
                                <path d="M4 3h2M12 3h2"/>
                                <path d="M9 14v2a6 6 0 0 0
                                         12 0v-2"/>
                                <circle cx="21" cy="12" r="2"/>
                            </svg>
                        </div>

                        <h5>Doctor</h5>

                        <p class="text-muted">
                            Manage professional profiles,
                            approve appointments, create
                            medical records and issue
                            digital prescriptions.
                        </p>

                    </div>
                </div>

                <div class="col-md-6 col-lg-3">
                    <div class="info-card">

                        <div class="info-icon">
                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.8"
                                 aria-hidden="true">
                                <rect x="3" y="3" width="18"
                                      height="18" rx="2"/>
                                <path d="M12 6v6M9 9h6"/>
                                <path d="M9 21v-5h6v5"/>
                            </svg>
                        </div>

                        <h5>Hospital Manager</h5>

                        <p class="text-muted">
                            Manage hospital information,
                            affiliated doctors, appointments,
                            laboratory reports and payment
                            information.
                        </p>

                    </div>
                </div>

                <div class="col-md-6 col-lg-3">
                    <div class="info-card">

                        <div class="info-icon">
                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.8"
                                 aria-hidden="true">
                                <path d="M12 2l9 4v6
                                         c0 5-9 10-9 10
                                         S3 17 3 12V6z"/>
                                <path d="m8 12 3 3 5-6"/>
                            </svg>
                        </div>

                        <h5>Administrator</h5>

                        <p class="text-muted">
                            Verify hospitals, doctors and
                            laboratories, review professional
                            certificates and manage provider
                            verification.
                        </p>

                    </div>
                </div>

            </div>
        </div>
    </section>

    <!-- Artificial Intelligence -->
    <section class="public-section">
        <div class="container">

            <div class="row align-items-center g-4">

                <div class="col-lg-6">

                    <span class="public-page-tag">
                        EMERGING TECHNOLOGY
                    </span>

                    <h2 class="public-section-heading">
                        Artificial Intelligence in
                        SmartHealthcare
                    </h2>

                    <p class="public-page-description mt-4">
                        SmartHealthcare incorporates
                        rule-based reasoning, an approach
                        associated with symbolic artificial
                        intelligence.
                    </p>

                    <p class="public-page-description">
                        The recommendation engine evaluates
                        patient-selected symptoms against
                        predefined rules to suggest medical
                        specializations and identify
                        predefined emergency warning signs.
                    </p>

                    <p class="text-muted">
                        Recommendations are intended for
                        preliminary healthcare navigation.
                        They do not replace professional
                        medical diagnosis or treatment.
                    </p>

                </div>

                <div class="col-lg-6">
                    <div class="info-card">

                        <h4>Intelligent Features</h4>

                        <ul class="list-group list-group-flush">

                            <li class="list-group-item py-3">
                                Symptom-based assessment
                            </li>

                            <li class="list-group-item py-3">
                                Rule-based specialization
                                recommendations
                            </li>

                            <li class="list-group-item py-3">
                                Verified and available doctor
                                matching
                            </li>

                            <li class="list-group-item py-3">
                                Emergency warning guidance
                            </li>

                            <li class="list-group-item py-3">
                                Explainable recommendation logic
                            </li>

                        </ul>

                    </div>
                </div>

            </div>

        </div>
    </section>

    <!-- Project Technology -->
    <section class="public-section public-accent-section">
        <div class="container">

            <div class="text-center mb-5">

                <span class="public-page-tag">
                    OUR TECHNOLOGY
                </span>

                <h2 class="public-section-heading">
                    Technologies Behind SmartHealthcare
                </h2>

            </div>

            <div class="row g-4 text-center">

                <div class="col-md-6 col-lg-3">
                    <div class="info-card">
                        <h4>ASP.NET</h4>
                        <p class="text-muted mb-0">
                            Web Forms and C#
                        </p>
                    </div>
                </div>

                <div class="col-md-6 col-lg-3">
                    <div class="info-card">
                        <h4>MongoDB</h4>
                        <p class="text-muted mb-0">
                            Document-oriented Database
                        </p>
                    </div>
                </div>

                <div class="col-md-6 col-lg-3">
                    <div class="info-card">
                        <h4>Bootstrap</h4>
                        <p class="text-muted mb-0">
                            Responsive User Interface
                        </p>
                    </div>
                </div>

                <div class="col-md-6 col-lg-3">
                    <div class="info-card">
                        <h4>Symbolic AI</h4>
                        <p class="text-muted mb-0">
                            Rule-Based Recommendation
                        </p>
                    </div>
                </div>

            </div>
        </div>
    </section>

    <!-- Final Banner -->
    <section class="public-section">
        <div class="container">

            <div class="public-cta">

                <h2>Experience Connected Healthcare</h2>

                <p class="mt-3">
                    Discover our integrated healthcare
                    management and recommendation platform.
                </p>

                <a runat="server"
                   href="~/ChooseRegistration.aspx"
                   class="btn btn-light btn-lg px-4 mt-3">
                    Get Started
                </a>

            </div>

        </div>
    </section>

</asp:Content>
