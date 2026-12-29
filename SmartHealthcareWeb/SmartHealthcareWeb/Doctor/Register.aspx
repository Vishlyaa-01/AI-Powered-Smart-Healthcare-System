
<%@ Page Title="Doctor Registration"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Register.aspx.cs"
    Inherits="SmartHealthcareWeb.Doctor.Register" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

<section class="registration-section">

    <div class="container">

        <div class="registration-header animate-fade-in">

            <span class="hero-eyebrow">
                PROFESSIONAL REGISTRATION
            </span>

            <h2 class="mt-3">
                Create Your Doctor Account
            </h2>

            <p class="text-muted">
                Join SmartHealthcare and connect with patients
                through your professional healthcare account.
            </p>

        </div>

        <div class="registration-card animate-slide-up">

            <div>
                    <asp:Label ID="lblMessage"
                        runat="server"
                        Visible="false" />

                    <h5 class="registration-group-title">
                        <span class="registration-group-number">01</span>
                        Personal Information
                    </h5>

                    <div class="row g-3">

                        <div class="col-md-6">
                            <label class="form-label">Full Name</label>
                            <asp:TextBox ID="txtFullName"
                                runat="server"
                                MaxLength="100"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Email Address</label>
                            <asp:TextBox ID="txtEmail"
                                runat="server"
                                TextMode="Email"
                                MaxLength="254"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Phone Number</label>
                            <asp:TextBox ID="txtPhone"
                                runat="server"
                                MaxLength="15"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Gender</label>
                            <asp:DropDownList ID="ddlGender"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem Text="Select Gender" Value="" />
                                <asp:ListItem Text="Male" Value="Male" />
                                <asp:ListItem Text="Female" Value="Female" />
                                <asp:ListItem Text="Other" Value="Other" />
                                <asp:ListItem Text="Prefer not to say"
                                    Value="Prefer not to say" />
                            </asp:DropDownList>
                        </div>

                    </div>

                    <hr class="my-4" />

                    <h5 class="registration-group-title">
                        <span class="registration-group-number">02</span>
                        Professional Information
                    </h5>

                    <div class="row g-3">

                        <div class="col-md-6">
                            <label class="form-label">
                                Medical Qualification
                            </label>
                            <asp:TextBox ID="txtQualification"
                                runat="server"
                                MaxLength="150"
                                CssClass="form-control"
                                placeholder="e.g. MBBS" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                Specialization
                            </label>
                            <asp:TextBox ID="txtSpecialization"
                                runat="server"
                                MaxLength="150"
                                CssClass="form-control"
                                placeholder="e.g. General Medicine" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                Medical License Number
                            </label>
                            <asp:TextBox ID="txtLicenseNumber"
                                runat="server"
                                MaxLength="100"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                Years of Experience
                            </label>
                            <asp:TextBox ID="txtExperience"
                                runat="server"
                                TextMode="Number"
                                CssClass="form-control"
                                min="0" max="70" />
                        </div>

                        <div class="col-md-12">
                            <label class="form-label">
                                Associated Hospital
                            </label>
                            <asp:DropDownList ID="ddlHospital"
                                runat="server"
                                CssClass="form-select" />
                        </div>

                    </div>

                    <hr class="my-4" />

                    <h5 class="registration-group-title">
                        <span class="registration-group-number">03</span>
                        Account Security
                    </h5>

                    <div class="row g-3">

                        <div class="col-md-6">
                            <label class="form-label">Password</label>

                            <div class="password-wrapper">

                                <asp:TextBox ID="txtPassword"
                                    runat="server"
                                    TextMode="Password"
                                    CssClass="form-control"
                                    autocomplete="new-password" />

                                <button type="button"
                                    class="password-toggle"
                                    aria-label="Show password"
                                    aria-pressed="false"
                                    onclick="toggleRegistrationPassword(this)">
                                    Show
                                </button>

                            </div>

                            <small class="text-muted">
                                Minimum 12 characters.
                            </small>
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                Confirm Password
                            </label>

                            <div class="password-wrapper">

                                <asp:TextBox ID="txtConfirmPassword"
                                    runat="server"
                                    TextMode="Password"
                                    CssClass="form-control"
                                    autocomplete="new-password" />

                                <button type="button"
                                    class="password-toggle"
                                    aria-label="Show password"
                                    aria-pressed="false"
                                    onclick="toggleRegistrationPassword(this)">
                                    Show
                                </button>

                            </div>

                        </div>

                    </div>

                    <div class="mt-4">
                        <asp:Button ID="btnRegister"
                            runat="server"
                            Text="Submit Doctor Registration"
                            CssClass="btn btn-healthcare registration-submit w-100"
                            OnClick="btnRegister_Click" />
                    </div>

                    <div class="registration-notice">

                        <strong>Administrator Verification Required</strong>

                        <p class="mb-0 mt-2">
                            Your registration will remain pending until
                            reviewed and approved by an administrator.
                        </p>

                    </div>

                    <div class="registration-navigation">

                        Already have an account?

                        <a runat="server"
                           href="~/Login.aspx"
                           class="fw-semibold text-decoration-none">
                            Sign In
                        </a>

                    </div>

                </div>
            </div>

        </div>
    </section>

</asp:Content>
