
<%@ Page Title="My Lab Reports"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="MyLabReports.aspx.cs"
    Inherits="SmartHealthcareWeb.Patient.MyLabReports" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="healthcare-inner-page">
        <div class="container">

            <!-- Page Header -->

            <div class="healthcare-page-header animate-fade-in">

                <span class="healthcare-page-tag">
                    PATIENT PORTAL | LABORATORY
                </span>

                <h1>My Laboratory Reports</h1>

                <p>
                    Access your laboratory test reports,
                    examination results and recorded remarks.
                </p>

            </div>

            <!-- Server Message -->

            <asp:Label
                ID="lblMessage"
                runat="server"
                Visible="false" />

            <!-- Laboratory Reports Panel -->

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

                            <path d="M9 3h6
                                     M10 3v7L4 19
                                     a1.5 1.5 0 0 0 1.3 2h13.4
                                     a1.5 1.5 0 0 0 1.3-2
                                     l-6-9V3" />

                            <path d="M7 15h10" />

                            <circle cx="11" cy="18" r="0.7" />

                        </svg>

                    </div>

                    <div>
                        <h2>Laboratory Test History</h2>
                        <p>
                            Available diagnostic test
                            reports and results.
                        </p>
                    </div>

                </div>

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvLabReports"
                        runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-hover healthcare-data-table healthcare-record-table"
                        GridLines="None"
                        EmptyDataText="No laboratory reports available.">

                        <Columns>

                            <asp:BoundField
                                DataField="ReportCode"
                                HeaderText="Report Code">

                                <ItemStyle
                                    CssClass="healthcare-code-cell" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="TestName"
                                HeaderText="Test Name">

                                <ItemStyle
                                    CssClass="record-text-cell" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="TestCategory"
                                HeaderText="Category" />

                            <asp:BoundField
                                DataField="ResultDate"
                                HeaderText="Result Date"
                                DataFormatString="{0:dd MMM yyyy}"
                                NullDisplayText="Pending">

                                <ItemStyle
                                    CssClass="healthcare-nowrap" />

                            </asp:BoundField>

                            <asp:TemplateField HeaderText="Test Results">

                                <ItemTemplate>

                                    <asp:Repeater
                                        ID="rptResults"
                                        runat="server"
                                        DataSource='<%# Eval("TestResults") %>'>

                                        <ItemTemplate>

                                            <div class="healthcare-record-detail">

                                                <div class="healthcare-record-detail-title">
                                                    <%#: Eval("ParameterName") %>
                                                </div>

                                                <div class="healthcare-record-detail-row">
                                                    <span class="healthcare-record-detail-label">
                                                        Result:
                                                    </span>
                                                    <%#: Eval("ResultValue") %>
                                                </div>

                                                <div class="healthcare-record-detail-row">
                                                    <span class="healthcare-record-detail-label">
                                                        Unit:
                                                    </span>
                                                    <%#: Eval("Unit") %>
                                                </div>

                                                <div class="healthcare-record-detail-row">
                                                    <span class="healthcare-record-detail-label">
                                                        Reference Range:
                                                    </span>
                                                    <%#: Eval("NormalRange") %>
                                                </div>

                                                <div class="healthcare-record-detail-row">
                                                    <span class="healthcare-record-detail-label">
                                                        Status:
                                                    </span>
                                                    <%#: Eval("ResultStatus") %>
                                                </div>

                                            </div>

                                        </ItemTemplate>

                                    </asp:Repeater>

                                </ItemTemplate>

                                <ItemStyle
                                    CssClass="record-details-cell" />

                            </asp:TemplateField>

                            <asp:BoundField
                                DataField="DoctorRemarks"
                                HeaderText="Remarks">

                                <ItemStyle
                                    CssClass="record-text-cell" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="ReportStatus"
                                HeaderText="Report Status" />

                        </Columns>

                    </asp:GridView>

                </div>

                <!-- Laboratory Disclaimer -->

                <div class="healthcare-record-notice">

                    <strong>Laboratory Report Information</strong>

                    <div class="mt-1">

                        Reports shown here may include
                        fictional demonstration data
                        and are not intended for medical
                        decisions. Consult a qualified
                        medical professional to interpret
                        genuine laboratory results.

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
