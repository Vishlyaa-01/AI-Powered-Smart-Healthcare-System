
<%@ Page Title="My Medical History"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="MedicalHistory.aspx.cs"
    Inherits="SmartHealthcareWeb.Patient.MedicalHistory" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="healthcare-inner-page">
        <div class="container">

            <!-- Page Header -->

            <div class="healthcare-page-header animate-fade-in">

                <span class="healthcare-page-tag">
                    PATIENT PORTAL | MEDICAL RECORDS
                </span>

                <h1>My Medical History</h1>

                <p>
                    Access your consultation records,
                    medical observations and treatment history.
                </p>

            </div>

            <!-- Server Message -->

            <asp:Label
                ID="lblMessage"
                runat="server"
                Visible="false" />

            <!-- Medical History Panel -->

            <div class="healthcare-panel healthcare-record-panel
                        animate-slide-up">

                <div class="healthcare-record-intro">

                    <div class="healthcare-panel-icon">

                        <svg viewBox="0 0 24 24"
                             fill="none"
                             stroke="currentColor"
                             stroke-width="1.8"
                             stroke-linecap="round"
                             stroke-linejoin="round"
                             aria-hidden="true">

                            <rect x="5" y="4"
                                  width="14" height="18"
                                  rx="2" />

                            <rect x="9" y="2"
                                  width="6" height="4"
                                  rx="1" />

                            <path d="M8 11h8M8 15h8M8 19h5" />

                        </svg>

                    </div>

                    <div>
                        <h2>Consultation History</h2>
                        <p>
                            Your available healthcare records.
                        </p>
                    </div>

                </div>

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvMedicalRecords"
                        runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-hover healthcare-data-table healthcare-record-table"
                        GridLines="None"
                        EmptyDataText="No medical records found.">

                        <Columns>

                            <asp:BoundField
                                DataField="RecordCode"
                                HeaderText="Record Code">

                                <ItemStyle
                                    CssClass="healthcare-code-cell" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="RecordDate"
                                HeaderText="Date"
                                DataFormatString="{0:dd MMM yyyy}"
                                HtmlEncode="true">

                                <ItemStyle
                                    CssClass="healthcare-nowrap" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="RecordType"
                                HeaderText="Type" />

                            <asp:BoundField
                                DataField="Symptoms"
                                HeaderText="Symptoms">

                                <ItemStyle
                                    CssClass="record-text-cell" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="Diagnosis"
                                HeaderText="Diagnosis">

                                <ItemStyle
                                    CssClass="record-text-cell" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="TreatmentNotes"
                                HeaderText="Treatment Notes">

                                <ItemStyle
                                    CssClass="record-text-cell" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="FollowUpDate"
                                HeaderText="Follow-up Date"
                                DataFormatString="{0:dd MMM yyyy}"
                                HtmlEncode="true">

                                <ItemStyle
                                    CssClass="healthcare-nowrap" />

                            </asp:BoundField>

                        </Columns>

                    </asp:GridView>

                </div>

                <div class="healthcare-record-notice">

                    <strong>Medical Record Information</strong>

                    <div class="mt-1">
                        These records are provided for reviewing
                        your healthcare history. Consult a
                        qualified medical professional for
                        interpretation and treatment decisions.
                    </div>

                </div>

            </div>

            <!-- Back Navigation -->

            <a runat="server"
               href="~/Patient/Dashboard.aspx"
               class="healthcare-back-link">

                &larr; Back to Patient Dashboard

            </a>

        </div>
    </section>

</asp:Content>
