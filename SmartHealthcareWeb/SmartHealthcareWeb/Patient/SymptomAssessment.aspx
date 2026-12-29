
<%@ Page Title="Smart Health Recommendation"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="SymptomAssessment.aspx.cs"
    Inherits="SmartHealthcareWeb.Patient.SymptomAssessment" %>

<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="assessment-page">

        <div class="container">

            <!-- AI Recommendation Hero -->

            <div class="assessment-hero animate-fade-in">

                <div class="row align-items-center g-4">

                    <div class="col-lg-9">

                        <span class="assessment-tag">
                            SMARTHEALTHCARE |
                            INTELLIGENT HEALTH ASSISTANCE
                        </span>

                        <h1>Smart Health Recommendation</h1>

                        <p class="mb-0">

                            Receive preliminary healthcare guidance
                            through our rule-based intelligent
                            recommendation system. Select your
                            symptoms to discover a suggested medical
                            specialization and matching doctors.

                        </p>

                    </div>

                    <div class="col-lg-3 d-none d-lg-block">

                        <div class="assessment-hero-icon">

                            <svg viewBox="0 0 120 120"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="2"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <circle cx="60" cy="60"
                                        r="55" opacity="0.25"/>

                                <circle cx="60" cy="60"
                                        r="45" opacity="0.45"/>

                                <rect x="37" y="37"
                                      width="46" height="46"
                                      rx="12"/>

                                <path d="M60 47v26M47 60h26"
                                      stroke-width="5"/>

                                <path d="M45 37V22h-9
                                         M75 37V22h9
                                         M45 83v15h-9
                                         M75 83v15h9
                                         M37 45H22v-9
                                         M83 75h15v9
                                         M37 75H22v9
                                         M83 45h15v-9"/>

                                <circle cx="33" cy="22" r="3"/>
                                <circle cx="87" cy="22" r="3"/>
                                <circle cx="33" cy="98" r="3"/>
                                <circle cx="87" cy="98" r="3"/>
                                <circle cx="22" cy="33" r="3"/>
                                <circle cx="98" cy="33" r="3"/>
                                <circle cx="22" cy="87" r="3"/>
                                <circle cx="98" cy="87" r="3"/>

                            </svg>

                        </div>

                    </div>

                </div>

            </div>

            <!-- Three-Step Workflow -->

            <div class="row g-3 mt-3 mb-4">

                <div class="col-md-4 animate-slide-up">

                    <div class="assessment-step">

                        <div class="assessment-step-number">
                            01
                        </div>

                        <div>
                            <h6>Select Symptoms</h6>
                            <p>Choose symptoms you experience.</p>
                        </div>

                    </div>

                </div>

                <div class="col-md-4 animate-slide-up
                            animation-delay-1">

                    <div class="assessment-step">

                        <div class="assessment-step-number">
                            02
                        </div>

                        <div>
                            <h6>Intelligent Analysis</h6>
                            <p>Evaluate predefined symptom rules.</p>
                        </div>

                    </div>

                </div>

                <div class="col-md-4 animate-slide-up
                            animation-delay-2">

                    <div class="assessment-step">

                        <div class="assessment-step-number">
                            03
                        </div>

                        <div>
                            <h6>Get Recommendation</h6>
                            <p>Discover suitable healthcare guidance.</p>
                        </div>

                    </div>

                </div>

            </div>

            <!-- Symptom Selection -->

            <div class="assessment-card mb-4 animate-slide-up">

                <h2 class="mb-2">
                    How are you feeling?
                </h2>

                <p class="text-muted mb-4">
                    Select all symptoms that apply to you.
                </p>

                <asp:CheckBoxList
                    ID="cblSymptoms"
                    runat="server"
                    RepeatLayout="Flow"
                    RepeatDirection="Horizontal"
                    CssClass="symptom-grid">

                    <asp:ListItem Value="fever">
                        Fever
                    </asp:ListItem>

                    <asp:ListItem Value="cough">
                        Cough
                    </asp:ListItem>

                    <asp:ListItem Value="headache">
                        Headache
                    </asp:ListItem>

                    <asp:ListItem Value="skin rash">
                        Skin Rash
                    </asp:ListItem>

                    <asp:ListItem Value="itching">
                        Itching
                    </asp:ListItem>

                    <asp:ListItem Value="joint pain">
                        Joint Pain
                    </asp:ListItem>

                    <asp:ListItem Value="back pain">
                        Back Pain
                    </asp:ListItem>

                    <asp:ListItem Value="ear pain">
                        Ear Pain
                    </asp:ListItem>

                    <asp:ListItem Value="sore throat">
                        Sore Throat
                    </asp:ListItem>

                    <asp:ListItem Value="chest pain">
                        Chest Pain
                    </asp:ListItem>

                    <asp:ListItem Value="severe breathing difficulty">
                        Severe Breathing Difficulty
                    </asp:ListItem>

                    <asp:ListItem Value="loss of consciousness">
                        Loss of Consciousness
                    </asp:ListItem>

                </asp:CheckBoxList>

                
                <!-- Symptom Selection Toolbar -->

                <div class="symptom-toolbar">

                    <span id="selectedSymptomCount"
                          class="symptom-counter"
                          role="status"
                          aria-live="polite">

                        0 symptoms selected

                    </span>

                    <button type="button"
                            id="btnClearSymptoms"
                            class="btn-clear-symptoms"
                            disabled="disabled">

                        <svg width="17"
                             height="17"
                             viewBox="0 0 24 24"
                             fill="none"
                             stroke="currentColor"
                             stroke-width="1.8"
                             stroke-linecap="round"
                             stroke-linejoin="round"
                             aria-hidden="true">

                            <path d="M3 12a9 9 0 1 0 9-9
                                     a9 9 0 0 0-6.5 2.5L3 8"/>

                            <path d="M3 3v5h5"/>

                        </svg>

                        Clear Selection

                    </button>

                </div>

                <!-- Medical Safety Disclaimer -->

                <div class="assessment-disclaimer mt-4 mb-4">

                    <div class="d-flex align-items-start gap-3">

                        <div class="flex-shrink-0">

                            <svg width="28" height="28"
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

                            <strong>Important Medical Disclaimer</strong>

                            <div class="mt-1">

                                This tool provides general specialty
                                guidance, not a medical diagnosis.
                                For chest pain, severe breathing
                                difficulty, loss of consciousness,
                                or another medical emergency, seek
                                emergency medical care immediately.
                                Do not wait for a recommendation.

                            </div>

                        </div>

                    </div>

                </div>

                <!-- Validation Message -->

                <asp:Label
                    ID="lblAssessmentMessage"
                    runat="server"
                    Visible="false"
                    CssClass="alert alert-danger d-block mb-3" />

                <!-- Recommendation Button -->

                <asp:Button
                    ID="btnGetRecommendation"
                    runat="server"
                    Text="Get Health Recommendation"
                    CssClass="btn btn-healthcare assessment-submit"
                    Enabled="true"
                    OnClick="btnGetRecommendation_Click" />

            </div>

            <!-- Recommendation Result -->

            <asp:Panel
                ID="pnlRecommendation"
                runat="server"
                Visible="false"
                CssClass="assessment-result mb-4 animate-slide-up">

                <div class="d-flex align-items-center gap-3 mb-4">

                    <div class="portal-service-icon mb-0">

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
                                  rx="1"/>

                            <path d="M8 12l3 3 5-6"/>

                        </svg>

                    </div>

                    <div>

                        <h2 class="mb-1">
                            Your Health Recommendation
                        </h2>

                        <p class="text-muted small mb-0">
                            Rule-based symptom assessment result
                        </p>

                    </div>

                </div>

                <div class="row g-3 mb-4">

                    <div class="col-md-8">

                        <div class="assessment-result-box">

                            <span class="assessment-result-label">
                                Suggested Medical Specialization
                            </span>

                            <asp:Label
                                ID="lblRecommendedSpecialization"
                                runat="server"
                                CssClass="assessment-specialization" />

                        </div>

                    </div>

                    <div class="col-md-4">

                        <div class="assessment-result-box">

                            <span class="assessment-result-label">
                                Urgency Level
                            </span>

                            <asp:Label
                                ID="lblUrgencyLevel"
                                runat="server"
                                CssClass="assessment-urgency" />

                        </div>

                    </div>

                </div>

                <h5 class="fw-bold mb-3">
                    Recommended Next Steps
                </h5>

                <p class="assessment-result-text">

                    <asp:Label
                        ID="lblRecommendationText"
                        runat="server" />

                </p>

                <hr />

                <p class="text-muted small mb-0">

                    This result is generated using predefined
                    recommendation rules. It does not replace
                    evaluation by a qualified medical professional.

                </p>

            </asp:Panel>

            <!-- Recommended Doctors -->

            <asp:Panel
                ID="pnlRecommendedDoctors"
                runat="server"
                Visible="false"
                CssClass="assessment-card mt-4 animate-slide-up">

                <div class="d-flex align-items-center gap-3 mb-4">

                    <div class="portal-service-icon mb-0">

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

                    <div>

                        <h2 class="mb-1">
                            Recommended Doctors
                        </h2>

                        <p class="text-muted small mb-0">
                            Matching healthcare professionals
                        </p>

                    </div>

                </div>

                <asp:Label
                    ID="lblDoctorRecommendationMessage"
                    runat="server"
                    CssClass="text-muted d-block mb-3" />

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvRecommendedDoctors"
                        runat="server"
                        AutoGenerateColumns="false"
                        GridLines="None"
                        CssClass="table table-hover assessment-doctors-table"
                        EmptyDataText="No matching available doctors found.">

                        <Columns>

                            <asp:BoundField
                                DataField="DoctorCode"
                                HeaderText="Doctor Code"
                                HtmlEncode="true" />

                            <asp:BoundField
                                DataField="FullName"
                                HeaderText="Doctor Name"
                                HtmlEncode="true" />

                            <asp:BoundField
                                DataField="Specialization"
                                HeaderText="Specialization"
                                HtmlEncode="true" />

                            <asp:BoundField
                                DataField="ConsultationFee"
                                HeaderText="Consultation Fee"
                                DataFormatString="₹{0:0.00}" />

                        </Columns>

                    </asp:GridView>

                </div>

                <div class="mt-4">

                    <a runat="server"
                       href="~/Patient/BookAppointment.aspx"
                       class="btn btn-healthcare px-4 py-3">

                        Book an Appointment &#8594;

                    </a>

                </div>

            </asp:Panel>

            <!-- Back to Dashboard -->

            <div class="mt-4">

                <a runat="server"
                   href="~/Patient/Dashboard.aspx"
                   class="auth-link">

                    &#8592; Back to Patient Dashboard

                </a>

            </div>

        </div>

    </section>

    <!-- Live Symptom Selection Counter -->

   
<script>

function initializeSymptomSelection() {

    var symptomList = document.getElementById(
            '<%= cblSymptoms.ClientID %>'
        );

        var counter = document.getElementById(
            'selectedSymptomCount'
        );

        var clearButton = document.getElementById(
            'btnClearSymptoms'
        );

        if (!symptomList || !counter || !clearButton) {
            return;
        }

        var checkboxes = Array.from(
            symptomList.querySelectorAll(
                'input[type="checkbox"]'
            )
        );

        var emergencySymptoms = [
            'chest pain',
            'severe breathing difficulty',
            'loss of consciousness'
        ];

        // Group each checkbox and its label
        // into an individual symptom card.

        checkboxes.forEach(function (checkbox) {

            var label = Array.from(
                symptomList.querySelectorAll('label')
            ).find(function (item) {
                return item.htmlFor === checkbox.id;
            });

            if (!label) {
                return;
            }

            var card = document.createElement('div');

            card.className = 'symptom-option';

            var symptomName =
                label.textContent.trim().toLowerCase();

            if (emergencySymptoms.includes(symptomName)) {

                card.classList.add('is-emergency');

            }

            // Preserve original ASP.NET checkbox
            // IDs, names and submitted values.

            symptomList.appendChild(card);

            card.appendChild(checkbox);
            card.appendChild(label);

            // Allow clicking anywhere on the card.

            card.addEventListener('click', function (event) {

                if (event.target === card) {
                    checkbox.click();
                }

            });

            checkbox.addEventListener(
                'change',
                updateSymptomSelection
            );

        });

        // Remove empty layout elements generated
        // by the original CheckBoxList.

        Array.from(symptomList.children)
            .forEach(function (element) {

                if (element.tagName === 'BR') {

                    element.remove();

                } else if (
                    element.tagName === 'SPAN' &&
                    element.children.length === 0 &&
                    element.textContent.trim() === ''
                ) {

                    element.remove();

                }

            });

        // Update counter and selected card styling.

        function updateSymptomSelection() {

            var count = 0;

            checkboxes.forEach(function (checkbox) {

                var card = checkbox.closest(
                    '.symptom-option'
                );

                if (checkbox.checked) {
                    count++;
                }

                if (card) {

                    card.classList.toggle(
                        'is-selected',
                        checkbox.checked
                    );

                }

            });

            counter.textContent = count +
                (count === 1
                    ? ' symptom selected'
                    : ' symptoms selected');

            clearButton.disabled = count === 0;

        }

        // Clear all selected symptoms.

        clearButton.addEventListener('click', function () {

            checkboxes.forEach(function (checkbox) {

                checkbox.checked = false;

            });

            updateSymptomSelection();

        });

        // Restore visual state after ASP.NET postback.

        updateSymptomSelection();

    }

    document.addEventListener(
        'DOMContentLoaded',
        initializeSymptomSelection
    );

</script>

</asp:Content>
