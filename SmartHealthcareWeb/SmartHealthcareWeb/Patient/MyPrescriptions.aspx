
<%@ Page Title="My Prescriptions"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="MyPrescriptions.aspx.cs"
    Inherits="SmartHealthcareWeb.Patient.MyPrescriptions" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="healthcare-inner-page">
        <div class="container">

            <!-- Page Header -->

            <div class="healthcare-page-header animate-fade-in">

                <span class="healthcare-page-tag">
                    PATIENT PORTAL | PRESCRIPTIONS
                </span>

                <h1>My Prescriptions</h1>

                <p>
                    View your digital prescriptions,
                    medication details and follow-up advice.
                </p>

            </div>

            <!-- Server Message -->

            <asp:Label
                ID="lblMessage"
                runat="server"
                Visible="false" />

            <!-- Prescriptions Panel -->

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

                            <path d="M4.5 19.5
                                     a5 5 0 0 1 0-7
                                     l8-8a5 5 0 0 1 7 7
                                     l-8 8a5 5 0 0 1-7 0z" />

                            <path d="m8.5 8.5 7 7" />

                        </svg>

                    </div>

                    <div>
                        <h2>Digital Prescriptions</h2>
                        <p>
                            Prescriptions available in your
                            patient account.
                        </p>
                    </div>

                </div>

                <!-- Prescription Table -->

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvPrescriptions"
                        runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-hover healthcare-data-table healthcare-record-table"
                        GridLines="None"
                        EmptyDataText="No prescriptions available.">

                        <Columns>

                            <asp:BoundField
                                DataField="PrescriptionCode"
                                HeaderText="Prescription Code">

                                <ItemStyle
                                    CssClass="healthcare-code-cell" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="PrescriptionDate"
                                HeaderText="Date"
                                DataFormatString="{0:dd MMM yyyy}">

                                <ItemStyle
                                    CssClass="healthcare-nowrap" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="Diagnosis"
                                HeaderText="Diagnosis">

                                <ItemStyle
                                    CssClass="record-text-cell" />

                            </asp:BoundField>

                            <asp:TemplateField HeaderText="Medicines">

                                <ItemTemplate>

                                    <asp:Repeater
                                        ID="rptMedicines"
                                        runat="server"
                                        DataSource='<%# Eval("Medicines") %>'>

                                        <ItemTemplate>

                                            <div class="healthcare-record-detail">

                                                <div class="healthcare-record-detail-title">
                                                    <%#: Eval("MedicineName") %>
                                                </div>

                                                <div class="healthcare-record-detail-row">
                                                    <span class="healthcare-record-detail-label">
                                                        Dosage:
                                                    </span>
                                                    <%#: Eval("Dosage") %>
                                                </div>

                                                <div class="healthcare-record-detail-row">
                                                    <span class="healthcare-record-detail-label">
                                                        Frequency:
                                                    </span>
                                                    <%#: Eval("Frequency") %>
                                                </div>

                                                <div class="healthcare-record-detail-row">
                                                    <span class="healthcare-record-detail-label">
                                                        Duration:
                                                    </span>
                                                    <%#: Eval("Duration") %>
                                                </div>

                                                <div class="healthcare-record-detail-row">
                                                    <span class="healthcare-record-detail-label">
                                                        Quantity:
                                                    </span>
                                                    <%#: Eval("Quantity") %>
                                                </div>

                                                <div class="healthcare-record-detail-row">
                                                    <span class="healthcare-record-detail-label">
                                                        Route:
                                                    </span>
                                                    <%#: Eval("Route") %>
                                                </div>

                                                <div class="healthcare-record-detail-row">
                                                    <span class="healthcare-record-detail-label">
                                                        Food Timing:
                                                    </span>
                                                    <%#: Eval("BeforeAfterFood") %>
                                                </div>

                                                <div class="healthcare-record-detail-row">
                                                    <span class="healthcare-record-detail-label">
                                                        Instructions:
                                                    </span>
                                                    <%#: Eval("Instructions") %>
                                                </div>

                                            </div>

                                        </ItemTemplate>

                                    </asp:Repeater>

                                </ItemTemplate>

                                <ItemStyle
                                    CssClass="record-details-cell" />

                            </asp:TemplateField>

                            <asp:BoundField
                                DataField="DoctorAdvice"
                                HeaderText="Doctor Advice">

                                <ItemStyle
                                    CssClass="record-text-cell" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="NextVisitDate"
                                HeaderText="Next Visit"
                                DataFormatString="{0:dd MMM yyyy}">

                                <ItemStyle
                                    CssClass="healthcare-nowrap" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="Status"
                                HeaderText="Status" />

                        </Columns>

                    </asp:GridView>

                </div>

                <div class="healthcare-record-notice">

                    <strong>Prescription Safety</strong>

                    <div class="mt-1">
                        Some records may contain fictional
                        demonstration information. Use only
                        genuine prescriptions confirmed by
                        your treating healthcare professional.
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
