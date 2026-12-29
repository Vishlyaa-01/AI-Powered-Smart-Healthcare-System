
<%@ Page Title="My Patient Profile"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="MyProfile.aspx.cs"
    Inherits="SmartHealthcareWeb.Patient.MyProfile" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container py-5">

        <h2 class="fw-bold mb-3">
            My Patient Profile
        </h2>

        <p class="text-muted">
            View your personal information and
            SmartHealthcare identification details.
        </p>

        <asp:Label ID="lblMessage"
            runat="server"
            Visible="false"
            CssClass="text-danger d-block mb-3" />

        <asp:Panel ID="pnlProfile"
            runat="server"
            Visible="false">
            
            <!-- Patient Profile Photograph -->
            <div class="card shadow-sm border-0 mb-4">
                <div class="card-body p-4">

                    <h4 class="mb-3">
                        My Profile Photograph
                    </h4>

                    <div class="d-flex flex-wrap align-items-center gap-4">

                        <asp:Image
                            ID="imgProfilePhoto"
                            runat="server"
                            Width="120"
                            Height="120"
                            AlternateText="Patient profile photograph"
                            CssClass="rounded-circle border"
                            Visible="false" />

                        <div>
                            <asp:FileUpload
                                ID="fuProfilePhoto"
                                runat="server"
                                CssClass="form-control mb-2"
                                accept=".jpg,.jpeg,.png,image/jpeg,image/png" />

                            <asp:Button
                                ID="btnUploadPhoto"
                                runat="server"
                                Text="Upload Photograph"
                                CssClass="btn btn-healthcare"
                                CausesValidation="false"
                                Enabled="true"
                                OnClick="btnUploadPhoto_Click" />

                            <p class="text-muted small mt-2 mb-0">
                                JPG or PNG only. Maximum upload size: 2 MB.
                            </p>
                        </div>

                    </div>

                </div>
            </div>

            <!-- Profile Editing Controls -->
            <div class="d-flex justify-content-end mb-3">

                <asp:Button
                    ID="btnEditProfile"
                    runat="server"
                    Text="Edit / Complete Profile"
                    CssClass="btn btn-healthcare"
                    CausesValidation="false"
                    OnClick="btnEditProfile_Click" />

            </div>
            
            <!-- Edit Patient Profile Panel -->
            <asp:Panel
                ID="pnlEditProfile"
                runat="server"
                Visible="false"
                CssClass="card shadow-sm border-0 mb-4">

                <div class="card-body p-4">

                    <h4 class="mb-3">
                        Edit / Complete My Profile
                    </h4>

                    <div class="row g-3">

                        <!-- Blood Group -->
                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Blood Group
                            </label>

                            <asp:DropDownList
                                ID="ddlBloodGroup"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem Value="">
                                    -- Select Blood Group --
                                </asp:ListItem>

                                <asp:ListItem>A+</asp:ListItem>
                                <asp:ListItem>A-</asp:ListItem>
                                <asp:ListItem>B+</asp:ListItem>
                                <asp:ListItem>B-</asp:ListItem>
                                <asp:ListItem>AB+</asp:ListItem>
                                <asp:ListItem>AB-</asp:ListItem>
                                <asp:ListItem>O+</asp:ListItem>
                                <asp:ListItem>O-</asp:ListItem>

                            </asp:DropDownList>
                        </div>

                        <!-- Height -->
                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Height (cm)
                            </label>

                            <asp:TextBox
                                ID="txtHeight"
                                runat="server"
                                CssClass="form-control"
                                TextMode="Number"
                                placeholder="Enter height in cm" />
                        </div>

                        <!-- Weight -->
                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Weight (kg)
                            </label>

                            <asp:TextBox
                                ID="txtWeight"
                                runat="server"
                                CssClass="form-control"
                                TextMode="Number"
                                placeholder="Enter weight in kg" />
                        </div>

                        <!-- Phone Number -->
                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Phone Number
                            </label>

                            <asp:TextBox
                                ID="txtPhone"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="16"
                                placeholder="Enter phone number" />
                        </div>
                        
                        <!-- Additional Personal Information -->
                        <div class="col-12 mt-4">
                            <h5 class="fw-bold">Personal Information</h5>
                            <hr />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Full Name
                            </label>
                            <asp:TextBox ID="txtFullName"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="100" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Date of Birth
                            </label>
                            <asp:TextBox ID="txtDOB"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Gender
                            </label>
                            <asp:DropDownList ID="ddlGender"
                                runat="server"
                                CssClass="form-select">
                                <asp:ListItem Value="">Select Gender</asp:ListItem>
                                <asp:ListItem>Male</asp:ListItem>
                                <asp:ListItem>Female</asp:ListItem>
                                <asp:ListItem>Other</asp:ListItem>
                                <asp:ListItem>Prefer not to say</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <!-- Address Information -->
                        <div class="col-12 mt-4">
                            <h5 class="fw-bold">Residential Address</h5>
                            <hr />
                        </div>

                        <div class="col-12">
                            <label class="form-label fw-semibold">
                                Street Address
                            </label>
                            <asp:TextBox ID="txtStreet"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="300" />
                        </div>

                        <div class="col-md-4">
                            <label class="form-label fw-semibold">City</label>
                            <asp:TextBox ID="txtCity"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="100" />
                        </div>

                        <div class="col-md-4">
                            <label class="form-label fw-semibold">State</label>
                            <asp:TextBox ID="txtState"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="100" />
                        </div>

                        <div class="col-md-4">
                            <label class="form-label fw-semibold">
                                Postal Code
                            </label>
                            <asp:TextBox ID="txtPostalCode"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="10" />
                        </div>

                        <!-- Emergency Contact -->
                        <div class="col-12 mt-4">
                            <h5 class="fw-bold">Emergency Contact</h5>
                            <hr />
                        </div>

                        <div class="col-md-4">
                            <label class="form-label fw-semibold">
                                Contact Name
                            </label>
                            <asp:TextBox ID="txtEmergencyName"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="100" />
                        </div>

                        <div class="col-md-4">
                            <label class="form-label fw-semibold">
                                Relationship
                            </label>
                            <asp:TextBox ID="txtEmergencyRelationship"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="50" />
                        </div>

                        <div class="col-md-4">
                            <label class="form-label fw-semibold">
                                Emergency Phone
                            </label>
                            <asp:TextBox ID="txtEmergencyPhone"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="16" />
                        </div>

                        <!-- Self-Reported Medical Information -->
                        <div class="col-12 mt-4">
                            <h5 class="fw-bold">
                                Health & Medical Information
                            </h5>
                            <p class="text-muted small">
                                Optional, self-reported information.
                                Enter multiple items separated by commas.
                                These details are not clinically verified.
                            </p>
                            <hr />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Known Allergies
                            </label>
                            <asp:TextBox ID="txtAllergies"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="3"
                                CssClass="form-control"
                                placeholder="e.g. Penicillin, Peanuts" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Chronic Medical Conditions
                            </label>
                            <asp:TextBox ID="txtChronicDiseases"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="3"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Current Medications
                            </label>
                            <asp:TextBox ID="txtMedications"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="3"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Past Medical History
                            </label>
                            <asp:TextBox ID="txtMedicalHistory"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="3"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Past Surgical History
                            </label>
                            <asp:TextBox ID="txtSurgicalHistory"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="3"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Family Medical History
                            </label>
                            <asp:TextBox ID="txtFamilyHistory"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="3"
                                CssClass="form-control" />
                        </div>

                    </div>

                    <div class="d-flex gap-2 mt-4">

                    <asp:Button
                        ID="btnSaveProfile"
                        runat="server"
                        Text="Save Changes"
                        CssClass="btn btn-healthcare"
                        Enabled="true"
                        ValidationGroup="ProfileGroup"
                        OnClick="btnSaveProfile_Click" />

                        <asp:Button
                            ID="btnCancelEdit"
                            runat="server"
                            Text="Cancel"
                            CssClass="btn btn-outline-secondary"
                            CausesValidation="false"
                            OnClick="btnCancelEdit_Click" />

                    </div>

                    <p class="text-muted small mt-3 mb-0">
                        Saving will be enabled after server-side
                        validation and database updates are implemented.
                    </p>

                </div>

            </asp:Panel>

            <div class="card shadow-sm border-0 mb-4">
                <div class="card-body p-4">

                    <h4 class="mb-3">Patient Identification</h4>

                    <p>
                        <strong>Patient Code:</strong>
                        <asp:Label ID="lblPatientCode"
                            runat="server" />
                    </p>

                    <p class="mb-0">
                        <strong>Full Name:</strong>
                        <asp:Label ID="lblFullName"
                            runat="server" />
                    </p>

                </div>
            </div>

            <div class="card shadow-sm border-0 mb-4">
                <div class="card-body p-4">

                    <h4 class="mb-3">Personal Information</h4>

                    <p>
                        <strong>Date of Birth:</strong>
                        <asp:Label ID="lblDOB"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Gender:</strong>
                        <asp:Label ID="lblGender"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Blood Group:</strong>
                        <asp:Label ID="lblBloodGroup"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Height:</strong>
                        <asp:Label ID="lblHeight"
                            runat="server" />
                    </p>

                    <p class="mb-0">
                        <strong>Weight:</strong>
                        <asp:Label ID="lblWeight"
                            runat="server" />
                    </p>

                </div>
            </div>

            <div class="card shadow-sm border-0 mb-4">
                <div class="card-body p-4">

                    <h4 class="mb-3">Contact Information</h4>

                    <p>
                        <strong>Email:</strong>
                        <asp:Label ID="lblEmail"
                            runat="server" />
                    </p>

                    <p class="mb-0">
                        <strong>Phone:</strong>
                        <asp:Label ID="lblPhone"
                            runat="server" />
                    </p>

                </div>
            </div>
            
            <!-- Residential Address -->
            <div class="card shadow-sm border-0 mb-4">
                <div class="card-body p-4">

                    <h4 class="mb-3">
                        Residential Address
                    </h4>

                    <p>
                        <strong>Street:</strong>
                        <asp:Label ID="lblStreet"
                            runat="server" />
                    </p>

                    <p>
                        <strong>City:</strong>
                        <asp:Label ID="lblCity"
                            runat="server" />
                    </p>

                    <p>
                        <strong>State:</strong>
                        <asp:Label ID="lblState"
                            runat="server" />
                    </p>

                    <p class="mb-0">
                        <strong>Postal Code:</strong>
                        <asp:Label ID="lblPostalCode"
                            runat="server" />
                    </p>

                </div>
            </div>

        </asp:Panel>

    </div>

</asp:Content>
