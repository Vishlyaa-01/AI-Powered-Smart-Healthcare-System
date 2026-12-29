
<%@ Page Title="My Appointments"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Appointments.aspx.cs"
    Inherits="SmartHealthcareWeb.Doctor.Appointments" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="healthcare-inner-page">
        <div class="container">

            <div class="healthcare-page-header animate-fade-in">
                <span class="healthcare-page-tag">
                    DOCTOR PORTAL | APPOINTMENTS
                </span>

                <h1>My Appointments</h1>

                <p>
                    Review patient appointment requests,
                    manage approvals and monitor your
                    scheduled consultations.
                </p>
            </div>

            <asp:Label ID="lblMessage"
                runat="server"
                Visible="false" />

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
                                  width="18" height="16"
                                  rx="2" />
                            <path d="M8 3v4M16 3v4M3 10h18" />
                            <path d="m8 15 3 3 5-6" />
                        </svg>
                    </div>

                    <div>
                        <h2>Patient Appointments</h2>
                        <p>
                            Review pending requests and
                            manage consultation schedules.
                        </p>
                    </div>

                </div>

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvAppointments"
                        runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-hover healthcare-data-table"
                        GridLines="None"
                        EmptyDataText="No appointments found."
                        OnRowCommand="gvAppointments_RowCommand">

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
                                HeaderText="Start Time">
                                <ItemStyle
                                    CssClass="healthcare-nowrap" />
                            </asp:BoundField>

                            <asp:BoundField
                                DataField="EndTime"
                                HeaderText="End Time">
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

                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>

                                    <div class="d-flex flex-wrap gap-2">

                                        <asp:Button
                                            ID="btnApprove"
                                            runat="server"
                                            Text="Approve"
                                            CssClass="btn btn-sm btn-success"
                                            CommandName="ApproveAppointment"
                                            CommandArgument='<%# Eval("Id") %>'
                                            CausesValidation="false"
                                            Visible='<%# Eval("Status").ToString() == "Pending" %>' />

                                        <asp:Button
                                            ID="btnReject"
                                            runat="server"
                                            Text="Reject"
                                            CssClass="btn btn-sm btn-outline-danger"
                                            CommandName="RejectAppointment"
                                            CommandArgument='<%# Eval("Id") %>'
                                            CausesValidation="false"
                                            Visible='<%# Eval("Status").ToString() == "Pending" %>' />

                                    </div>

                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

                <div class="healthcare-form-note mt-4">
                    <strong>Appointment Management</strong>
                    <div class="mt-1">
                        Approval and rejection actions are
                        available for pending appointments.
                        Review the appointment details before
                        selecting an action.
                    </div>
                </div>

            </div>

            <a runat="server"
               href="~/Doctor/Dashboard.aspx"
               class="healthcare-back-link">
                &larr; Back to Doctor Dashboard
            </a>

        </div>
    </section>

</asp:Content>
