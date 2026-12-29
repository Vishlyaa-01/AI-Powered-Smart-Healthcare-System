<%@ Page Title="Book Appointment"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="BookAppointment.aspx.cs"
    Inherits="SmartHealthcareWeb.Patient.BookAppointment" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="healthcare-inner-page">
        <div class="container">

            <!-- Page Header -->
            <div class="healthcare-page-header animate-fade-in">

                <span class="healthcare-page-tag">
                    PATIENT PORTAL | APPOINTMENTS
                </span>

                <h1>Book Appointment</h1>

                <p>
                    Schedule your consultation with a healthcare
                    professional by selecting a hospital, doctor,
                    and suitable appointment time.
                </p>

            </div>

            <!-- Appointment Form -->
            <div class="healthcare-panel healthcare-form-panel
                        animate-slide-up">

                <div class="healthcare-panel-heading">

                    <div class="healthcare-panel-icon">
                        <svg viewBox="0 0 24 24"
                            fill="none"
                            stroke="currentColor"
                            stroke-width="1.8"
                            stroke-linecap="round"
                            stroke-linejoin="round"
                            aria-hidden="true">

                            <rect x="3" y="5"
                                width="18" height="16" rx="2" />

                            <path d="M16 3v4M8 3v4M3 10h18" />
                            <path d="M12 13v5M9.5 15.5h5" />

                        </svg>
                    </div>

                    <div>
                        <h2>Appointment Details</h2>
                        <p>Complete the information below.</p>
                    </div>

                </div>

                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    Visible="false" />

                <!-- Healthcare Provider -->
                <div class="healthcare-form-group">

                    <h3 class="healthcare-form-group-title">

                        <span class="healthcare-group-number">
                            01
                        </span>

                        Healthcare Provider

                    </h3>

                    <div class="row g-4">

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="ddlHospital"
                                CssClass="form-label"
                                Text="Hospital" />

                            <asp:DropDownList
                                ID="ddlHospital"
                                runat="server"
                                CssClass="form-select"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlHospital_SelectedIndexChanged">
                            </asp:DropDownList>

                            <div class="healthcare-field-help">
                                Select your preferred hospital.
                            </div>

                        </div>

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="ddlDoctor"
                                CssClass="form-label"
                                Text="Doctor" />

                            <asp:DropDownList
                                ID="ddlDoctor"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem
                                    Text="-- Select Doctor --"
                                    Value="" />

                            </asp:DropDownList>

                            <div class="healthcare-field-help">
                                Select a doctor from the chosen hospital.
                            </div>

                        </div>

                    </div>

                </div>

                <!-- Consultation Schedule -->
                <div class="healthcare-form-group">

                    <h3 class="healthcare-form-group-title">

                        <span class="healthcare-group-number">
                            02
                        </span>

                        Consultation Schedule

                    </h3>

                    <div class="row g-4">

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtAppointmentDate"
                                CssClass="form-label"
                                Text="Appointment Date" />

                            <asp:TextBox
                                ID="txtAppointmentDate"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />

                        </div>

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="ddlAppointmentType"
                                CssClass="form-label"
                                Text="Appointment Type" />

                            <asp:DropDownList
                                ID="ddlAppointmentType"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem
                                    Text="Offline"
                                    Value="Offline" />

                                <asp:ListItem
                                    Text="Online"
                                    Value="Online" />

                            </asp:DropDownList>

                        </div>

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtStartTime"
                                CssClass="form-label"
                                Text="Start Time" />

                            <asp:TextBox
                                ID="txtStartTime"
                                runat="server"
                                TextMode="Time"
                                CssClass="form-control" />

                        </div>

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtEndTime"
                                CssClass="form-label"
                                Text="End Time" />

                            <asp:TextBox
                                ID="txtEndTime"
                                runat="server"
                                TextMode="Time"
                                CssClass="form-control" />

                        </div>

                    </div>

                </div>

                <!-- Reason for Consultation -->
                <div class="healthcare-form-group">

                    <h3 class="healthcare-form-group-title">

                        <span class="healthcare-group-number">
                            03
                        </span>

                        Reason for Visit

                    </h3>

                    <asp:Label
                        runat="server"
                        AssociatedControlID="txtReason"
                        CssClass="form-label"
                        Text="Describe your reason for consultation" />

                    <asp:TextBox
                        ID="txtReason"
                        runat="server"
                        TextMode="MultiLine"
                        Rows="3"
                        MaxLength="500"
                        CssClass="form-control"
                        placeholder="Briefly describe your reason for visiting the doctor..." />

                    <div class="healthcare-field-help">
                        Maximum 500 characters.
                    </div>

                </div>

                <!-- Appointment Notice -->
                <div class="healthcare-form-note mb-4">

                    <strong>Appointment Information</strong>

                    <div class="mt-1">
                        Your appointment request is subject to
                        confirmation by the doctor. You can track
                        its status from My Appointments.
                    </div>

                </div>

                <!-- Form Actions -->
                <div class="d-flex flex-wrap gap-3">

                    <asp:Button
                        ID="btnBook"
                        runat="server"
                        Text="Book Appointment"
                        CssClass="btn btn-healthcare healthcare-action-button"
                        OnClick="btnBook_Click" />

                    <a runat="server"
                        href="~/Patient/MyAppointments.aspx"
                        class="btn btn-outline-secondary healthcare-action-button">

                        View My Appointments

                    </a>

                </div>

            </div>

            <!-- Back Navigation -->
            <a runat="server"
                href="~/Patient/Dashboard.aspx"
                class="healthcare-back-link">

                &larr; Back to Patient Dashboard

            </a>

        </div>
    </div>

</asp:Content>