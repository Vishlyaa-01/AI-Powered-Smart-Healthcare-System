
<%@ Page Title="Contact Us" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="SmartHealthcareWeb.Contact" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <!-- Contact Hero -->
    <section class="public-page-hero text-center">
        <div class="container animate-slide-up">

            <span class="public-page-tag">
                GET IN TOUCH
            </span>

            <h1 class="public-page-title">
                Contact SmartHealthcare
            </h1>

            <p class="public-page-description mt-3">
                Project information, application assistance
                and general enquiries.
            </p>

        </div>
    </section>

    <!-- Contact Information -->
    <section class="public-section">
        <div class="container">

            <div class="row g-4">

                <!-- Academic Information -->
                <div class="col-lg-6 animate-slide-up">
                    <div class="info-card">

                        <div class="info-icon">
                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.8"
                                 aria-hidden="true">
                                <path d="M20 10c0 6-8 12-8 12
                                         S4 16 4 10a8 8
                                         0 1 1 16 0z"/>
                                <circle cx="12" cy="10" r="3"/>
                            </svg>
                        </div>

                        <h4>Academic Institution</h4>

                        <div class="contact-detail">

                            <h5>College</h5>

                            <p class="text-muted mb-0">
                                Progressive Education Society's
                                Modern College of Arts, Science
                                and Commerce (Autonomous)
                            </p>

                        </div>

                        <div class="contact-detail">

                            <h5>Location</h5>

                            <p class="text-muted mb-0">
                                Shivajinagar, Pune - 411005<br />
                                Maharashtra, India
                            </p>

                        </div>

                        <div class="contact-detail">

                            <h5>Department</h5>

                            <p class="text-muted mb-0">
                                Department of Computer Science
                            </p>

                        </div>

                        <div class="contact-detail">

                            <h5>Academic Programme</h5>

                            <p class="text-muted mb-0">
                                M.Sc. Computer Science<br />
                                Project on Emerging Trends
                            </p>

                        </div>

                    </div>
                </div>

                <!-- Application Assistance -->
                <div class="col-lg-6 animate-slide-up animation-delay-1">
                    <div class="info-card">

                        <div class="info-icon">
                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.8"
                                 aria-hidden="true">
                                <path d="M3 14v-2a9 9 0 0 1
                                         18 0v2"/>
                                <rect x="3" y="12" width="4"
                                      height="7" rx="2"/>
                                <rect x="17" y="12" width="4"
                                      height="7" rx="2"/>
                                <path d="M21 19a3 3 0 0 1
                                         -3 3h-4"/>
                            </svg>
                        </div>

                        <h4>Application Assistance</h4>

                        <div class="contact-detail">

                            <h5>Already Registered?</h5>

                            <p class="text-muted">
                                Sign in to access your
                                role-specific dashboard
                                and healthcare services.
                            </p>

                            <a runat="server"
                               href="~/Login.aspx"
                               class="btn btn-healthcare">
                                Sign In
                            </a>

                        </div>

                        <div class="contact-detail">

                            <h5>New to SmartHealthcare?</h5>

                            <p class="text-muted">
                                Register as a Patient,
                                Doctor or Hospital Manager.
                            </p>

                            <a runat="server"
                               href="~/ChooseRegistration.aspx"
                               class="btn btn-outline-secondary">
                                Create an Account
                            </a>

                        </div>

                        <div class="contact-detail">

                            <h5>Learn About Our System</h5>

                            <p class="text-muted">
                                Explore our project objectives,
                                features and AI-assisted
                                recommendation capabilities.
                            </p>

                            <a runat="server"
                               href="~/About"
                               class="btn btn-outline-secondary">
                                About SmartHealthcare
                            </a>

                        </div>

                    </div>
                </div>

            </div>

            <!-- Healthcare Notice -->
            <div class="alert alert-warning mt-5">

                <h5 class="alert-heading">
                    Important Healthcare Notice
                </h5>

                <p class="mb-0">
                    SmartHealthcare is an academic
                    healthcare application prototype.
                    It does not provide emergency
                    medical services or replace
                    professional medical advice,
                    diagnosis or treatment.
                    In a medical emergency, seek
                    immediate professional assistance.
                </p>

            </div>

        </div>
    </section>

    <!-- Frequently Asked Questions -->
    <section class="public-section public-accent-section">
        <div class="container">

            <div class="text-center mb-5">

                <span class="public-page-tag">
                    NEED HELP?
                </span>

                <h2 class="public-section-heading">
                    Frequently Asked Questions
                </h2>

            </div>

            <div class="accordion"
                 id="contactFaq">

                <!-- Question 1 -->
                <div class="accordion-item">

                    <h2 class="accordion-header"
                        id="faqHeadingOne">

                        <button class="accordion-button"
                                type="button"
                                data-bs-toggle="collapse"
                                data-bs-target="#faqOne"
                                aria-expanded="true"
                                aria-controls="faqOne">

                            Who can register on SmartHealthcare?

                        </button>

                    </h2>

                    <div id="faqOne"
                         class="accordion-collapse collapse show"
                         aria-labelledby="faqHeadingOne"
                         data-bs-parent="#contactFaq">

                        <div class="accordion-body">

                            Patients, doctors and hospital
                            representatives can register.
                            Doctor and hospital registrations
                            require administrator verification.

                        </div>

                    </div>

                </div>

                <!-- Question 2 -->
                <div class="accordion-item">

                    <h2 class="accordion-header"
                        id="faqHeadingTwo">

                        <button class="accordion-button collapsed"
                                type="button"
                                data-bs-toggle="collapse"
                                data-bs-target="#faqTwo"
                                aria-expanded="false"
                                aria-controls="faqTwo">

                            How do I access my medical records?

                        </button>

                    </h2>

                    <div id="faqTwo"
                         class="accordion-collapse collapse"
                         aria-labelledby="faqHeadingTwo"
                         data-bs-parent="#contactFaq">

                        <div class="accordion-body">

                            Sign in to your Patient account
                            and open Medical History,
                            My Prescriptions or Laboratory
                            Reports from the dashboard.

                        </div>

                    </div>

                </div>

                <!-- Question 3 -->
                <div class="accordion-item">

                    <h2 class="accordion-header"
                        id="faqHeadingThree">

                        <button class="accordion-button collapsed"
                                type="button"
                                data-bs-toggle="collapse"
                                data-bs-target="#faqThree"
                                aria-expanded="false"
                                aria-controls="faqThree">

                            How does the AI recommendation work?

                        </button>

                    </h2>

                    <div id="faqThree"
                         class="accordion-collapse collapse"
                         aria-labelledby="faqHeadingThree"
                         data-bs-parent="#contactFaq">

                        <div class="accordion-body">

                            The system evaluates selected
                            symptoms using predefined rules
                            to recommend a medical specialization
                            and display eligible doctors for
                            routine assessments.

                            It does not diagnose medical
                            conditions.

                        </div>

                    </div>

                </div>

                <!-- Question 4 -->
                <div class="accordion-item">

                    <h2 class="accordion-header"
                        id="faqHeadingFour">

                        <button class="accordion-button collapsed"
                                type="button"
                                data-bs-toggle="collapse"
                                data-bs-target="#faqFour"
                                aria-expanded="false"
                                aria-controls="faqFour">

                            Does SmartHealthcare accept online payments?

                        </button>

                    </h2>

                    <div id="faqFour"
                         class="accordion-collapse collapse"
                         aria-labelledby="faqHeadingFour"
                         data-bs-parent="#contactFaq">

                        <div class="accordion-body">

                            The system maintains hospital
                            and laboratory payment information,
                            including accepted payment methods
                            and instructions.

                            Online payment processing is not
                            currently implemented.

                        </div>

                    </div>

                </div>

            </div>
        </div>
    </section>

</asp:Content>
