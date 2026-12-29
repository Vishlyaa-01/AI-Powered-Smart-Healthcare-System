
<%@ Page Title="My Doctor Profile"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="MyProfile.aspx.cs"
    Inherits="SmartHealthcareWeb.Doctor.MyProfile" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container py-5">

        <h2 class="fw-bold mb-3">My Doctor Profile</h2>

        <p class="text-muted">
            View your personal and professional information.
        </p>

        <asp:Label ID="lblMessage"
            runat="server"
            CssClass="text-danger d-block mb-3"
            Visible="false" />

        <asp:Panel ID="pnlProfile"
            runat="server"
            Visible="false">
            
            <!-- Doctor Profile Photograph -->
            <div class="card shadow-sm border-0 mb-4">
                <div class="card-body p-4">

                    <h4 class="mb-3">Profile Photograph</h4>

                    <asp:Image
                        ID="imgDoctorPhoto"
                        runat="server"
                        Visible="false"
                        AlternateText="Doctor Profile Photograph"
                        CssClass="rounded border mb-3"
                        Style="width:150px;height:150px;object-fit:cover;" />

                    <p class="text-muted small">
                        Upload a JPG or PNG photograph, maximum 2 MB.
                    </p>

                    <div class="row g-3 align-items-end">
                        <div class="col-md-6">
                            <asp:FileUpload
                                ID="fuDoctorPhoto"
                                runat="server"
                                CssClass="form-control"
                                accept=".jpg,.jpeg,.png,image/jpeg,image/png" />
                        </div>

                        <div class="col-md-auto">
                            <asp:Button
                                ID="btnUploadDoctorPhoto"
                                runat="server"
                                Text="Upload Photograph"
                                CssClass="btn btn-healthcare"
                                CausesValidation="false"
                                Enabled="true"
                                OnClick="btnUploadDoctorPhoto_Click" />
                        </div>
                    </div>

                </div>
            </div>

        <!-- Doctor Profile Editing Button -->
        <div class="d-flex justify-content-end mb-3">

            <asp:Button
                ID="btnEditProfile"
                runat="server"
                Text="Edit / Complete Profile"
                CssClass="btn btn-healthcare"
                CausesValidation="false"
                OnClick="btnEditProfile_Click" />

        </div>
            
            <!-- Edit Doctor Profile Panel -->
            <asp:Panel
                ID="pnlEditProfile"
                runat="server"
                Visible="false"
                CssClass="card shadow-sm border-0 mb-4">

                <div class="card-body p-4">
                    
                <asp:HiddenField
                    ID="hfProfileVersion"
                    runat="server" />

                    <h4 class="mb-3">
                        Edit / Complete My Doctor Profile
                    </h4>

                    <div class="row g-3">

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
                                CssClass="form-control"
                                TextMode="Date" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Gender
                            </label>

                            <asp:DropDownList ID="ddlGender"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem Value="">
                                    Select Gender
                                </asp:ListItem>
                                <asp:ListItem>Male</asp:ListItem>
                                <asp:ListItem>Female</asp:ListItem>
                                <asp:ListItem>Other</asp:ListItem>
                                <asp:ListItem>Prefer not to say</asp:ListItem>

                            </asp:DropDownList>
                        </div>
                        
                        
                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Phone Number
                            </label>

                            <asp:TextBox ID="txtPhone"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="16" />
                        </div>

                        <div class="col-12 mt-4">
                            <h5 class="fw-bold">
                                Professional Information
                            </h5>
                            <hr />
                        </div>
                        
                        <!-- Doctor Qualifications -->
                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Qualifications
                            </label>

                            <asp:TextBox
                                ID="txtQualification"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="500"
                                placeholder="MBBS, MD, DNB" />

                            <small class="text-muted">
                                Enter multiple qualifications separated by commas.
                            </small>
                        </div>

                        <!-- Doctor Specialization -->
                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Specialization
                            </label>

                            <asp:TextBox
                                ID="txtSpecialization"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="100"
                                placeholder="e.g. General Medicine" />
                        </div>
                        
                        <div class="col-12">
                            <div class="alert alert-warning mb-0">
                                <strong>Professional Details Verification</strong>
                                <p class="mb-0 mt-2">
                                    Changes to your qualifications or specialization
                                    require administrator review. Your currently
                                    approved professional details will remain unchanged
                                    until the changes are approved.
                                </p>
                            </div>
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Years of Experience
                            </label>

                            <asp:TextBox ID="txtExperience"
                                runat="server"
                                CssClass="form-control"
                                TextMode="Number" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Consultation Fee (₹)
                            </label>

                            <asp:TextBox ID="txtConsultationFee"
                                runat="server"
                                CssClass="form-control"
                                placeholder="Enter consultation fee" />
                        </div>

                        <div class="col-12">
                            <label class="form-label fw-semibold">
                                Professional Biography
                            </label>

                            <asp:TextBox ID="txtAbout"
                                runat="server"
                                CssClass="form-control"
                                TextMode="MultiLine"
                                Rows="4"
                                MaxLength="2000"
                                placeholder="Describe your professional experience" />
                        </div>

                    </div>

                    <div class="d-flex gap-2 mt-4">

                        <asp:Button
                            ID="btnSaveProfile"
                            runat="server"
                            Text="Save Changes"
                            CssClass="btn btn-healthcare"
                            Enabled="true"
                            ValidationGroup="DoctorProfileGroup"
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
                        Saving will be enabled after validation
                        and database updates are implemented.
                    </p>

                </div>
            </asp:Panel>

            <div class="card shadow-sm border-0 mb-4">
                <div class="card-body p-4">

                    <h4 class="mb-3">Doctor Identification</h4>

                    <p>
                        <strong>Doctor Code:</strong>
                        <asp:Label ID="lblDoctorCode"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Full Name:</strong>
                        <asp:Label ID="lblFullName"
                            runat="server" />
                    </p>

                    <p class="mb-0">
                        <strong>Verification Status:</strong>
                        <asp:Label ID="lblVerificationStatus"
                            runat="server" />
                    </p>

                </div>
            </div>

            <div class="card shadow-sm border-0 mb-4">
                <div class="card-body p-4">

                    <h4 class="mb-3">Personal Information</h4>

                    <p>
                        <strong>Gender:</strong>
                        <asp:Label ID="lblGender"
                            runat="server" />
                    </p>

                    <p class="mb-0">
                        <strong>Date of Birth:</strong>
                        <asp:Label ID="lblDOB"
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
                        <strong>Phone Number:</strong>
                        <asp:Label ID="lblPhone"
                            runat="server" />
                    </p>

                </div>
            </div>

            <div class="card shadow-sm border-0 mb-4">
                <div class="card-body p-4">

                    <h4 class="mb-3">Professional Information</h4>

                    <p>
                        <strong>Qualifications:</strong>
                        <asp:Label ID="lblQualification"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Specialization:</strong>
                        <asp:Label ID="lblSpecialization"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Experience:</strong>
                        <asp:Label ID="lblExperience"
                            runat="server" />
                    </p>

                    <p>
                        <strong>License Number:</strong>
                        <asp:Label ID="lblLicenseNumber"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Consultation Fee:</strong>
                        <asp:Label ID="lblConsultationFee"
                            runat="server" />
                    </p>

                    <p class="mb-0">
                        <strong>About:</strong>
                        <asp:Label ID="lblAbout"
                            runat="server" />
                    </p>

                </div>
            </div>


            <!-- Doctor Certificate Management -->
            <div class="card shadow-sm border-0 mb-4">
                <div class="card-body p-4">

                    <h4 class="mb-3">
                        Professional Certificates
                    </h4>

                    <p class="text-muted">
                        Upload supporting documents for your
                        professional qualifications and medical registration.
                        PDF files only, maximum 5 MB per certificate.
                    </p>

                    <div class="row g-3">

                        <!-- Degree Certificate -->
                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Degree Certificate
                            </label>

                            <asp:FileUpload
                                ID="fuDegreeCertificate"
                                runat="server"
                                CssClass="form-control"
                                accept=".pdf,application/pdf" />

                            <asp:Button
                                ID="btnUploadDegree"
                                runat="server"
                                Text="Upload Degree Certificate"
                                CssClass="btn btn-outline-primary mt-2"
                                Enabled="true"
                                CausesValidation="false"
                                OnClick="btnUploadDegree_Click" />
                        </div>

                        <!-- Medical Registration Certificate -->
                        <div class="col-md-6">
                            <label class="form-label fw-semibold">
                                Medical Registration Certificate
                            </label>

                            <asp:FileUpload
                                ID="fuMedicalRegistration"
                                runat="server"
                                CssClass="form-control"
                                accept=".pdf,application/pdf" />

                            <asp:Button
                                ID="btnUploadMedicalRegistration"
                                runat="server"
                                Text="Upload Registration Certificate"
                                CssClass="btn btn-outline-primary mt-2"
                                Enabled="true"
                                CausesValidation="false"
                                OnClick="btnUploadMedicalRegistration_Click" />
                        </div>

                    </div>
                    <div class="mt-4">
                        <h5 class="fw-bold mb-3">
                            My Uploaded Certificates
                        </h5>

                        <div class="table-responsive">
                            <asp:GridView
                                ID="gvDoctorCertificates"
                                runat="server"
                                AutoGenerateColumns="false"
                                CssClass="table table-striped table-hover"
                                GridLines="None"
                                EmptyDataText="No certificates uploaded yet.">

                                <Columns>

                                    <asp:BoundField
                                        DataField="DocumentType"
                                        HeaderText="Document Type" />

                                    <asp:BoundField
                                        DataField="OriginalFileName"
                                        HeaderText="File Name"
                                        HtmlEncode="true" />

                                    <asp:BoundField
                                        DataField="UploadedAt"
                                        HeaderText="Uploaded At"
                                        DataFormatString="{0:dd MMM yyyy HH:mm}" />

                                    <asp:BoundField
                                        DataField="VerificationStatus"
                                        HeaderText="Verification Status" />
                                    
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:HyperLink
                                                ID="lnkDownloadCertificate"
                                                runat="server"
                                                Text="Download"
                                                CssClass="btn btn-sm btn-outline-primary"
                                                NavigateUrl='<%# ResolveUrl(
                                                    "~/CertificateDownload.ashx?id=" +
                                                    Eval("Id").ToString()) %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>

                            </asp:GridView>
                        </div>
                    </div>

                    <div class="alert alert-warning mt-4 mb-0">
                        <strong>Certificate Verification Information</strong>

                        <p class="mt-2 mb-2">
                            All uploaded certificates require administrator
                            review before they can be treated as verified.
                        </p>

                        <p class="mb-0">
                            If a certificate is rejected, upload a new corrected
                            PDF using the appropriate upload option above.
                            Your previously rejected document will remain
                            in the certificate history for reference.
                        </p>
                    </div>

                </div>
            </div>


            <a runat="server"
               href="~/Doctor/Dashboard.aspx"
               class="btn btn-outline-secondary">
                Back to Dashboard
            </a>

        </asp:Panel>

    </div>

</asp:Content>
