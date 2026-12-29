
<%@ Page Title="Hospital Profile"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ViewHospital.aspx.cs"
    Inherits="SmartHealthcareWeb.HospitalManager.ViewHospital" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <style>

        /* Page Header */

        .hospital-page-header {
            background: linear-gradient(110deg, #102f45, #087e89);
            color: #ffffff;
            padding: 38px;
            border-radius: 24px;
            margin-bottom: 32px;
        }

        .hospital-portal-badge {
            display: inline-block;
            background: rgba(255, 255, 255, 0.14);
            padding: 8px 16px;
            border-radius: 30px;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 16px;
        }

        .hospital-page-header h1 {
            font-size: 40px;
            font-weight: 700;
            margin-bottom: 14px;
        }

        .hospital-page-header p {
            color: #e0f2f4;
            font-size: 16px;
            margin-bottom: 0;
        }

        /* Main Profile Card */

        .hospital-profile-card {
            max-width: 1100px;
            margin: 0 auto;
            background: #ffffff;
            border: 1px solid #e5eaed;
            border-radius: 24px;
            padding: 34px;
            box-shadow: 0 8px 28px rgba(16, 47, 69, 0.05);
        }

        /* Hospital Identity */

        .hospital-identity {
            display: flex;
            align-items: center;
            gap: 20px;
            background: #f2f7f9;
            border: 1px solid #e3ecef;
            border-radius: 16px;
            padding: 24px;
            margin-bottom: 32px;
        }

        .hospital-identity-icon {
            width: 76px;
            height: 76px;
            flex-shrink: 0;
            border-radius: 20px;
            background: #e5f3f3;
            color: #087e89;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .hospital-identity-label {
            display: block;
            color: #6b7280;
            font-size: 13px;
            margin-bottom: 6px;
        }

        .hospital-identity h3 {
            color: #102f45;
            font-weight: 700;
            margin-bottom: 6px;
            overflow-wrap: anywhere;
        }

        .hospital-identity p {
            color: #6b7280;
            font-size: 14px;
            margin-bottom: 0;
        }

        /* Profile Sections */

        .hospital-profile-section {
            padding-bottom: 28px;
            margin-bottom: 28px;
            border-bottom: 1px solid #e8edef;
        }

        .hospital-section-heading {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 24px;
        }

        .hospital-section-number {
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

        .hospital-section-heading h5 {
            color: #102f45;
            font-size: 18px;
            font-weight: 700;
            margin-bottom: 0;
        }

        /* Information Fields */

        .hospital-detail-box {
            background: #f8fafb;
            border: 1px solid #e8edef;
            border-radius: 12px;
            padding: 18px;
            height: 100%;
        }

        .hospital-detail-label {
            display: block;
            color: #6b7280;
            font-size: 13px;
            font-weight: 500;
            margin-bottom: 8px;
        }

        .hospital-detail-value {
            display: block;
            color: #102f45;
            font-size: 15px;
            font-weight: 600;
            overflow-wrap: anywhere;
        }

        .hospital-description-value {
            display: block;
            color: #374151;
            font-size: 15px;
            line-height: 1.7;
            overflow-wrap: anywhere;
        }

        /* Payment Configuration */

        .hospital-payment-form {
            background: #f8fafb;
            border: 1px solid #e3ecef;
            border-radius: 16px;
            padding: 26px;
        }

        .hospital-payment-form .form-label {
            color: #243746;
            font-size: 15px;
            font-weight: 500;
            margin-bottom: 10px;
        }

        .hospital-payment-form .form-control {
            min-height: 48px;
            border: 1px solid #dce3e7;
            border-radius: 10px;
            padding: 11px 14px;
            font-size: 15px;
            background: #ffffff;
        }

        .hospital-payment-form .form-control:focus {
            border-color: #087e89;
            box-shadow: 0 0 0 3px rgba(8, 126, 137, 0.10);
        }

        .hospital-payment-form textarea.form-control {
            min-height: 110px;
            resize: vertical;
        }

        .hospital-payment-form .form-text {
            color: #6b7280;
            font-size: 13px;
            margin-top: 8px;
        }

        /* Payment Method Checkboxes */

        .hospital-payment-methods {
            display: flex;
            flex-wrap: wrap;
            gap: 12px;
        }

        .hospital-payment-methods > span {
            display: inline-flex;
            align-items: center;
            gap: 9px;
            background: #ffffff;
            border: 1px solid #dce3e7;
            border-radius: 10px;
            padding: 13px 18px;
            min-width: 110px;
        }

        .hospital-payment-methods input[type="checkbox"] {
            width: 18px;
            height: 18px;
            accent-color: #087e89;
            cursor: pointer;
            flex-shrink: 0;
            margin: 0;
        }

        .hospital-payment-methods label {
            color: #243746;
            font-size: 14px;
            font-weight: 500;
            cursor: pointer;
            margin-bottom: 0;
        }

        /* Security Notice */

        .hospital-security-notice {
            display: flex;
            align-items: flex-start;
            gap: 12px;
            background: #e5f3f3;
            border-left: 4px solid #087e89;
            border-radius: 10px;
            padding: 16px 18px;
            color: #176b75;
            font-size: 14px;
            margin-bottom: 26px;
        }

        .hospital-security-notice svg {
            flex-shrink: 0;
            margin-top: 2px;
        }

        .hospital-security-notice strong {
            display: block;
            margin-bottom: 5px;
        }

        /* Action Buttons */

        .hospital-save-btn {
            background: #087e89;
            color: #ffffff;
            border: 1px solid #087e89;
            border-radius: 10px;
            padding: 13px 24px;
            font-weight: 600;
            transition: 0.2s ease;
        }

        .hospital-save-btn:hover,
        .hospital-save-btn:focus {
            background: #066671;
            border-color: #066671;
            color: #ffffff;
        }

        .hospital-save-btn:disabled {
            opacity: 0.65;
            cursor: not-allowed;
        }

        .hospital-back-btn {
            display: inline-block;
            color: #52616e;
            border: 1px solid #dce3e7;
            border-radius: 10px;
            padding: 12px 20px;
            font-weight: 500;
            text-decoration: none;
            transition: 0.2s ease;
        }

        .hospital-back-btn:hover {
            background: #f2f7f9;
            color: #102f45;
            border-color: #087e89;
        }

        /* Responsive Design */

        @media (max-width: 767px) {

            .hospital-page-header {
                padding: 26px;
                border-radius: 18px;
            }

            .hospital-page-header h1 {
                font-size: 30px;
            }

            .hospital-profile-card {
                padding: 22px;
                border-radius: 18px;
            }

            .hospital-identity {
                padding: 18px;
                gap: 14px;
                align-items: flex-start;
            }

            .hospital-identity-icon {
                width: 52px;
                height: 52px;
                border-radius: 12px;
            }

            .hospital-identity-icon svg {
                width: 28px;
                height: 28px;
            }

            .hospital-identity h3 {
                font-size: 20px;
            }

            .hospital-payment-form {
                padding: 18px;
            }

            .hospital-payment-methods > span {
                flex: 1 1 120px;
            }

            .hospital-save-btn,
            .hospital-back-btn {
                width: 100%;
                text-align: center;
            }

        }

    </style>


    <div class="container py-4">

        <!-- Page Header -->

        <div class="hospital-page-header">

            <span class="hospital-portal-badge">
                HOSPITAL MANAGER PORTAL | HOSPITAL PROFILE
            </span>

            <h1>Hospital Profile</h1>

            <p>
                View your registered hospital information,
                healthcare facilities and manage accepted
                payment methods.
            </p>

        </div>


        <!-- Backend Message -->

        <asp:Label
            ID="lblMessage"
            runat="server"
            Visible="false" />


        <!-- Main Hospital Profile Panel -->

        <asp:Panel
            ID="pnlHospital"
            runat="server"
            CssClass="hospital-profile-card">


            <!-- Hospital Identity -->

            <div class="hospital-identity">

                <div class="hospital-identity-icon">

                    <svg xmlns="http://www.w3.org/2000/svg"
                        width="40"
                        height="40"
                        viewBox="0 0 24 24"
                        fill="none"
                        stroke="currentColor"
                        stroke-width="1.7"
                        stroke-linecap="round"
                        stroke-linejoin="round"
                        aria-hidden="true">

                        <rect x="5" y="3"
                            width="14" height="18" rx="2" />

                        <path d="M12 7v6" />

                        <path d="M9 10h6" />

                        <path d="M9 21v-4h6v4" />

                        <path d="M2 21h20" />

                    </svg>

                </div>

                <div>

                    <span class="hospital-identity-label">
                        Registered Hospital
                    </span>

                    <h3>

                        <asp:Label
                            ID="lblHospitalName"
                            runat="server" />

                    </h3>

                    <p>
                        Hospital registration and management profile
                    </p>

                </div>

            </div>


            <!-- Section 01: Hospital Information -->

            <div class="hospital-profile-section">

                <div class="hospital-section-heading">

                    <span class="hospital-section-number">01</span>

                    <h5>Hospital Registration &amp; Contact Information</h5>

                </div>


                <div class="row g-3">

                    <div class="col-md-6">

                        <div class="hospital-detail-box">

                            <span class="hospital-detail-label">
                                Hospital Code
                            </span>

                            <asp:Label
                                ID="lblCode"
                                runat="server"
                                CssClass="hospital-detail-value" />

                        </div>

                    </div>


                    <div class="col-md-6">

                        <div class="hospital-detail-box">

                            <span class="hospital-detail-label">
                                Hospital Type
                            </span>

                            <asp:Label
                                ID="lblType"
                                runat="server"
                                CssClass="hospital-detail-value" />

                        </div>

                    </div>


                    <div class="col-md-12">

                        <div class="hospital-detail-box">

                            <span class="hospital-detail-label">
                                Registration Number
                            </span>

                            <asp:Label
                                ID="lblRegistration"
                                runat="server"
                                CssClass="hospital-detail-value" />

                        </div>

                    </div>


                    <div class="col-md-6">

                        <div class="hospital-detail-box">

                            <span class="hospital-detail-label">
                                Email Address
                            </span>

                            <asp:Label
                                ID="lblEmail"
                                runat="server"
                                CssClass="hospital-detail-value" />

                        </div>

                    </div>


                    <div class="col-md-6">

                        <div class="hospital-detail-box">

                            <span class="hospital-detail-label">
                                Phone Number
                            </span>

                            <asp:Label
                                ID="lblPhone"
                                runat="server"
                                CssClass="hospital-detail-value" />

                        </div>

                    </div>


                    <div class="col-md-12">

                        <div class="hospital-detail-box">

                            <span class="hospital-detail-label">
                                Hospital Description
                            </span>

                            <asp:Label
                                ID="lblDescription"
                                runat="server"
                                CssClass="hospital-description-value" />

                        </div>

                    </div>

                </div>

            </div>


            <!-- Section 02: Services and Verification -->

            <div class="hospital-profile-section">

                <div class="hospital-section-heading">

                    <span class="hospital-section-number">02</span>

                    <h5>Healthcare Services &amp; Verification</h5>

                </div>


                <div class="row g-3">

                    <div class="col-md-4">

                        <div class="hospital-detail-box">

                            <span class="hospital-detail-label">
                                Emergency Services
                            </span>

                            <asp:Label
                                ID="lblEmergency"
                                runat="server"
                                CssClass="hospital-detail-value" />

                        </div>

                    </div>


                    <div class="col-md-4">

                        <div class="hospital-detail-box">

                            <span class="hospital-detail-label">
                                Ambulance Availability
                            </span>

                            <asp:Label
                                ID="lblAmbulance"
                                runat="server"
                                CssClass="hospital-detail-value" />

                        </div>

                    </div>


                    <div class="col-md-4">

                        <div class="hospital-detail-box">

                            <span class="hospital-detail-label">
                                Verification Status
                            </span>

                            <asp:Label
                                ID="lblVerified"
                                runat="server"
                                CssClass="hospital-detail-value" />

                        </div>

                    </div>

                </div>

            </div>


            <!-- Section 03: Current Payment Information -->

            <div class="hospital-profile-section">

                <div class="hospital-section-heading">

                    <span class="hospital-section-number">03</span>

                    <h5>Current Payment Information</h5>

                </div>


                <div class="row g-3">

                    <div class="col-md-6">

                        <div class="hospital-detail-box">

                            <span class="hospital-detail-label">
                                Accepted Payment Methods
                            </span>

                            <asp:Label
                                ID="lblPaymentMethods"
                                runat="server"
                                CssClass="hospital-detail-value" />

                        </div>

                    </div>


                    <div class="col-md-6">

                        <div class="hospital-detail-box">

                            <span class="hospital-detail-label">
                                Hospital UPI ID
                            </span>

                            <asp:Label
                                ID="lblUpiId"
                                runat="server"
                                CssClass="hospital-detail-value" />

                        </div>

                    </div>


                    <div class="col-md-12">

                        <div class="hospital-detail-box">

                            <span class="hospital-detail-label">
                                Payment Instructions
                            </span>

                            <asp:Label
                                ID="lblPaymentInstructions"
                                runat="server"
                                CssClass="hospital-description-value" />

                        </div>

                    </div>

                </div>

            </div>


            <!-- Section 04: Update Payment Information -->

            <div class="hospital-profile-section">

                <div class="hospital-section-heading">

                    <span class="hospital-section-number">04</span>

                    <h5>Update Payment Information</h5>

                </div>


                <p class="text-muted mb-4">

                    Configure the payment methods accepted by your
                    hospital and provide payment instructions
                    for patients.

                </p>


                <div class="hospital-payment-form">


                    <!-- Security Notice -->

                    <div class="hospital-security-notice">

                        <svg xmlns="http://www.w3.org/2000/svg"
                            width="23"
                            height="23"
                            viewBox="0 0 24 24"
                            fill="none"
                            stroke="currentColor"
                            stroke-width="1.8"
                            stroke-linecap="round"
                            stroke-linejoin="round"
                            aria-hidden="true">

                            <path d="M12 22s8-4 8-11V5l-8-3-8 3v6c0 7 8 11 8 11z" />

                            <path d="m9 12 2 2 4-4" />

                        </svg>

                        <div>

                            <strong>Payment Security Guidelines</strong>

                            Enter only hospital-authorized payment
                            information. Do not enter bank passwords,
                            card details, UPI PINs, OTPs or other
                            sensitive credentials.

                        </div>

                    </div>


                    <!-- Accepted Payment Methods -->

                    <div class="mb-4">

                        <div role="group"
                            aria-labelledby="paymentMethodsHeading">

                            <div id="paymentMethodsHeading"
                                class="form-label">

                                Accepted Payment Methods

                            </div>

                            <asp:CheckBoxList
                                ID="cblPaymentMethods"
                                runat="server"
                                CssClass="hospital-payment-methods"
                                RepeatDirection="Horizontal"
                                RepeatLayout="Flow"
                                CellPadding="8">

                                <asp:ListItem Value="Cash">
                                    Cash
                                </asp:ListItem>

                                <asp:ListItem Value="UPI">
                                    UPI
                                </asp:ListItem>

                                <asp:ListItem Value="Card">
                                    Card
                                </asp:ListItem>

                                <asp:ListItem Value="Net Banking">
                                    Net Banking
                                </asp:ListItem>

                            </asp:CheckBoxList>

                        </div>

                        <div class="form-text">

                            Select all payment methods accepted
                            by your hospital.

                        </div>

                    </div>


                    <!-- UPI ID -->

                    <div class="mb-4">

                        <asp:Label
                            runat="server"
                            AssociatedControlID="txtUpiId"
                            CssClass="form-label"
                            Text="Hospital UPI ID" />

                        <asp:TextBox
                            ID="txtUpiId"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="100"
                            placeholder="example@upi" />

                        <div class="form-text">

                            Optional. Enter the hospital's payment
                            UPI ID only if UPI is accepted.

                        </div>

                    </div>


                    <!-- Payment Instructions -->

                    <div class="mb-4">

                        <asp:Label
                            runat="server"
                            AssociatedControlID="txtPaymentInstructions"
                            CssClass="form-label"
                            Text="Payment Instructions" />

                        <asp:TextBox
                            ID="txtPaymentInstructions"
                            runat="server"
                            TextMode="MultiLine"
                            Rows="4"
                            MaxLength="500"
                            CssClass="form-control"
                            placeholder="Enter payment instructions for patients..." />

                        <div class="form-text">

                            Provide clear instructions regarding
                            accepted payment procedures.

                        </div>

                    </div>


                    <!-- Payment Update Message -->

                    <asp:Label
                        ID="lblPaymentUpdateMessage"
                        runat="server"
                        Visible="false"
                        CssClass="d-block mb-3" />


                    <!-- Save Payment Information -->

                    <asp:Button
                        ID="btnSavePaymentInfo"
                        runat="server"
                        Text="Save Payment Information"
                        CssClass="btn hospital-save-btn"
                        Enabled="true"
                        CausesValidation="false"
                        OnClick="btnSavePaymentInfo_Click" />

                </div>

            </div>


            <!-- Back to Dashboard -->

            <a runat="server"
                href="~/HospitalManager/Dashboard.aspx"
                class="hospital-back-btn">

                &larr; Back to Dashboard

            </a>

        </asp:Panel>

    </div>

</asp:Content>
