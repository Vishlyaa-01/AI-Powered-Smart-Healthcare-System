<%@ Page Title="My Appointments"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="MyAppointments.aspx.cs"
    Inherits="SmartHealthcareWeb.Patient.MyAppointments" %>

<asp:Content
    ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="healthcare-inner-page">
        <div class="container">

            <!-- Page Header -->
            <div class="healthcare-page-header animate-fade-in">

                <span class="healthcare-page-tag">
                    PATIENT PORTAL | APPOINTMENTS
                </span>

                <h1>My Appointments</h1>

                <p>
                    View your booked appointments, consultation
                    schedules, and current appointment status
                    in one place.
                </p>

            </div>

            <!-- Server Message -->
            <asp:Label
                ID="lblMessage"
                runat="server"
                Visible="false" />

            <!-- Page Actions -->
            <div class="d-flex justify-content-end mb-4">

                <a runat="server"
                    href="~/Patient/BookAppointment.aspx"
                    class="btn btn-healthcare healthcare-action-button">

                    + Book New Appointment

                </a>

            </div>

            <!-- Appointment History -->
            <div class="healthcare-panel animate-slide-up">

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
                            <path d="M8 14h3M8 17h6" />

                        </svg>

                    </div>

                    <div>

                        <h2>Appointment History</h2>

                        <p>
                            Your scheduled consultations
                            and appointment updates.
                        </p>

                    </div>

                </div>

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvMyAppointments"
                        runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-hover healthcare-data-table"
                        GridLines="None"
                        EmptyDataText="You have no appointments yet.">

                        <Columns>

                            <asp:BoundField
                                DataField="AppointmentCode"
                                HeaderText="Appointment Code">

                                <ItemStyle
                                    CssClass="healthcare-code-cell" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="AppointmentDate"
                                HeaderText="Date"
                                DataFormatString="{0:dd MMM yyyy}">

                                <ItemStyle
                                    CssClass="healthcare-nowrap" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="StartTime"
                                HeaderText="Start">

                                <ItemStyle
                                    CssClass="healthcare-nowrap" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="EndTime"
                                HeaderText="End">

                                <ItemStyle
                                    CssClass="healthcare-nowrap" />

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="AppointmentType"
                                HeaderText="Type" />

                            <asp:BoundField
                                DataField="ReasonForVisit"
                                HeaderText="Reason">

                                <ItemStyle
                                    CssClass="healthcare-reason-cell" />

                            </asp:BoundField>

                            <asp:TemplateField HeaderText="Status">

                                <ItemTemplate>

                                    <span class="healthcare-status"
                                        data-status='<%#: Eval("Status") %>'>

                                        <%#: Eval("Status") %>

                                    </span>

                                </ItemTemplate>

                            </asp:TemplateField>

                        </Columns>

                        <EmptyDataTemplate>

                            <div class="healthcare-empty-state">

                                <svg viewBox="0 0 24 24"
                                    fill="none"
                                    stroke="currentColor"
                                    stroke-width="1.5"
                                    stroke-linecap="round"
                                    stroke-linejoin="round"
                                    aria-hidden="true">

                                    <rect x="3" y="5"
                                        width="18" height="16" rx="2" />

                                    <path d="M16 3v4M8 3v4M3 10h18" />
                                    <path d="M9 15h6" />

                                </svg>

                                <h5>No Appointments Yet</h5>

                                <p>
                                    Your booked appointments
                                    will appear here.
                                </p>

                                <a runat="server"
                                    href="~/Patient/BookAppointment.aspx"
                                    class="btn btn-healthcare">

                                    Book Your First Appointment

                                </a>

                            </div>

                        </EmptyDataTemplate>

                    </asp:GridView>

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