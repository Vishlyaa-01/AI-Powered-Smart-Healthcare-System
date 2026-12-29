
<%@ Page Title="Create Lab Report"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="CreateLabReport.aspx.cs"
    Inherits="SmartHealthcareWeb.HospitalManager.CreateLabReport" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <style>

        /* Page Header */

        .lab-page-header {
            background: linear-gradient(110deg, #102f45, #087e89);
            color: #ffffff;
            padding: 38px;
            border-radius: 24px;
            margin-bottom: 32px;
        }

        .lab-portal-badge {
            display: inline-block;
            background: rgba(255, 255, 255, 0.14);
            padding: 8px 16px;
            border-radius: 30px;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 16px;
        }

        .lab-page-header h1 {
            font-size: 40px;
            font-weight: 700;
            margin-bottom: 14px;
        }

        .lab-page-header p {
            color: #e0f2f4;
            font-size: 16px;
            margin-bottom: 0;
        }

        /* Main Form Card */

        .lab-form-card {
            max-width: 1020px;
            margin: 0 auto;
            background: #ffffff;
            border: 1px solid #e5eaed;
            border-radius: 24px;
            padding: 34px;
            box-shadow: 0 8px 28px rgba(16, 47, 69, 0.05);
        }

        .lab-card-heading {
            display: flex;
            align-items: center;
            gap: 16px;
            margin-bottom: 28px;
        }

        .lab-heading-icon {
            width: 58px;
            height: 58px;
            flex-shrink: 0;
            border-radius: 16px;
            background: #e5f3f3;
            color: #087e89;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 26px;
        }

        .lab-card-heading h4 {
            color: #102f45;
            font-weight: 700;
            margin-bottom: 5px;
        }

        .lab-card-heading p {
            color: #6b7280;
            font-size: 14px;
            margin-bottom: 0;
        }

        /* Form Sections */

        .lab-form-section {
            padding-bottom: 26px;
            margin-bottom: 26px;
            border-bottom: 1px solid #e8edef;
        }

        .lab-section-heading {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 24px;
        }

        .lab-section-number {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            width: 36px;
            height: 36px;
            background: #e5f3f3;
            color: #087e89;
            border-radius: 10px;
            font-size: 14px;
            font-weight: 700;
            flex-shrink: 0;
        }

        .lab-section-heading h5 {
            color: #102f45;
            font-size: 17px;
            font-weight: 700;
            margin-bottom: 0;
        }

        /* Form Controls */

        .lab-form-card .form-label {
            color: #243746;
            font-weight: 500;
            font-size: 15px;
            margin-bottom: 8px;
        }

        .lab-form-card .form-control,
        .lab-form-card .form-select {
            min-height: 48px;
            border: 1px solid #dce3e7;
            border-radius: 10px;
            padding: 11px 14px;
            font-size: 15px;
        }

        .lab-form-card .form-select {
            padding-right: 36px;
        }

        .lab-form-card .form-control:focus,
        .lab-form-card .form-select:focus {
            border-color: #087e89;
            box-shadow: 0 0 0 3px rgba(8, 126, 137, 0.10);
        }

        .lab-form-card textarea.form-control {
            min-height: 110px;
            resize: vertical;
        }

        .lab-form-card .form-text {
            color: #6b7280;
            font-size: 13px;
            margin-top: 8px;
        }

        /* Demonstration Notice */

        .lab-demo-notice {
            background: #e5f3f3;
            border-left: 4px solid #087e89;
            border-radius: 10px;
            padding: 16px 18px;
            color: #176b75;
            font-size: 14px;
            margin-bottom: 26px;
        }

        .lab-demo-notice strong {
            display: block;
            margin-bottom: 5px;
        }

        /* Action Buttons */

        .lab-form-actions {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
        }

        .lab-save-btn {
            background: #087e89;
            color: #ffffff;
            border: 1px solid #087e89;
            border-radius: 10px;
            padding: 13px 24px;
            font-weight: 600;
            transition: 0.2s ease;
        }

        .lab-save-btn:hover,
        .lab-save-btn:focus {
            background: #066671;
            border-color: #066671;
            color: #ffffff;
        }

        .lab-back-btn {
            color: #52616e;
            border: 1px solid #dce3e7;
            border-radius: 10px;
            padding: 13px 20px;
            font-weight: 500;
            text-decoration: none;
        }

        .lab-back-btn:hover {
            background: #f2f7f9;
            color: #102f45;
        }

        /* Responsive Design */

        @media (max-width: 767px) {

            .lab-page-header {
                padding: 26px;
                border-radius: 18px;
            }

            .lab-page-header h1 {
                font-size: 30px;
            }

            .lab-form-card {
                padding: 22px;
                border-radius: 18px;
            }

            .lab-form-actions {
                flex-direction: column-reverse;
                align-items: stretch;
            }

            .lab-back-btn,
            .lab-save-btn {
                width: 100%;
                text-align: center;
            }
        }

    </style>


    <div class="container py-4">

        <!-- Page Header -->

        <div class="lab-page-header">

            <span class="lab-portal-badge">
                HOSPITAL MANAGER PORTAL | DIAGNOSTICS
            </span>

            <h1>Create Laboratory Report</h1>

            <p>
                Document laboratory investigations, test results,
                reference ranges and diagnostic remarks for patients.
            </p>

        </div>


        <!-- Main Form Card -->

        <div class="lab-form-card">

            <div class="lab-card-heading">

                <div class="lab-heading-icon">

                    <svg xmlns="http://www.w3.org/2000/svg"
                        width="28"
                        height="28"
                        viewBox="0 0 24 24"
                        fill="none"
                        stroke="currentColor"
                        stroke-width="1.8"
                        stroke-linecap="round"
                        stroke-linejoin="round"
                        aria-hidden="true">

                        <path d="M9 3h6" />
                        <path d="M10 3v7l-6 9a1.5 1.5 0 0 0 1.3 2h13.4a1.5 1.5 0 0 0 1.3-2l-6-9V3" />
                        <path d="M7 16h10" />

                    </svg>

                </div>

                <div>

                    <h4>Digital Laboratory Report</h4>

                    <p>
                        Enter laboratory investigation details
                        for the selected patient appointment.
                    </p>

                </div>

            </div>


            <!-- Backend Message -->

            <asp:Label
                ID="lblMessage"
                runat="server"
                Visible="false" />


            <!-- Section 01: Appointment Information -->

            <div class="lab-form-section">

                <div class="lab-section-heading">

                    <span class="lab-section-number">01</span>

                    <h5>Appointment &amp; Laboratory Information</h5>

                </div>

                <div class="row">

                    <div class="col-md-7 mb-3">

                        <asp:Label
                            runat="server"
                            AssociatedControlID="ddlAppointment"
                            CssClass="form-label"
                            Text="Approved Hospital Appointment" />

                        <asp:DropDownList
                            ID="ddlAppointment"
                            runat="server"
                            CssClass="form-select">

                            <asp:ListItem
                                Text="-- Select Approved Appointment --"
                                Value="" />

                        </asp:DropDownList>

                        <div class="form-text">
                            Only approved appointments belonging to
                            your verified hospital will be available.
                        </div>

                    </div>


                    <div class="col-md-5 mb-3">

                        <asp:Label
                            runat="server"
                            AssociatedControlID="ddlLaboratory"
                            CssClass="form-label"
                            Text="Laboratory" />

                        <asp:DropDownList
                            ID="ddlLaboratory"
                            runat="server"
                            CssClass="form-select" />

                        <div class="form-text">
                            Select the laboratory associated
                            with this investigation.
                        </div>

                    </div>

                </div>

            </div>


            <!-- Section 02: Test Information -->

            <div class="lab-form-section">

                <div class="lab-section-heading">

                    <span class="lab-section-number">02</span>

                    <h5>Laboratory Test Information</h5>

                </div>

                <div class="row">

                    <div class="col-md-7 mb-3">

                        <asp:Label
                            runat="server"
                            AssociatedControlID="txtTestName"
                            CssClass="form-label"
                            Text="Test Name" />

                        <asp:TextBox
                            ID="txtTestName"
                            runat="server"
                            CssClass="form-control"
                            placeholder="e.g. Complete Blood Count" />

                    </div>


                    <div class="col-md-5 mb-3">

                        <asp:Label
                            runat="server"
                            AssociatedControlID="ddlCategory"
                            CssClass="form-label"
                            Text="Test Category" />

                        <asp:DropDownList
                            ID="ddlCategory"
                            runat="server"
                            CssClass="form-select">

                            <asp:ListItem
                                Text="Blood"
                                Value="Blood" />

                            <asp:ListItem
                                Text="Urine"
                                Value="Urine" />

                            <asp:ListItem
                                Text="Other"
                                Value="Other" />

                        </asp:DropDownList>

                    </div>

                </div>

            </div>


            <!-- Section 03: Test Result Details -->

            <div class="lab-form-section">

                <div class="lab-section-heading">

                    <span class="lab-section-number">03</span>

                    <h5>Test Result Details</h5>

                </div>


                <div class="mb-3">

                    <asp:Label
                        runat="server"
                        AssociatedControlID="txtParameter"
                        CssClass="form-label"
                        Text="Parameter Name" />

                    <asp:TextBox
                        ID="txtParameter"
                        runat="server"
                        CssClass="form-control"
                        placeholder="e.g. Hemoglobin" />

                </div>


                <div class="row">

                    <div class="col-md-6 mb-3">

                        <asp:Label
                            runat="server"
                            AssociatedControlID="txtResult"
                            CssClass="form-label"
                            Text="Result Value" />

                        <asp:TextBox
                            ID="txtResult"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Enter measured result" />

                    </div>


                    <div class="col-md-6 mb-3">

                        <asp:Label
                            runat="server"
                            AssociatedControlID="txtUnit"
                            CssClass="form-label"
                            Text="Unit" />

                        <asp:TextBox
                            ID="txtUnit"
                            runat="server"
                            CssClass="form-control"
                            placeholder="e.g. g/dL, mg/dL" />

                    </div>

                </div>


                <div class="row">

                    <div class="col-md-6 mb-3">

                        <asp:Label
                            runat="server"
                            AssociatedControlID="txtNormalRange"
                            CssClass="form-label"
                            Text="Reference Range" />

                        <asp:TextBox
                            ID="txtNormalRange"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Enter reference range" />

                        <div class="form-text">
                            Specify the applicable reference range
                            for the selected parameter.
                        </div>

                    </div>


                    <div class="col-md-6 mb-3">

                        <asp:Label
                            runat="server"
                            AssociatedControlID="ddlResultStatus"
                            CssClass="form-label"
                            Text="Result Status" />

                        <asp:DropDownList
                            ID="ddlResultStatus"
                            runat="server"
                            CssClass="form-select">

                            <asp:ListItem
                                Text="Normal"
                                Value="Normal" />

                            <asp:ListItem
                                Text="High"
                                Value="High" />

                            <asp:ListItem
                                Text="Low"
                                Value="Low" />

                            <asp:ListItem
                                Text="Critical"
                                Value="Critical" />

                        </asp:DropDownList>

                    </div>

                </div>

            </div>


            <!-- Section 04: Report Remarks -->

            <div class="lab-form-section">

                <div class="lab-section-heading">

                    <span class="lab-section-number">04</span>

                    <h5>Report Remarks</h5>

                </div>


                <div class="mb-3">

                    <asp:Label
                        runat="server"
                        AssociatedControlID="txtRemarks"
                        CssClass="form-label"
                        Text="Additional Remarks" />

                    <asp:TextBox
                        ID="txtRemarks"
                        runat="server"
                        TextMode="MultiLine"
                        Rows="4"
                        CssClass="form-control"
                        placeholder="Enter additional observations, remarks or recommendations..." />

                </div>

            </div>


            <!-- Demonstration Notice -->

            <div class="lab-demo-notice">

                <strong>Laboratory Report Guidelines</strong>

                This module is intended for academic demonstration.
                Enter fictional laboratory results only and verify
                all entered information before saving the report.

            </div>


            <!-- Form Actions -->

            <div class="lab-form-actions">

                <a href="<%= ResolveUrl("~/HospitalManager/Dashboard.aspx") %>"
                    class="lab-back-btn">

                    &larr; Back to Dashboard

                </a>


                <asp:Button
                    ID="btnSaveReport"
                    runat="server"
                    Text="Save Laboratory Report"
                    CssClass="btn lab-save-btn"
                    CausesValidation="true"
                    OnClick="btnSaveReport_Click" />

            </div>

        </div>

    </div>

</asp:Content>
