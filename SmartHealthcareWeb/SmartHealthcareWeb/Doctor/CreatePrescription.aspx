
<%@ Page Title="Create Prescription"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="CreatePrescription.aspx.cs"
    Inherits="SmartHealthcareWeb.Doctor.CreatePrescription" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="healthcare-inner-page">
        <div class="container">

            <div class="healthcare-page-header animate-fade-in">

                <span class="healthcare-page-tag">
                    DOCTOR PORTAL | PRESCRIPTIONS
                </span>

                <h1>Create Prescription</h1>

                <p>
                    Prepare a digital prescription containing
                    medication details, instructions and
                    follow-up recommendations.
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

                            <rect x="5" y="3"
                                  width="14" height="18"
                                  rx="2" />
                            <path d="M9 8h6M9 12h6M9 16h4" />
                            <path d="M15 19l3 2 3-4" />

                        </svg>

                    </div>

                    <div>
                        <h2>Digital Prescription Form</h2>
                        <p>
                            Enter prescription details
                            for the selected medical record.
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
                        Medical Record &amp; Diagnosis
                    </h3>

                    <div class="row g-4">

                        <div class="col-12">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="ddlMedicalRecord"
                                CssClass="form-label"
                                Text="Medical Record" />

                            <asp:DropDownList
                                ID="ddlMedicalRecord"
                                runat="server"
                                CssClass="form-select" />

                            <div class="healthcare-field-help">
                                Select the medical record
                                associated with this prescription.
                            </div>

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
                                Rows="2"
                                CssClass="form-control"
                                placeholder="Enter the diagnosis associated with this prescription..." />

                        </div>

                    </div>

                </div>

                <div class="healthcare-form-group">

                    <h3 class="healthcare-form-group-title">
                        <span class="healthcare-group-number">
                            02
                        </span>
                        Medicine Details
                    </h3>

                    <div class="row g-4">

                        <div class="col-12">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtMedicineName"
                                CssClass="form-label"
                                Text="Medicine Name" />

                            <asp:TextBox
                                ID="txtMedicineName"
                                runat="server"
                                CssClass="form-control"
                                placeholder="Enter medicine name..." />

                        </div>

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtDosage"
                                CssClass="form-label"
                                Text="Dosage" />

                            <asp:TextBox
                                ID="txtDosage"
                                runat="server"
                                CssClass="form-control" />

                        </div>

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtFrequency"
                                CssClass="form-label"
                                Text="Frequency" />

                            <asp:TextBox
                                ID="txtFrequency"
                                runat="server"
                                CssClass="form-control" />

                        </div>

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtDuration"
                                CssClass="form-label"
                                Text="Duration" />

                            <asp:TextBox
                                ID="txtDuration"
                                runat="server"
                                CssClass="form-control" />

                        </div>

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtQuantity"
                                CssClass="form-label"
                                Text="Quantity" />

                            <asp:TextBox
                                ID="txtQuantity"
                                runat="server"
                                TextMode="Number"
                                CssClass="form-control" />

                        </div>

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="ddlRoute"
                                CssClass="form-label"
                                Text="Route" />

                            <asp:DropDownList
                                ID="ddlRoute"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem
                                    Text="Oral"
                                    Value="Oral" />

                                <asp:ListItem
                                    Text="Topical"
                                    Value="Topical" />

                                <asp:ListItem
                                    Text="Injection"
                                    Value="Injection" />

                                <asp:ListItem
                                    Text="Other"
                                    Value="Other" />

                            </asp:DropDownList>

                        </div>

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="ddlFoodTiming"
                                CssClass="form-label"
                                Text="Before / After Food" />

                            <asp:DropDownList
                                ID="ddlFoodTiming"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem
                                    Text="Not Specified"
                                    Value="Not Specified" />

                                <asp:ListItem
                                    Text="Before Food"
                                    Value="Before Food" />

                                <asp:ListItem
                                    Text="After Food"
                                    Value="After Food" />

                                <asp:ListItem
                                    Text="With Food"
                                    Value="With Food" />

                            </asp:DropDownList>

                        </div>

                    </div>

                </div>

                <div class="healthcare-form-group">

                    <h3 class="healthcare-form-group-title">
                        <span class="healthcare-group-number">
                            03
                        </span>
                        Instructions &amp; Follow-up
                    </h3>

                    <div class="row g-4">

                        <div class="col-12">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtInstructions"
                                CssClass="form-label"
                                Text="Medicine Instructions" />

                            <asp:TextBox
                                ID="txtInstructions"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="3"
                                CssClass="form-control"
                                placeholder="Enter medicine administration instructions..." />

                        </div>

                        <div class="col-12">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtDoctorAdvice"
                                CssClass="form-label"
                                Text="Doctor Advice" />

                            <asp:TextBox
                                ID="txtDoctorAdvice"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="3"
                                CssClass="form-control"
                                placeholder="Enter advice and follow-up recommendations..." />

                        </div>

                        <div class="col-md-6">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtNextVisitDate"
                                CssClass="form-label"
                                Text="Next Visit Date (Optional)" />

                            <asp:TextBox
                                ID="txtNextVisitDate"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />

                        </div>

                    </div>

                </div>

                <div class="healthcare-form-note mb-4">

                    <strong>Prescription Information</strong>

                    <div class="mt-1">
                        Carefully review the selected
                        medical record, medication details,
                        instructions and follow-up information
                        before saving this prescription.
                    </div>

                </div>

                <div class="d-flex flex-wrap gap-3">

                    <asp:Button
                        ID="btnSavePrescription"
                        runat="server"
                        Text="Save Prescription"
                        CssClass="btn btn-healthcare healthcare-action-button"
                        OnClick="btnSavePrescription_Click" />

                    <a runat="server"
                       href="~/Doctor/Dashboard.aspx"
                       class="btn btn-outline-secondary healthcare-action-button">

                        Doctor Dashboard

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
