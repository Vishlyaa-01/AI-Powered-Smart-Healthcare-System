<%@ Page Title="Verify Doctors"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="VerifyDoctors.aspx.cs"
    Inherits="SmartHealthcareWeb.Admin.VerifyDoctors" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <style>
.admin-work .admin-hero {background:linear-gradient(110deg,#102f45,#087e89);color:white;padding:38px;border-radius:24px;margin-bottom:28px;}
.admin-work .admin-hero h2 {color:white;font-size:36px;font-weight:700;}
.admin-work .admin-hero p {color:#e0f2f4;margin:0;}
.admin-work .portal-tag {display:inline-block;background:rgba(255,255,255,.15);border-radius:30px;padding:8px 16px;font-size:12px;font-weight:600;margin-bottom:16px;}
.admin-work .card {border-radius:24px;border:1px solid #e5eaed!important;box-shadow:0 8px 28px rgba(16,47,69,.06)!important;}
.admin-work .card-body {padding:30px!important;}
.admin-work h4,.admin-work h5 {color:#102f45;font-weight:700;}
.admin-work .table-responsive {border:1px solid #e5eaed;border-radius:12px;margin-bottom:20px;overflow-x:auto;}
.admin-work .admin-table {margin:0;vertical-align:middle;}
.admin-work .admin-table th {background:#e5f3f3!important;color:#102f45;padding:16px 14px!important;white-space:nowrap;font-size:13px;border:0;}
.admin-work .admin-table td {padding:17px 14px!important;color:#374151;font-size:14px;vertical-align:middle;overflow-wrap:anywhere;min-width:100px;}
.admin-work .admin-table td:first-child {font-weight:600;color:#102f45;min-width:150px;}
.admin-work .admin-table .btn {white-space:nowrap;}
.admin-work .status-pill {display:inline-block;border-radius:30px;padding:7px 12px;font-size:12px;font-weight:600;white-space:nowrap;background:#f1f3f5;color:#475569;}
.admin-work .status-good {background:#dcf3e7;color:#18734d;}
.admin-work .status-wait {background:#fff3d6;color:#946200;}
.admin-work .status-bad {background:#fce4e4;color:#b33b3b;}
.admin-work .btn-primary {background:#087e89;border-color:#087e89;}
.admin-work .btn {border-radius:10px;}
.admin-work .form-control,.admin-work .form-select {border-radius:10px;padding:12px;}
.admin-work .form-label {font-weight:600;color:#102f45;}
.admin-work input[type=checkbox] {margin-right:6px;accent-color:#087e89;}
.admin-work .admin-note {background:#e5f3f3;color:#176b75;padding:15px;border-radius:10px;}
@media(max-width:767px){.admin-work .admin-hero{padding:24px}.admin-work .admin-hero h2{font-size:28px}.admin-work .card-body{padding:18px!important;}}
</style>
<div class="container py-4 admin-work"><div class="admin-hero"><span class="portal-tag">ADMIN PORTAL | DOCTOR VERIFICATION</span><h2>Doctor Verification</h2><p>Review doctor accounts, professional changes and supporting certificates.</p></div>
<asp:Label ID="lblMessage" runat="server" Visible="false" />

        <!-- Existing Doctor Account Verification -->
        <div class="card shadow-sm border-0">
            <div class="card-body p-4">
<h4 class="mb-4">Registered Doctor Accounts</h4>
                <div class="table-responsive">
                    <asp:GridView
                        ID="gvDoctors"
                        runat="server"
                        AutoGenerateColumns="false"
                        OnRowCommand="gvDoctors_RowCommand"
                        CssClass="table table-hover admin-table"
                        GridLines="None"
                        EmptyDataText="No doctors found.">
                        <Columns>
                            <asp:BoundField DataField="DoctorCode" HeaderText="Doctor Code" />
                            <asp:BoundField DataField="FullName" HeaderText="Doctor Name" />
                            <asp:BoundField DataField="Specialization" HeaderText="Specialization" />
                            <asp:BoundField DataField="LicenseNumber" HeaderText="License Number" />
                            <asp:TemplateField HeaderText="Verification"><ItemTemplate><span class='<%# Convert.ToBoolean(Eval("IsVerified")) ? "status-pill status-good" : "status-pill status-wait" %>'><%# Convert.ToBoolean(Eval("IsVerified")) ? "Verified" : "Pending" %></span></ItemTemplate></asp:TemplateField>

                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:Button
                                        ID="btnApprove"
                                        runat="server"
                                        Text="Approve"
                                        CommandName="ApproveDoctor"
                                        CommandArgument='<%# Eval("Id").ToString() %>'
                                        CssClass="btn btn-sm btn-success"
                                        Enabled='<%# !(bool)Eval("IsVerified") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                           
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- Pending Professional Details Review -->
        <div class="card shadow-sm border-0 mt-4">
            <div class="card-body p-4">
                <h4 class="mb-3">Pending Professional Changes</h4>
                <p class="text-muted">
                    Review changes submitted by doctors to their qualifications and specialization.
                </p>
                <div class="table-responsive">
                    <asp:GridView
                        ID="gvPendingProfessionalChanges"
                        runat="server"
                        AutoGenerateColumns="false"
                        OnRowCommand="gvPendingProfessionalChanges_RowCommand"
                        CssClass="table table-hover admin-table"
                        GridLines="None"
                        EmptyDataText="No pending professional changes.">
                        <Columns>
                            <asp:BoundField DataField="DoctorCode" HeaderText="Doctor Code" />
                            <asp:BoundField DataField="FullName" HeaderText="Doctor Name" />
                            <asp:TemplateField HeaderText="Current Qualifications">
                                <ItemTemplate>
                                    <%# Server.HtmlEncode(
                                        string.Join(", ",
                                            (System.Collections.Generic.IEnumerable<string>)
                                            Eval("Qualification") ?? new string[0])) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Requested Qualifications">
                                <ItemTemplate>
                                    <%# Server.HtmlEncode(
                                        string.Join(", ",
                                            (System.Collections.Generic.IEnumerable<string>)
                                            Eval("PendingQualification") ?? new string[0])) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Specialization" HeaderText="Current Specialization" />
                            <asp:BoundField DataField="PendingSpecialization" HeaderText="Requested Specialization" />
                            <asp:BoundField DataField="ProfessionalDetailsReviewStatus" HeaderText="Review Status" />
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <div class="d-flex gap-2">
                                        <asp:Button
                                            ID="btnApproveProfessional"
                                            runat="server"
                                            Text="Approve"
                                            CommandName="ApproveProfessional"
                                            CommandArgument='<%# Eval("Id").ToString() + "|" + Eval("ProfileVersion").ToString() %>'
                                            CssClass="btn btn-sm btn-success"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Approve these professional changes?');" />
                                        <asp:Button
                                            ID="btnRejectProfessional"
                                            runat="server"
                                            Text="Reject"
                                            CommandName="RejectProfessional"
                                            CommandArgument='<%# Eval("Id").ToString() + "|" + Eval("ProfileVersion").ToString() %>'
                                            CssClass="btn btn-sm btn-outline-danger"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Reject these professional changes?');" />
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <p class="admin-note small mt-3 mb-0">
                    Review supporting documents before deciding on professional changes.
                </p>
            </div>
        </div>

        <!-- Doctor Certificate Verification: separate, page-level GridView -->
        <div class="card shadow-sm border-0 mt-4">
            <div class="card-body p-4">
                <h4 class="mb-3">Doctor Certificate Verification</h4>
                <p class="text-muted">
                    Review degree and medical registration certificates uploaded by doctors.
                    Documents must be inspected before approval.
                </p>
                <div class="table-responsive">
                    <asp:GridView
                        ID="gvDoctorCertificateReviews"
                        runat="server"
                        AutoGenerateColumns="false"
                        OnRowCommand="gvDoctorCertificateReviews_RowCommand"
                        CssClass="table table-hover admin-table"
                        GridLines="None"
                        EmptyDataText="No certificates awaiting verification.">
                        <Columns>
                            <asp:BoundField DataField="DoctorCode" HeaderText="Doctor Code" />
                            <asp:BoundField DataField="DoctorName" HeaderText="Doctor Name" />
                            <asp:BoundField DataField="DocumentType" HeaderText="Certificate Type" />
                            <asp:BoundField DataField="OriginalFileName" HeaderText="File Name" HtmlEncode="true" />
                            <asp:BoundField DataField="UploadedAt" HeaderText="Uploaded At" DataFormatString="{0:dd MMM yyyy HH:mm}" />
                            <asp:BoundField DataField="VerificationStatus" HeaderText="Status" />
                            <asp:TemplateField HeaderText="Document">
                                <ItemTemplate>
                                    <asp:HyperLink
                                        ID="lnkReviewCertificate"
                                        runat="server"
                                        Text="Download"
                                        CssClass="btn btn-sm btn-outline-primary"
                                        NavigateUrl='<%# ResolveUrl(
                                            "~/CertificateDownload.ashx?id=" +
                                            Eval("Id").ToString()) %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Review Actions">
                                <ItemTemplate>
                                    <div class="d-flex gap-2">

                                        <asp:Button
                                            ID="btnApproveCertificate"
                                            runat="server"
                                            Text="Approve"
                                            CommandName="ApproveCertificate"
                                            CommandArgument='<%# Eval("Id").ToString() + "|Pending" %>'
                                            CssClass="btn btn-sm btn-success"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Approve this certificate?');" />

                                        <asp:Button
                                            ID="btnRejectCertificate"
                                            runat="server"
                                            Text="Reject"
                                            CommandName="RejectCertificate"
                                            CommandArgument='<%# Eval("Id").ToString() + "|Pending" %>'
                                            CssClass="btn btn-sm btn-outline-danger"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Reject this certificate?');" />

                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>
                <p class="admin-note small mt-3 mb-0">
                    Download and inspect each certificate before approving
                    or rejecting it. Verification decisions are recorded
                    with the administrator's ID and review timestamp.
                </p>

            </div>
        </div>

        <a runat="server"
           href="~/Admin/Dashboard.aspx"
           class="btn btn-outline-secondary mt-3">
            &larr; Back to Dashboard
        </a>
    </div>
</asp:Content>
    