
<%@ Page Title="ML Demonstration"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="MLDemo.aspx.cs"
    Inherits="SmartHealthcareWeb.Admin.MLDemo"
    Async="true" %>

<asp:Content ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="ml-page">

        <div class="container">

            <!-- Machine Learning Hero -->

            <div class="assessment-hero animate-fade-in">

                <div class="row align-items-center g-4">

                    <div class="col-lg-9">

                        <span class="assessment-tag">

                            SMARTHEALTHCARE |
                            RESEARCH &amp; INNOVATION

                        </span>

                        <h1>
                            Machine Learning Demonstration
                        </h1>

                        <p class="mb-0">

                            Explore experimental healthcare
                            classification using a machine-learning
                            model trained on CDC NHANES data.
                            This demonstration illustrates the
                            integration of machine learning
                            with the SmartHealthcare platform.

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
                                        r="55" opacity="0.2"/>

                                <circle cx="60" cy="60"
                                        r="45" opacity="0.35"/>

                                <!-- Neural Network Connections -->

                                <path d="M25 35L60 25
                                         M25 35L60 60
                                         M25 35L60 95
                                         M25 85L60 25
                                         M25 85L60 60
                                         M25 85L60 95"/>

                                <path d="M60 25L95 40
                                         M60 25L95 80
                                         M60 60L95 40
                                         M60 60L95 80
                                         M60 95L95 40
                                         M60 95L95 80"/>

                                <!-- Neural Network Nodes -->

                                <g fill="#124c5c"
                                   stroke-width="2.5">

                                    <circle cx="25" cy="35" r="7"/>
                                    <circle cx="25" cy="85" r="7"/>

                                    <circle cx="60" cy="25" r="7"/>
                                    <circle cx="60" cy="60" r="7"/>
                                    <circle cx="60" cy="95" r="7"/>

                                    <circle cx="95" cy="40" r="7"/>
                                    <circle cx="95" cy="80" r="7"/>

                                </g>

                            </svg>

                        </div>

                    </div>

                </div>

            </div>

            <!-- Research Information -->

            <div class="row g-3 mt-3 mb-4">

                <!-- Dataset -->

                <div class="col-md-4 animate-slide-up">

                    <div class="ml-info-card">

                        <div class="ml-info-icon">

                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.7"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <ellipse cx="12" cy="5"
                                         rx="8" ry="3"/>

                                <path d="M4 5v14
                                         c0 4 16 4 16 0V5"/>

                                <path d="M4 12c0 4 16 4 16 0"/>

                            </svg>

                        </div>

                        <div>

                            <span class="ml-info-label">
                                Training Dataset
                            </span>

                            <span class="ml-info-value">
                                CDC NHANES
                            </span>

                        </div>

                    </div>

                </div>

                <!-- Technology -->

                <div class="col-md-4 animate-slide-up
                            animation-delay-1">

                    <div class="ml-info-card">

                        <div class="ml-info-icon">

                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.7"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <rect x="6" y="6"
                                      width="12" height="12"
                                      rx="2"/>

                                <rect x="9" y="9"
                                      width="6" height="6"/>

                                <path d="M9 2v4M15 2v4
                                         M9 18v4M15 18v4
                                         M2 9h4M2 15h4
                                         M18 9h4M18 15h4"/>

                            </svg>

                        </div>

                        <div>

                            <span class="ml-info-label">
                                Technology
                            </span>

                            <span class="ml-info-value">
                                Machine Learning
                            </span>

                        </div>

                    </div>

                </div>

                <!-- Environment -->

                <div class="col-md-4 animate-slide-up
                            animation-delay-2">

                    <div class="ml-info-card">

                        <div class="ml-info-icon">

                            <svg viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="1.7"
                                 stroke-linecap="round"
                                 stroke-linejoin="round"
                                 aria-hidden="true">

                                <path d="M9 3h6M10 3v7L4 19
                                         a1.5 1.5 0 0 0 1.3 2
                                         h13.4
                                         a1.5 1.5 0 0 0 1.3-2
                                         l-6-9V3"/>

                                <path d="M7 15h10"/>

                            </svg>

                        </div>

                        <div>

                            <span class="ml-info-label">
                                Environment
                            </span>

                            <span class="ml-info-value">
                                Research Demonstration
                            </span>

                        </div>

                    </div>

                </div>

            </div>

            <!-- Research Safety Disclaimer -->

            <div class="assessment-disclaimer mb-4">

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

                        <strong>
                            Research demonstration only.
                        </strong>

                        <div class="mt-1">

                            This page uses fictional measurements.
                            Results are not diagnoses, validated
                            diabetes-risk estimates, or treatment
                            advice.

                        </div>

                    </div>

                </div>

            </div>

            <!-- ML Input and Output -->

            <div class="row g-4">

                <!-- Fictional Assessment Inputs -->

                <div class="col-lg-7 animate-slide-up">

                    <div class="ml-panel">

                        <div class="ml-panel-heading">

                            <div class="ml-info-icon">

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

                                    <path d="M9 11h6
                                             M9 15h6
                                             M9 19h4"/>

                                </svg>

                            </div>

                            <div>

                                <h2>
                                    Fictional Assessment Inputs
                                </h2>

                                <p>
                                    Predefined demonstration measurements
                                </p>

                            </div>

                        </div>

                        <div class="ml-input-note mb-4">

                            These values are predefined and
                            read-only. No actual patient
                            measurements are required.

                        </div>

                        <div class="row g-4">

                            <!-- Age -->

                            <div class="col-md-6">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="txtAge"
                                    CssClass="form-label ml-field-label"
                                    Text="Age (years)" />

                                <asp:TextBox
                                    ID="txtAge"
                                    runat="server"
                                    CssClass="form-control ml-readonly-input"
                                    Text="55"
                                    ReadOnly="true" />

                            </div>

                            <!-- Gender -->

                            <div class="col-md-6">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="txtGender"
                                    CssClass="form-label ml-field-label"
                                    Text="Gender" />

                                <asp:TextBox
                                    ID="txtGender"
                                    runat="server"
                                    CssClass="form-control ml-readonly-input"
                                    Text="Male"
                                    ReadOnly="true" />

                            </div>

                            <!-- BMI -->

                            <div class="col-md-6">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="txtBMI"
                                    CssClass="form-label ml-field-label"
                                    Text="Body Mass Index (BMI)" />

                                <asp:TextBox
                                    ID="txtBMI"
                                    runat="server"
                                    CssClass="form-control ml-readonly-input"
                                    Text="31.5"
                                    ReadOnly="true" />

                            </div>

                            <!-- Systolic Blood Pressure -->

                            <div class="col-md-6">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="txtSystolic"
                                    CssClass="form-label ml-field-label"
                                    Text="Systolic BP (mmHg)" />

                                <asp:TextBox
                                    ID="txtSystolic"
                                    runat="server"
                                    CssClass="form-control ml-readonly-input"
                                    Text="135"
                                    ReadOnly="true" />

                            </div>

                            <!-- Diastolic Blood Pressure -->

                            <div class="col-md-6">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="txtDiastolic"
                                    CssClass="form-label ml-field-label"
                                    Text="Diastolic BP (mmHg)" />

                                <asp:TextBox
                                    ID="txtDiastolic"
                                    runat="server"
                                    CssClass="form-control ml-readonly-input"
                                    Text="85"
                                    ReadOnly="true" />

                            </div>

                        </div>

                        <div class="mt-4">

                            <asp:Button
                                ID="btnPredict"
                                runat="server"
                                Text="Run ML Demonstration"
                                CssClass="btn btn-healthcare ml-run-button"
                                OnClick="btnPredict_Click"
                                CausesValidation="false" />

                        </div>

                        <p class="text-muted small mt-3 mb-0">

                            Executes the experimental classification
                            through the integrated Python API.

                        </p>

                    </div>

                </div>

                <!-- Model Output -->

                <div class="col-lg-5 animate-slide-up
                            animation-delay-1">

                    <div class="ml-panel">

                        <div class="ml-panel-heading">

                            <div class="ml-info-icon">

                                <svg viewBox="0 0 24 24"
                                     fill="none"
                                     stroke="currentColor"
                                     stroke-width="1.7"
                                     stroke-linecap="round"
                                     stroke-linejoin="round"
                                     aria-hidden="true">

                                    <path d="M3 3v18h18"/>

                                    <path d="M7 16v-4
                                             M12 16V7
                                             M17 16v-7"/>

                                </svg>

                            </div>

                            <div>

                                <h2>Model Output</h2>

                                <p>
                                    Experimental classification result
                                </p>

                            </div>

                        </div>

                        <!-- Predicted Class -->

                        <div class="ml-output-box">

                            <span class="ml-output-label">

                                Predicted Class

                            </span>

                            <asp:Label
                                ID="lblPredictedClass"
                                runat="server"
                                CssClass="ml-output-value"
                                Text="--" />

                            <p class="ml-output-description">

                                Classification label returned
                                by the experimental model.

                            </p>

                        </div>

                        <!-- Model Score -->

                        <div class="ml-output-box ml-output-score">

                            <span class="ml-output-label">

                                Model Score

                            </span>

                            <asp:Label
                                ID="lblModelScore"
                                runat="server"
                                CssClass="ml-output-value"
                                Text="--" />

                            <p class="ml-output-description">

                                Raw model score displayed to
                                four decimal places. This is
                                not a validated disease-risk
                                estimate.

                            </p>

                        </div>

                        <div aria-live="polite">

                            <asp:Label
                                ID="lblModelMessage"
                                runat="server"
                                CssClass="ml-message" />

                        </div>

                    </div>

                </div>

            </div>

            <!-- Recent Demonstration History -->

            <div class="ml-panel mt-4 animate-slide-up">

                <div class="ml-panel-heading">

                    <div class="ml-info-icon">

                        <svg viewBox="0 0 24 24"
                             fill="none"
                             stroke="currentColor"
                             stroke-width="1.7"
                             stroke-linecap="round"
                             stroke-linejoin="round"
                             aria-hidden="true">

                            <path d="M3 12a9 9 0 1 0 9-9
                                     a9 9 0 0 0-6.5 2.5L3 8"/>

                            <path d="M3 3v5h5"/>

                            <path d="M12 7v5l3 2"/>

                        </svg>

                    </div>

                    <div>

                        <h2>
                            Recent Demonstration History
                        </h2>

                        <p>
                            Latest 20 saved demonstration assessments
                        </p>

                    </div>

                </div>

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvHistory"
                        runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table table-hover ml-history-table"
                        GridLines="None"
                        EmptyDataText="No demonstration assessments available.">

                        <Columns>

                            <asp:BoundField
                                DataField="AssessmentCode"
                                HeaderText="Assessment Code" />

                            <asp:BoundField
                                DataField="Age"
                                HeaderText="Age" />

                            <asp:BoundField
                                DataField="BMI"
                                HeaderText="BMI"
                                DataFormatString="{0:F1}" />

                            <asp:BoundField
                                DataField="PredictedClass"
                                HeaderText="Class" />

                            <asp:BoundField
                                DataField="ModelScore"
                                HeaderText="Score"
                                DataFormatString="{0:F4}" />

                            <asp:BoundField
                                DataField="CreatedAt"
                                HeaderText="Created (UTC)"
                                DataFormatString="{0:yyyy-MM-dd HH:mm}" />

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

            <!-- Back to Administrator Dashboard -->

            <div class="mt-4">

                <a runat="server"
                   href="~/Admin/Dashboard.aspx"
                   class="auth-link">

                    &#8592; Back to Administrator Dashboard

                </a>

            </div>

        </div>

    </section>

</asp:Content>
