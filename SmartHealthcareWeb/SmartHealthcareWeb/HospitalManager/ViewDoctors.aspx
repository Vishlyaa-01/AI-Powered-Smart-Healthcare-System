
<%@ Page Title="Hospital Doctors"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ViewDoctors.aspx.cs"
    Inherits="SmartHealthcareWeb.HospitalManager.ViewDoctors" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <style>

        /* Page Header */

        .doctors-page-header {
            background: linear-gradient(110deg, #102f45, #087e89);
            color: #ffffff;
            padding: 38px;
            border-radius: 24px;
            margin-bottom: 32px;
        }

        .doctors-portal-badge {
            display: inline-block;
            background: rgba(255, 255, 255, 0.14);
            padding: 8px 16px;
            border-radius: 30px;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 16px;
        }

        .doctors-page-header h1 {
            font-size: 40px;
            font-weight: 700;
            margin-bottom: 14px;
        }

        .doctors-page-header p {
            color: #e0f2f4;
            font-size: 16px;
            margin-bottom: 0;
        }

        /* Main Card */

        .doctors-main-card {
            background: #ffffff;
            border: 1px solid #e5eaed;
            border-radius: 24px;
            padding: 34px;
            box-shadow: 0 8px 28px rgba(16, 47, 69, 0.05);
        }

        .doctors-card-heading {
            display: flex;
            align-items: center;
            gap: 16px;
            margin-bottom: 28px;
        }

        .doctors-heading-icon {
            width: 58px;
            height: 58px;
            flex-shrink: 0;
            border-radius: 16px;
            background: #e5f3f3;
            color: #087e89;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .doctors-card-heading h4 {
            color: #102f45;
            font-weight: 700;
            margin-bottom: 5px;
        }

        .doctors-card-heading p {
            color: #6b7280;
            font-size: 14px;
            margin-bottom: 0;
        }

        /* Hospital Information */

        .doctors-hospital-info {
            display: flex;
            align-items: center;
            gap: 14px;
            background: #f2f7f9;
            border: 1px solid #e3ecef;
            border-radius: 12px;
            padding: 18px 20px;
            margin-bottom: 28px;
        }

        .doctors-hospital-icon {
            color: #087e89;
            flex-shrink: 0;
        }

        .doctors-hospital-label {
            display: block;
            color: #6b7280;
            font-size: 13px;
            margin-bottom: 4px;
        }

        .doctors-hospital-name {
            color: #102f45;
            font-size: 17px;
            font-weight: 700;
            overflow-wrap: anywhere;
        }

        /* Doctors Table */

        .doctors-table-wrapper {
            margin-bottom: 26px;
        }

        .doctors-table {
            width: 100%;
            margin-bottom: 0;
            vertical-align: middle;
            border-collapse: collapse;
        }

        .doctors-table th {
            background: #e5f3f3 !important;
            color: #102f45 !important;
            font-size: 14px;
            font-weight: 600;
            padding: 18px 16px !important;
            border: none !important;
            white-space: nowrap;
        }

        .doctors-table td {
            color: #374151;
            font-size: 14px;
            padding: 20px 16px !important;
            border-bottom: 1px solid #e8edef !important;
            vertical-align: middle;
        }

        .doctors-table tr:hover td {
            background: #f7fbfc;
        }

        .doctors-code {
            font-size: 12px !important;
            min-width: 150px;
            max-width: 230px;
            overflow-wrap: anywhere;
        }

        .doctors-name {
            color: #102f45 !important;
            font-weight: 600;
            min-width: 160px;
        }

        .doctors-specialization {
            min-width: 140px;
        }

        .doctors-license {
            min-width: 140px;
            overflow-wrap: anywhere;
        }

        /* Status Badges */

        .doctor-status-badge {
            display: inline-block;
            padding: 7px 13px;
            border-radius: 30px;
            font-size: 12px;
            font-weight: 600;
            white-space: nowrap;
        }

        .doctor-status-verified {
            background: #dcf3e7;
            color: #18734d;
        }

        .doctor-status-pending {
            background: #fff3d6;
            color: #946200;
        }

        .doctor-status-available {
            background: #dcf3e7;
            color: #18734d;
        }

        .doctor-status-unavailable {
            background: #fce4e4;
            color: #b33b3b;
        }

        /* Empty Data */

        .doctors-empty-state {
            text-align: center;
            padding: 36px 20px;
            color: #6b7280;
        }

        .doctors-empty-icon {
            display: flex;
            justify-content: center;
            align-items: center;
            width: 58px;
            height: 58px;
            border-radius: 16px;
            background: #e5f3f3;
            color: #087e89;
            margin: 0 auto 16px;
        }

        .doctors-empty-state h5 {
            color: #102f45;
            font-weight: 600;
            margin-bottom: 8px;
        }

        .doctors-empty-state p {
            font-size: 14px;
            margin-bottom: 0;
        }

        /* Information Notice */

        .doctors-info-notice {
            background: #e5f3f3;
            border-left: 4px solid #087e89;
            border-radius: 10px;
            padding: 16px 18px;
            color: #176b75;
            font-size: 14px;
            margin-bottom: 26px;
        }

        .doctors-info-notice strong {
            display: block;
            margin-bottom: 5px;
        }

        /* Back Button */

        .doctors-back-btn {
            display: inline-block;
            color: #52616e;
            border: 1px solid #dce3e7;
            border-radius: 10px;
            padding: 12px 20px;
            font-weight: 500;
            text-decoration: none;
            transition: 0.2s ease;
        }

        .doctors-back-btn:hover {
            background: #f2f7f9;
            color: #102f45;
            border-color: #087e89;
        }

        /* Responsive Design */

        @media (max-width: 767px) {

            .doctors-page-header {
                padding: 26px;
                border-radius: 18px;
            }

            .doctors-page-header h1 {
                font-size: 30px;
            }

            .doctors-main-card {
                padding: 22px;
                border-radius: 18px;
            }

            .doctors-hospital-info {
                padding: 14px;
            }

            .doctors-table th,
            .doctors-table td {
                padding: 14px 12px !important;
            }

            .doctors-back-btn {
                width: 100%;
                text-align: center;
            }
        }

    </style>


    <div class="container py-4">

        <!-- Page Header -->

        <div class="doctors-page-header">

            <span class="doctors-portal-badge">
                HOSPITAL MANAGER PORTAL | AFFILIATED DOCTORS
            </span>

            <h1>Hospital Doctors</h1>

            <p>
                View affiliated healthcare professionals,
                their specializations, verification status
                and consultation availability.
            </p>

        </div>


        <!-- Main Card -->

        <div class="doctors-main-card">

            <div class="doctors-card-heading">

                <div class="doctors-heading-icon">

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

                        <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2" />

                        <circle cx="9" cy="7" r="4" />

                        <path d="M22 21v-2a4 4 0 0 0-3-3.87" />

                        <path d="M16 3.13a4 4 0 0 1 0 7.75" />

                    </svg>

                </div>

                <div>

                    <h4>Affiliated Doctors</h4>

                    <p>
                        Access professional information about doctors
                        associated with your registered hospital.
                    </p>

                </div>

            </div>


            <!-- Backend Message -->

            <asp:Label
                ID="lblMessage"
                runat="server"
                Visible="false" />


            <!-- Hospital Information -->

            <div class="doctors-hospital-info">

                <div class="doctors-hospital-icon">

                    <svg xmlns="http://www.w3.org/2000/svg"
                        width="30"
                        height="30"
                        viewBox="0 0 24 24"
                        fill="none"
                        stroke="currentColor"
                        stroke-width="1.8"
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

                    <span class="doctors-hospital-label">
                        Registered Hospital
                    </span>

                    <asp:Label
                        ID="lblHospitalName"
                        runat="server"
                        CssClass="doctors-hospital-name" />

                </div>

            </div>


            <!-- Affiliated Doctors Table -->

            <div class="table-responsive doctors-table-wrapper">

                <asp:GridView
                    ID="gvDoctors"
                    runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table doctors-table"
                    GridLines="None"
                    UseAccessibleHeader="true"
                    EmptyDataText="No doctors are associated with this hospital.">

                    <Columns>

                        <asp:BoundField
                            DataField="DoctorCode"
                            HeaderText="Doctor Code">

                            <ItemStyle CssClass="doctors-code" />

                        </asp:BoundField>


                        <asp:BoundField
                            DataField="FullName"
                            HeaderText="Doctor Name">

                            <ItemStyle CssClass="doctors-name" />

                        </asp:BoundField>


                        <asp:BoundField
                            DataField="Specialization"
                            HeaderText="Specialization">

                            <ItemStyle CssClass="doctors-specialization" />

                        </asp:BoundField>


                        <asp:BoundField
                            DataField="LicenseNumber"
                            HeaderText="License Number">

                            <ItemStyle CssClass="doctors-license" />

                        </asp:BoundField>


                        <asp:TemplateField HeaderText="Verification">

                            <ItemTemplate>

                                <span class='<%#
                                    Convert.ToBoolean(Eval("IsVerified"))
                                    ? "doctor-status-badge doctor-status-verified"
                                    : "doctor-status-badge doctor-status-pending"
                                    %>'>

                                    <%#
                                        Convert.ToBoolean(Eval("IsVerified"))
                                        ? "Verified"
                                        : "Pending Verification"
                                    %>

                                </span>

                            </ItemTemplate>

                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Availability">

                            <ItemTemplate>

                                <span class='<%#
                                    Convert.ToBoolean(Eval("IsAvailable"))
                                    ? "doctor-status-badge doctor-status-available"
                                    : "doctor-status-badge doctor-status-unavailable"
                                    %>'>

                                    <%#
                                        Convert.ToBoolean(Eval("IsAvailable"))
                                        ? "Available"
                                        : "Unavailable"
                                    %>

                                </span>

                            </ItemTemplate>

                        </asp:TemplateField>

                    </Columns>


                    <EmptyDataTemplate>

                        <div class="doctors-empty-state">

                            <div class="doctors-empty-icon">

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

                                    <circle cx="12" cy="8" r="4" />

                                    <path d="M4 21v-2a7 7 0 0 1 7-7h2a7 7 0 0 1 7 7v2" />

                                </svg>

                            </div>

                            <h5>No Affiliated Doctors Found</h5>

                            <p>
                                No doctors are currently associated
                                with your registered hospital.
                            </p>

                        </div>

                    </EmptyDataTemplate>

                </asp:GridView>

            </div>


            <!-- Information Notice -->

            <div class="doctors-info-notice">

                <strong>Doctor Affiliation Information</strong>

                This section displays the professional details,
                verification status and availability of doctors
                associated with your hospital.

            </div>


            <!-- Back to Dashboard -->

            <a runat="server"
                href="~/HospitalManager/Dashboard.aspx"
                class="doctors-back-btn">

                &larr; Back to Dashboard

            </a>

        </div>

    </div>

</asp:Content>
