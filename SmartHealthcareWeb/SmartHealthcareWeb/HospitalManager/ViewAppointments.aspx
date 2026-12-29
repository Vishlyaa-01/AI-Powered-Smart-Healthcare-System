<%@ Page Title="Hospital Appointments"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ViewAppointments.aspx.cs"
    Inherits="SmartHealthcareWeb.HospitalManager.ViewAppointments" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <style>
        /* Page Header */

        .appointments-page-header {
            background: linear-gradient(110deg, #102f45, #087e89);
            color: #ffffff;
            padding: 38px;
            border-radius: 24px;
            margin-bottom: 32px;
        }

        .appointments-portal-badge {
            display: inline-block;
            background: rgba(255, 255, 255, 0.14);
            padding: 8px 16px;
            border-radius: 30px;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 16px;
        }

        .appointments-page-header h1 {
            font-size: 40px;
            font-weight: 700;
            margin-bottom: 14px;
        }

        .appointments-page-header p {
            color: #e0f2f4;
            font-size: 16px;
            margin-bottom: 0;
        }

        /* Main Card */

        .appointments-main-card {
            background: #ffffff;
            border: 1px solid #e5eaed;
            border-radius: 24px;
            padding: 34px;
            box-shadow: 0 8px 28px rgba(16, 47, 69, 0.05);
        }

        .appointments-card-heading {
            display: flex;
            align-items: center;
            gap: 16px;
            margin-bottom: 28px;
        }

        .appointments-heading-icon {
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

        .appointments-card-heading h4 {
            color: #102f45;
            font-weight: 700;
            margin-bottom: 5px;
        }

        .appointments-card-heading p {
            color: #6b7280;
            font-size: 14px;
            margin-bottom: 0;
        }

        /* Hospital Information */

        .appointments-hospital-info {
            display: flex;
            align-items: center;
            gap: 14px;
            background: #f2f7f9;
            border: 1px solid #e3ecef;
            border-radius: 12px;
            padding: 18px 20px;
            margin-bottom: 28px;
        }

        .appointments-hospital-icon {
            color: #087e89;
            flex-shrink: 0;
        }

        .appointments-hospital-label {
            display: block;
            color: #6b7280;
            font-size: 13px;
            margin-bottom: 4px;
        }

        .appointments-hospital-name {
            color: #102f45;
            font-size: 17px;
            font-weight: 700;
            overflow-wrap: anywhere;
        }

        /* Appointments Table */

        .appointments-table-wrapper {
            border: 1px solid #e5eaed;
            border-radius: 12px;
            margin-bottom: 26px;
            overflow-x: auto;
        }

        .appointments-table {
            width: 100%;
            margin-bottom: 0;
            vertical-align: middle;
            border-collapse: collapse;
        }

            .appointments-table th {
                background: #e5f3f3 !important;
                color: #102f45 !important;
                font-size: 13px;
                font-weight: 600;
                padding: 18px 14px !important;
                border: none !important;
                white-space: nowrap;
            }

            .appointments-table td {
                color: #374151;
                font-size: 14px;
                padding: 20px 14px !important;
                border-bottom: 1px solid #e8edef !important;
                vertical-align: middle;
            }

            .appointments-table tr:last-child td {
                border-bottom: none !important;
            }

            .appointments-table tr:hover td {
                background: #f7fbfc;
            }

        .appointments-code {
            color: #102f45 !important;
            font-weight: 600;
            font-size: 12px !important;
            min-width: 140px;
            max-width: 200px;
            overflow-wrap: anywhere;
        }

        .appointments-date {
            min-width: 115px;
            white-space: nowrap;
        }

        .appointments-time {
            min-width: 95px;
            white-space: nowrap;
            font-size: 13px !important;
        }

        .appointments-type {
            min-width: 110px;
        }

        .appointments-reason {
            min-width: 180px;
            max-width: 280px;
            line-height: 1.6;
            overflow-wrap: anywhere;
        }

        /* Common Status Badge */

        .appointment-status-badge,
        .appointment-payment-badge {
            display: inline-block;
            padding: 7px 13px;
            border-radius: 30px;
            font-size: 12px;
            font-weight: 600;
            white-space: nowrap;
            background: #f1f3f5;
            color: #64748b;
        }

            /* Appointment Status Colours */

            .appointment-status-badge[data-status="approved" i],
            .appointment-status-badge[data-status="confirmed" i] {
                background: #dcf3e7;
                color: #18734d;
            }

            .appointment-status-badge[data-status="pending" i] {
                background: #fff3d6;
                color: #946200;
            }

            .appointment-status-badge[data-status="rejected" i] {
                background: #fce4e4;
                color: #b33b3b;
            }

            .appointment-status-badge[data-status="completed" i] {
                background: #dbeafe;
                color: #1d4ed8;
            }

            .appointment-status-badge[data-status="cancelled" i],
            .appointment-status-badge[data-status="canceled" i] {
                background: #f1f3f5;
                color: #64748b;
            }

            /* Payment Status Colours */

            .appointment-payment-badge[data-status="paid" i] {
                background: #dcf3e7;
                color: #18734d;
            }

            .appointment-payment-badge[data-status="pending" i] {
                background: #fff3d6;
                color: #946200;
            }

            .appointment-payment-badge[data-status="unpaid" i],
            .appointment-payment-badge[data-status="failed" i] {
                background: #fce4e4;
                color: #b33b3b;
            }

            .appointment-payment-badge[data-status="refunded" i] {
                background: #dbeafe;
                color: #1d4ed8;
            }

        /* Empty Data */

        .appointments-empty-state {
            text-align: center;
            padding: 40px 20px;
            color: #6b7280;
        }

        .appointments-empty-icon {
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

        .appointments-empty-state h5 {
            color: #102f45;
            font-weight: 600;
            margin-bottom: 8px;
        }

        .appointments-empty-state p {
            font-size: 14px;
            margin-bottom: 0;
        }

        /* Information Notice */

        .appointments-info-notice {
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

            .appointments-info-notice svg {
                flex-shrink: 0;
                margin-top: 2px;
            }

            .appointments-info-notice strong {
                display: block;
                margin-bottom: 5px;
            }

        /* Back Button */

        .appointments-back-btn {
            display: inline-block;
            color: #52616e;
            border: 1px solid #dce3e7;
            border-radius: 10px;
            padding: 12px 20px;
            font-weight: 500;
            text-decoration: none;
            transition: 0.2s ease;
        }

            .appointments-back-btn:hover {
                background: #f2f7f9;
                color: #102f45;
                border-color: #087e89;
            }

        /* Responsive Design */

        @media (max-width: 767px) {

            .appointments-page-header {
                padding: 26px;
                border-radius: 18px;
            }

                .appointments-page-header h1 {
                    font-size: 30px;
                }

            .appointments-main-card {
                padding: 22px;
                border-radius: 18px;
            }

            .appointments-hospital-info {
                padding: 14px;
            }

            .appointments-table th,
            .appointments-table td {
                padding: 14px 12px !important;
            }

            .appointments-back-btn {
                width: 100%;
                text-align: center;
            }
        }
    </style>


    <div class="container py-4">

        <!-- Page Header -->

        <div class="appointments-page-header">

            <span class="appointments-portal-badge">HOSPITAL MANAGER PORTAL | APPOINTMENT MANAGEMENT
            </span>

            <h1>Hospital Appointments</h1>

            <p>
                Monitor scheduled hospital appointments,
                consultation timings, appointment status
                and recorded payment information.
           
            </p>

        </div>


        <!-- Main Card -->

        <div class="appointments-main-card">

            <div class="appointments-card-heading">

                <div class="appointments-heading-icon">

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

                        <rect x="3" y="5"
                            width="18" height="16" rx="2" />

                        <path d="M16 3v4" />

                        <path d="M8 3v4" />

                        <path d="M3 10h18" />

                        <path d="m9 15 2 2 4-4" />

                    </svg>

                </div>

                <div>

                    <h4>Hospital Appointment Records</h4>

                    <p>
                        View appointment schedules and monitor
                        their current consultation and payment status.
                   
                    </p>

                </div>

            </div>


            <!-- Backend Message -->

            <asp:Label
                ID="lblMessage"
                runat="server"
                Visible="false" />


            <!-- Hospital Information -->

            <div class="appointments-hospital-info">

                <div class="appointments-hospital-icon">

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

                    <span class="appointments-hospital-label">Registered Hospital
                    </span>

                    <asp:Label
                        ID="lblHospitalName"
                        runat="server"
                        CssClass="appointments-hospital-name" />

                </div>

            </div>


            <!-- Hospital Appointments Table -->

            <div class="table-responsive appointments-table-wrapper">

                <asp:GridView
                    ID="gvAppointments"
                    runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table appointments-table"
                    GridLines="None"
                    UseAccessibleHeader="true"
                    EmptyDataText="No appointments found for this hospital.">


                    <Columns>

                        <asp:BoundField
                            DataField="AppointmentCode"
                            HeaderText="Appointment Code">

                            <ItemStyle CssClass="appointments-code" />

                        </asp:BoundField>


                        <asp:BoundField
                            DataField="AppointmentDate"
                            HeaderText="Date"
                            DataFormatString="{0:dd MMM yyyy}">

                            <ItemStyle CssClass="appointments-date" />

                        </asp:BoundField>


                        <asp:BoundField
                            DataField="StartTime"
                            HeaderText="Start Time">

                            <ItemStyle CssClass="appointments-time" />

                        </asp:BoundField>


                        <asp:BoundField
                            DataField="EndTime"
                            HeaderText="End Time">

                            <ItemStyle CssClass="appointments-time" />

                        </asp:BoundField>


                        <asp:BoundField
                            DataField="AppointmentType"
                            HeaderText="Type">

                            <ItemStyle CssClass="appointments-type" />

                        </asp:BoundField>


                        <asp:BoundField
                            DataField="ReasonForVisit"
                            HeaderText="Reason for Visit">

                            <ItemStyle CssClass="appointments-reason" />

                        </asp:BoundField>


                        <asp:TemplateField HeaderText="Status">

                            <ItemTemplate>

                                <span class="appointment-status-badge"
                                    data-status='<%#
                    System.Web.HttpUtility.HtmlAttributeEncode(
                        Convert.ToString(Eval("Status")).Trim())
                %>'>

                                    <%#
                    System.Web.HttpUtility.HtmlEncode(
                        Convert.ToString(Eval("Status")))
                %>

            </span>

                            </ItemTemplate>

                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Payment Status">

                            <ItemTemplate>

                                <span class="appointment-payment-badge"
                                    data-status='<%#
                    System.Web.HttpUtility.HtmlAttributeEncode(
                        Convert.ToString(Eval("PaymentStatus")).Trim())
                %>'>

                                    <%#
                    System.Web.HttpUtility.HtmlEncode(
                        Convert.ToString(Eval("PaymentStatus")))
                %>

            </span>

                            </ItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                    <EmptyDataTemplate>

                        <div class="appointments-empty-state">

                            <div class="appointments-empty-icon">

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

                                    <rect x="3" y="5"
                                        width="18" height="16" rx="2" />

                                    <path d="M16 3v4" />

                                    <path d="M8 3v4" />

                                    <path d="M3 10h18" />

                                    <path d="M9 15h6" />

                                </svg>

                            </div>

                            <h5>No Hospital Appointments Found</h5>

                            <p>
                                No appointments are currently
                                recorded for your registered hospital.
                           
                            </p>

                        </div>

                    </EmptyDataTemplate>

                </asp:GridView>

            </div>


            <!-- Information Notice -->

            <div class="appointments-info-notice">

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

                    <circle cx="12" cy="12" r="10" />

                    <path d="M12 11v5" />

                    <path d="M12 8h.01" />

                </svg>

                <div>

                    <strong>Hospital Appointment Information</strong>

                    This section provides an overview of appointments
                    associated with your hospital, including scheduled
                    consultation timings, appointment status and
                    recorded payment status.

                    Appointment records are displayed for monitoring
                    purposes.

               
                </div>

            </div>


            <!-- Back to Dashboard -->

            <a runat="server"
                href="~/HospitalManager/Dashboard.aspx"
                class="appointments-back-btn">&larr; Back to Dashboard

            </a>

        </div>

    </div>

</asp:Content>
