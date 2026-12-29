
<%@ Page Title="Create Medical Record"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="CreateMedicalRecord.aspx.cs"
    Inherits="SmartHealthcareWeb.Doctor.CreateMedicalRecord" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="healthcare-inner-page">
        <div class="container">

            <div class="healthcare-page-header animate-fade-in">

                <span class="healthcare-page-tag">
                    DOCTOR PORTAL | PATIENT CARE
                </span>

                <h1>Create Medical Record</h1>

                <p>
                    Document patient consultation details,
                    clinical observations, diagnosis and
                    follow-up information.
                </p>

            </div>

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

                            <rect x="5" y="4"
                                  width="14" height="18"
                                  rx="2" />
                            <rect x="9" y="2"
                                  width="6" height="4"
                                  rx="1" />
                            <path d="M12 10v8M8 14h8" />

                        </svg>

                    </div>

                    <div>
                        <h2>Consultation Record</h2>
                        <p>
                            Enter the patient's medical
                            consultation information.
                        </p>
                    </div>

                </div>

                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    Visible="false" />

                <div class="healthcare-form-group">

                    <h3 class="healthcare-form-group-title">
                        <span class="healthcare-group-number">
                            01
                        </span>
                        Appointment Information
                    </h3>

                    <div class="row g-4">

                        <div class="col-md-7">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="ddlAppointment"
                                CssClass="form-label"
                                Text="Approved Appointment" />

                            <asp:DropDownList
                                ID="ddlAppointment"
                                runat="server"
                                CssClass="form-select" />

                            <div class="healthcare-field-help">
                                Select the approved appointment
                                associated with this consultation.
                            </div>

                        </div>

                        <div class="col-md-5">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="ddlRecordType"
                                CssClass="form-label"
                                Text="Record Type" />

                            <asp:DropDownList
                                ID="ddlRecordType"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem
                                    Text="Consultation"
                                    Value="Consultation" />

                                <asp:ListItem
                                    Text="Diagnosis"
                                    Value="Diagnosis" />

                                <asp:ListItem
                                    Text="Follow-up"
                                    Value="Follow-up" />

                            </asp:DropDownList>

                        </div>

                    </div>

                </div>

                <div class="healthcare-form-group">

                    <h3 class="healthcare-form-group-title">
                        <span class="healthcare-group-number">
                            02
                        </span>
                        Clinical Observations
                    </h3>

                    <div class="row g-4">

                        <div class="col-12">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtSymptoms"
                                CssClass="form-label"
                                Text="Symptoms" />

                            <asp:TextBox
                                ID="txtSymptoms"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="3"
                                CssClass="form-control"
                                placeholder="Document the patient's reported symptoms..." />

                        </div>

                        <div class="col-12">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtDiagnosis"
                                CssClass="form-label"
                                Text="Diagnosis" />

                            <asp:TextBox
                                ID="txtDiagnosis"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="3"
                                CssClass="form-control"
                                placeholder="Enter the clinical diagnosis or assessment..." />

                        </div>

                        <div class="col-12">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtTreatmentNotes"
                                CssClass="form-label"
                                Text="Treatment Notes" />

                            <asp:TextBox
                                ID="txtTreatmentNotes"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="4"
                                CssClass="form-control"
                                placeholder="Document treatment notes and consultation observations..." />

                        </div>

                    </div>

                </div>

                <div class="healthcare-form-group">

                    <h3 class="healthcare-form-group-title">
                        <span class="healthcare-group-number">
                            03
                        </span>
                        Follow-up Information
                    </h3>

                    <div class="row g-4">

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtFollowUpDate"
                                CssClass="form-label"
                                Text="Follow-up Date (Optional)" />

                            <asp:TextBox
                                ID="txtFollowUpDate"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />

                        </div>

                    </div>

                </div>

                <div class="healthcare-form-note mb-4">

                    <strong>Medical Record Information</strong>

                    <div class="mt-1">
                        Review the patient and consultation
                        information before saving the record.
                        This information will become part
                        of the patient's medical history.
                    </div>

                </div>

                <div class="d-flex flex-wrap gap-3">

                    <asp:Button
                        ID="btnSaveRecord"
                        runat="server"
                        Text="Save Medical Record"
                        CssClass="btn btn-healthcare healthcare-action-button"
                        OnClick="btnSaveRecord_Click" />

                    <a runat="server"
                       href="~/Doctor/Appointments.aspx"
                       class="btn btn-outline-secondary healthcare-action-button">
                        View Appointments
                    </a>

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
