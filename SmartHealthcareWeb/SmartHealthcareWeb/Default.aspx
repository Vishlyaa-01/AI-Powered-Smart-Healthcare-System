<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="SmartHealthcareWeb._Default" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <style>
        .hero-section {
            background: linear-gradient( 120deg, #e0f4f5 0%, #f7fafc 70% );
            padding: 80px 0;
            position: relative;
            overflow: hidden;
        }

        .hero-eyebrow {
            display: inline-block;
            background-color: #d4eeef;
            color: #087f8c;
            padding: 8px 16px;
            border-radius: 30px;
            font-size: 0.8rem;
            font-weight: 700;
            letter-spacing: 1px;
            margin-bottom: 22px;
        }

        .hero-image-wrapper {
            position: relative;
            max-width: 480px;
            margin: 0 auto;
        }

        .hero-image {
            width: 100%;
            height: 460px;
            object-fit: cover;
            object-position: center 25%;
            border-radius: 24px;
            box-shadow: 0 20px 45px rgba(16, 42, 67, 0.15);
        }

        .hero-image-label {
            position: absolute;
            bottom: 20px;
            left: 20px;
            right: 20px;
            background: rgba(255, 255, 255, 0.96);
            padding: 18px;
            border-radius: 14px;
            text-align: left;
            box-shadow: 0 8px 25px rgba(16, 42, 67, 0.12);
        }

            .hero-image-label strong {
                color: #087f8c;
                font-size: 1.1rem;
            }

        .hero-benefits {
            display: flex;
            flex-wrap: wrap;
            gap: 20px;
            margin-top: 28px;
            color: #52657a;
            font-size: 0.9rem;
            font-weight: 500;
        }

            .hero-benefits span::before {
                content: "\2713";
                color: #087f8c;
                font-weight: bold;
                margin-right: 7px;
            }

        #services {
            scroll-margin-top: 100px;
        }

        @media (max-width: 991.98px) {
            .hero-section {
                padding: 55px 0;
            }

            .hero-image {
                height: 380px;
            }
        }

        @media (max-width: 575.98px) {
            .hero-image {
                height: 320px;
            }

            .hero-image-label {
                bottom: 10px;
                left: 10px;
                right: 10px;
                padding: 12px;
            }
        }

        .hero-title {
            font-size: clamp(2rem, 4vw, 3.3rem);
            font-weight: 700;
            color: #102a43;
        }

        .hero-highlight {
            color: #087f8c;
        }

        .hero-description {
            font-size: 1.1rem;
            color: #52657a;
            line-height: 1.8;
        }

        .section-padding {
            padding: 75px 0;
        }

        .section-title {
            font-weight: 700;
            color: #102a43;
        }


        .healthcare-card {
            background: #ffffff;
            border: 1px solid #e4edf2;
            border-radius: 18px;
            padding: 30px;
            height: 100%;
            position: relative;
            overflow: hidden;
            box-shadow: 0 4px 15px rgba(16, 42, 67, 0.04);
            transition: transform 0.3s ease, box-shadow 0.3s ease, border-color 0.3s ease;
        }

            .healthcare-card:hover {
                transform: translateY(-7px);
                border-color: #9dd4d8;
                box-shadow: 0 15px 35px rgba(8, 127, 140, 0.12);
            }

        .card-symbol {
            width: 65px;
            height: 65px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            background: linear-gradient(135deg, #e0f4f5, #f0fafb);
            color: #087f8c;
            border-radius: 16px;
            margin-bottom: 22px;
            transition: background-color 0.3s ease, color 0.3s ease;
        }

            .card-symbol svg {
                width: 32px;
                height: 32px;
            }

        .healthcare-card:hover .card-symbol {
            background: #087f8c;
            color: #ffffff;
        }

        .healthcare-card h4 {
            font-weight: 650;
            margin-bottom: 12px;
        }

        .healthcare-card p {
            margin-bottom: 0;
        }

        @media (prefers-reduced-motion: reduce) {
            .healthcare-card,
            .card-symbol {
                transition: none;
            }

                .healthcare-card:hover {
                    transform: none;
                }
        }


        .ai-section {
            background-color: #eaf6f7;
        }

        .step-number {
            display: inline-flex;
            justify-content: center;
            align-items: center;
            width: 45px;
            height: 45px;
            background: #087f8c;
            color: white;
            border-radius: 50%;
            font-weight: 700;
            margin-bottom: 15px;
        }

        /* Scroll Reveal Animation */

        .reveal-ready .scroll-reveal {
            opacity: 0;
            transform: translateY(25px);
            transition: opacity 0.65s ease, transform 0.65s ease;
        }

            .reveal-ready .scroll-reveal.is-visible {
                opacity: 1;
                transform: translateY(0);
            }

        .reveal-delay-1 {
            transition-delay: 0.1s !important;
        }

        .reveal-delay-2 {
            transition-delay: 0.2s !important;
        }

        /* How It Works Section */

        .workflow-card {
            text-align: center;
            padding: 35px 25px;
        }

            .workflow-card .step-number {
                width: 60px;
                height: 60px;
                font-size: 1.4rem;
                background: linear-gradient(135deg, #087f8c, #066875);
                box-shadow: 0 6px 18px rgba(8, 127, 140, 0.20);
                margin-bottom: 25px;
            }

        /* Call To Action Banner */

        .cta-banner {
            background: linear-gradient(120deg, #102a43, #087f8c);
            border-radius: 24px;
            padding: 60px 30px;
            color: white;
            text-align: center;
            position: relative;
            overflow: hidden;
        }

            .cta-banner h2 {
                color: #ffffff;
                font-weight: 700;
                font-size: clamp(1.8rem, 3vw, 2.5rem);
            }

            .cta-banner p {
                color: #e0f4f5;
                max-width: 650px;
                margin: 20px auto;
                font-size: 1.05rem;
            }

            .cta-banner .btn-light {
                color: #087f8c;
                font-weight: 600;
            }

                .cta-banner .btn-light:hover {
                    background-color: #e0f4f5;
                }

        @media (prefers-reduced-motion: reduce) {
            .reveal-ready .scroll-reveal {
                opacity: 1;
                transform: none;
                transition: none !important;
            }
        }
    </style>


    <!-- Hero Section -->
    <section class="hero-section">
        <div class="container">
            <div class="row align-items-center g-5">

                <!-- Hero Text -->
                <div class="col-lg-7 animate-slide-up">

                    <span class="hero-eyebrow">THE FUTURE OF CONNECTED HEALTHCARE
                    </span>

                    <h1 class="hero-title">Your Health.<br />
                        Your Care.<br />
                        <span class="hero-highlight">Connected.
                        </span>
                    </h1>

                    <p class="hero-description mt-4">
                        Experience a smarter approach to healthcare.
                        Manage medical records, book doctor
                        appointments, access digital prescriptions
                        and receive AI-assisted healthcare
                        recommendations through one integrated
                        platform.
                    </p>

                    <div class="mt-4 d-flex gap-3 flex-wrap">

                        <a runat="server"
                            href="~/ChooseRegistration.aspx"
                            class="btn btn-healthcare btn-lg px-4">Get Started &#8594;
                        </a>

                        <a href="#services"
                            class="btn btn-outline-secondary btn-lg px-4">Explore Services
                        </a>

                    </div>

                    <div class="hero-benefits">
                        <span>Role-based Access</span>
                        <span>Digital Health Records</span>
                        <span>AI-Assisted Guidance</span>
                    </div>

                </div>

                <!-- Hero Photograph -->
                <div class="col-lg-5 animate-fade-in animation-delay-2">

                    <div class="hero-image-wrapper">

                        <img runat="server"
                            src="~/Content/Images/healthcare-hero.jpg"
                            class="hero-image"
                            alt="Healthcare professional wearing a stethoscope" />

                        <div class="hero-image-label">
                            <strong>Smarter Healthcare</strong>

                            <p class="text-muted mb-0 mt-1">
                                Connecting patients, doctors
                                and hospitals.
                            </p>
                        </div>

                    </div>

                </div>

            </div>
        </div>
    </section>


    <!-- Healthcare Services -->
    <section id="services" class="section-padding">
        <div class="container">

            <div class="text-center mb-5">
                <span class="hero-eyebrow">OUR SERVICES</span>

                <h2 class="section-title">Our Healthcare Services
                </h2>

                <p class="text-muted">
                    Everything you need for connected healthcare.
                </p>
            </div>

            <div class="row g-4">

                <!-- Find Doctors -->
                <div class="col-md-6 col-lg-4">
                    <div class="healthcare-card">
                        <div class="card-symbol">
                            <svg viewBox="0 0 24 24"
                                fill="none"
                                stroke="currentColor"
                                stroke-width="1.7"
                                stroke-linecap="round"
                                stroke-linejoin="round"
                                aria-hidden="true">
                                <path d="M4 3v6a5 5 0 0 0 10 0V3" />
                                <path d="M4 3h2M12 3h2" />
                                <path d="M9 14v2a6 6 0 0 0 12 0v-2" />
                                <circle cx="21" cy="12" r="2" />
                            </svg>
                        </div>

                        <h4>Find Doctors</h4>
                        <p class="text-muted">
                            Find verified and available doctors
                            based on specialization and healthcare
                            requirements.
                        </p>
                    </div>
                </div>

                <!-- Hospitals -->
                <div class="col-md-6 col-lg-4">
                    <div class="healthcare-card">
                        <div class="card-symbol">
                            <svg viewBox="0 0 24 24"
                                fill="none"
                                stroke="currentColor"
                                stroke-width="1.7"
                                stroke-linecap="round"
                                stroke-linejoin="round"
                                aria-hidden="true">
                                <rect x="3" y="3" width="18"
                                    height="18" rx="2" />
                                <path d="M9 7v6M15 7v6M9 10h6" />
                                <path d="M9 21v-5h6v5" />
                            </svg>
                        </div>

                        <h4>Hospitals</h4>
                        <p class="text-muted">
                            Connect with registered and verified
                            hospitals and their associated
                            healthcare professionals.
                        </p>
                    </div>
                </div>

                <!-- Laboratories -->
                <div class="col-md-6 col-lg-4">
                    <div class="healthcare-card">
                        <div class="card-symbol">
                            <svg viewBox="0 0 24 24"
                                fill="none"
                                stroke="currentColor"
                                stroke-width="1.7"
                                stroke-linecap="round"
                                stroke-linejoin="round"
                                aria-hidden="true">
                                <path d="M9 3h6M10 3v7l-6 9
                                         a1 1 0 0 0 1 2h14
                                         a1 1 0 0 0 1-2l-6-9V3" />
                                <path d="M7 15h10" />
                                <circle cx="12" cy="18" r="1" />
                            </svg>
                        </div>

                        <h4>Laboratories</h4>
                        <p class="text-muted">
                            Access digital laboratory reports
                            and diagnostic information through
                            your healthcare account.
                        </p>
                    </div>
                </div>

                <!-- Appointments -->
                <div class="col-md-6 col-lg-4">
                    <div class="healthcare-card">
                        <div class="card-symbol">
                            <svg viewBox="0 0 24 24"
                                fill="none"
                                stroke="currentColor"
                                stroke-width="1.7"
                                stroke-linecap="round"
                                stroke-linejoin="round"
                                aria-hidden="true">
                                <rect x="3" y="5" width="18"
                                    height="16" rx="2" />
                                <path d="M7 3v4M17 3v4M3 10h18" />
                                <path d="m9 15 2 2 4-4" />
                            </svg>
                        </div>

                        <h4>Appointments</h4>
                        <p class="text-muted">
                            Book doctor appointments and track
                            their approval status through a
                            convenient digital interface.
                        </p>
                    </div>
                </div>

                <!-- Medical Records -->
                <div class="col-md-6 col-lg-4">
                    <div class="healthcare-card">
                        <div class="card-symbol">
                            <svg viewBox="0 0 24 24"
                                fill="none"
                                stroke="currentColor"
                                stroke-width="1.7"
                                stroke-linecap="round"
                                stroke-linejoin="round"
                                aria-hidden="true">
                                <rect x="5" y="4" width="14"
                                    height="18" rx="2" />
                                <rect x="9" y="2" width="6"
                                    height="4" rx="1" />
                                <path d="M9 11h6M12 8v6M9 18h6" />
                            </svg>
                        </div>

                        <h4>Medical Records</h4>
                        <p class="text-muted">
                            Access consultation history,
                            digital prescriptions and laboratory
                            reports from your patient account.
                        </p>
                    </div>
                </div>

                <!-- AI Health Support -->
                <div class="col-md-6 col-lg-4">
                    <div class="healthcare-card">
                        <div class="card-symbol">
                            <svg viewBox="0 0 24 24"
                                fill="none"
                                stroke="currentColor"
                                stroke-width="1.7"
                                stroke-linecap="round"
                                stroke-linejoin="round"
                                aria-hidden="true">
                                <rect x="5" y="5" width="14"
                                    height="14" rx="3" />
                                <path d="M9 1v4M15 1v4
                                         M9 19v4M15 19v4
                                         M1 9h4M1 15h4
                                         M19 9h4M19 15h4" />
                                <path d="M8 12h2l2-3 2 6 2-3" />
                            </svg>
                        </div>

                        <h4>AI Health Support</h4>
                        <p class="text-muted">
                            Receive symptom-based specialization
                            recommendations, urgency guidance
                            and suitable doctor suggestions.
                        </p>
                    </div>
                </div>

            </div>
        </div>
    </section>


    <!-- AI Feature Section -->
    <section class="ai-section section-padding">
        <div class="container">
            <div class="row align-items-center g-5">

                <div class="col-lg-6">

                    <span class="hero-eyebrow">INTELLIGENT HEALTHCARE
                    </span>

                    <h2 class="section-title">AI-Assisted Healthcare Recommendations
                    </h2>

                    <p class="hero-description mt-3">
                        SmartHealthcare uses a rule-based
                        recommendation engine to evaluate
                        patient-selected symptoms, identify
                        relevant medical specializations
                        and provide preliminary urgency guidance.
                    </p>

                    <p class="hero-description">
                        The system also recommends matching
                        doctors based on their specialization,
                        availability, account eligibility
                        and verification status.
                    </p>

                    <a runat="server"
                        href="~/Patient/SymptomAssessment.aspx"
                        class="btn btn-healthcare btn-lg mt-3">Access Health Recommendations &#8594;
                    </a>

                    <p class="text-muted small mt-4">
                        Available through your patient account.
                        Recommendations are informational and
                        do not replace professional medical
                        advice, diagnosis or treatment.
                    </p>

                </div>

                <div class="col-lg-6">

                    <div class="healthcare-card">

                        <h4 class="mb-4">How Our Recommendation Engine Works
                        </h4>

                        <div class="d-flex align-items-start gap-3 mb-4">
                            <span class="step-number flex-shrink-0">1</span>

                            <div>
                                <h5>Symptom Assessment</h5>
                                <p class="text-muted">
                                    Patients select their
                                    experienced symptoms.
                                </p>
                            </div>
                        </div>

                        <div class="d-flex align-items-start gap-3 mb-4">
                            <span class="step-number flex-shrink-0">2</span>

                            <div>
                                <h5>Rule-Based Analysis</h5>
                                <p class="text-muted">
                                    Predefined rules evaluate
                                    symptoms and urgency.
                                </p>
                            </div>
                        </div>

                        <div class="d-flex align-items-start gap-3 mb-4">
                            <span class="step-number flex-shrink-0">3</span>

                            <div>
                                <h5>Specialization and Doctor Matching</h5>
                                <p class="text-muted">
                                    Receive medical specialization
                                    suggestions and matching
                                    verified, available doctors
                                    for routine assessments.
                                </p>
                            </div>
                        </div>

                        <div class="d-flex align-items-start gap-3">
                            <span class="step-number flex-shrink-0">4</span>

                            <div>
                                <h5>Emergency Guidance</h5>
                                <p class="text-muted">
                                    Recognized emergency symptoms
                                    trigger urgent care guidance
                                    instead of routine doctor
                                    suggestions.
                                </p>
                            </div>
                        </div>

                    </div>

                </div>

            </div>
        </div>
    </section>


    <!-- How It Works -->
    <section class="section-padding">
        <div class="container">

            <div class="text-center mb-5 scroll-reveal">

                <span class="hero-eyebrow">SIMPLE AND CONNECTED
                </span>

                <h2 class="section-title">How SmartHealthcare Works
                </h2>

                <p class="text-muted">
                    Your digital healthcare journey
                    in three simple steps.
                </p>

            </div>

            <div class="row g-4">

                <div class="col-md-4 scroll-reveal">
                    <div class="healthcare-card workflow-card">

                        <span class="step-number">1</span>

                        <h4>Create Your Account</h4>

                        <p class="text-muted">
                            Register on SmartHealthcare and
                            complete your healthcare profile
                            using your unique identification code.
                        </p>

                    </div>
                </div>

                <div class="col-md-4 scroll-reveal reveal-delay-1">
                    <div class="healthcare-card workflow-card">

                        <span class="step-number">2</span>

                        <h4>Manage Your Healthcare</h4>

                        <p class="text-muted">
                            Book doctor appointments, access
                            medical records, prescriptions
                            and laboratory reports.
                        </p>

                    </div>
                </div>

                <div class="col-md-4 scroll-reveal reveal-delay-2">
                    <div class="healthcare-card workflow-card">

                        <span class="step-number">3</span>

                        <h4>Receive Smart Guidance</h4>

                        <p class="text-muted">
                            Select symptoms and receive
                            AI-assisted specialization
                            recommendations and suitable
                            doctor suggestions.
                        </p>

                    </div>
                </div>

            </div>

        </div>
    </section>

    <!-- Call To Action -->
    <section class="pb-5">
        <div class="container">

            <div class="scroll-reveal">
                <div class="cta-banner">

                    <h2>Take Control of Your Healthcare
                    </h2>

                    <p>
                        Your appointments, health records
                        and intelligent healthcare guidance.
                        All in one connected platform.
                    </p>

                    <div class="d-flex justify-content-center
                                gap-3 flex-wrap mt-4">

                        <a runat="server"
                            href="~/ChooseRegistration.aspx"
                            class="btn btn-light btn-lg px-4">Create an Account
                        </a>

                        <a runat="server"
                            href="~/Login.aspx"
                            class="btn btn-outline-light btn-lg px-4">Sign In
                        </a>

                    </div>

                </div>
            </div>

        </div>
    </section>

    <script>
                    document.addEventListener("DOMContentLoaded", function () {

                        if (!("IntersectionObserver" in window)) {
                            return;
                        }

                        if (window.matchMedia(
                            "(prefers-reduced-motion: reduce)"
                        ).matches) {
                            return;
                        }

                        var elements = document.querySelectorAll(
                            ".scroll-reveal, #services .healthcare-card, .ai-section .col-lg-6"
                        );

                        var observer = new IntersectionObserver(
                            function (entries) {

                                entries.forEach(function (entry) {

                                    if (entry.isIntersecting) {

                                        entry.target.classList.add("is-visible");

                                        observer.unobserve(entry.target);

                                    }

                                });

                            },
                            {
                                threshold: 0.12
                            }
                        );

                        document.documentElement.classList.add("reveal-ready");

                        elements.forEach(function (element) {

                            element.classList.add("scroll-reveal");

                            observer.observe(element);

                        });

                    });
    </script>

</asp:Content>

