
<%@ Page Title="Hospital Registration"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Register.aspx.cs"
    Inherits="SmartHealthcareWeb.HospitalManager.Register" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

<section class="registration-section">

    <div class="container">

        <div class="registration-header animate-fade-in">

            <span class="hero-eyebrow">
                HOSPITAL REGISTRATION
            </span>

            <h2 class="mt-3">
                Register Your Hospital
            </h2>

            <p class="text-muted">
                Connect your healthcare institution
                with the SmartHealthcare platform.
            </p>

        </div>

        <div class="registration-card animate-slide-up">

            <div>
                    <asp:Label ID="lblMessage"
                        runat="server"
                        Visible="false" />

                    <h5 class="registration-group-title">
                        <span class="registration-group-number">01</span>
                        Representative Information
                    </h5>

                    <div class="row g-3">

                        <div class="col-md-6">
                            <label class="form-label">
                                Representative Full Name
                            </label>
                            <asp:TextBox ID="txtRepresentativeName"
                                runat="server"
                                MaxLength="100"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                Representative Email
                            </label>
                            <asp:TextBox ID="txtRepresentativeEmail"
                                runat="server"
                                TextMode="Email"
                                MaxLength="254"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-12">
                            <label class="form-label">
                                Representative Phone Number
                            </label>
                            <asp:TextBox ID="txtRepresentativePhone"
                                runat="server"
                                MaxLength="15"
                                CssClass="form-control" />
                        </div>

                    </div>

                    <hr class="my-4" />

                    <h5 class="registration-group-title">
                        <span class="registration-group-number">02</span>
                        Hospital Information
                    </h5>

                    <div class="row g-3">

                        <div class="col-md-6">
                            <label class="form-label">
                                Hospital Name
                            </label>
                            <asp:TextBox ID="txtHospitalName"
                                runat="server"
                                MaxLength="200"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                Hospital Type
                            </label>
                            <asp:DropDownList ID="ddlHospitalType"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem
                                    Text="-- Select Hospital Type --"
                                    Value="" />

                                <asp:ListItem
                                    Text="Government"
                                    Value="Government" />

                                <asp:ListItem
                                    Text="Private"
                                    Value="Private" />

                                <asp:ListItem
                                    Text="Trust"
                                    Value="Trust" />

                                <asp:ListItem
                                    Text="Other"
                                    Value="Other" />

                            </asp:DropDownList>
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                Hospital Registration Number
                            </label>
                            <asp:TextBox ID="txtRegistrationNumber"
                                runat="server"
                                MaxLength="100"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                Hospital Email Address
                            </label>
                            <asp:TextBox ID="txtHospitalEmail"
                                runat="server"
                                TextMode="Email"
                                MaxLength="254"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-12">
                            <label class="form-label">
                                Hospital Phone Number
                            </label>
                            <asp:TextBox ID="txtHospitalPhone"
                                runat="server"
                                MaxLength="15"
                                CssClass="form-control" />
                        </div>

                    </div>

                    <hr class="my-4" />

                    <h5 class="registration-group-title">
                        <span class="registration-group-number">03</span>
                        Hospital Address
                    </h5>

                    <div class="row g-3">

                        <div class="col-md-12">
                            <label class="form-label">
                                Street Address
                            </label>
                            <asp:TextBox ID="txtAddressLine"
                                runat="server"
                                MaxLength="300"
                                CssClass="form-control"
                                placeholder="Building, street, area" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                City
                            </label>
                            <asp:TextBox ID="txtCity"
                                runat="server"
                                MaxLength="100"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                State
                            </label>
                            <asp:TextBox ID="txtState"
                                runat="server"
                                MaxLength="100"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                PIN Code
                            </label>
                            <asp:TextBox ID="txtPostalCode"
                                runat="server"
                                MaxLength="6"
                                CssClass="form-control"
                                placeholder="6-digit PIN code" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                Country
                            </label>
                            <input type="text"
                                class="form-control"
                                value="India"
                                readonly="readonly" />
                        </div>

                    </div>

                    <hr class="my-4" />

                    <h5 class="registration-group-title">
                        <span class="registration-group-number">04</span>
                        Account Security
                    </h5>

                    <div class="row g-3">

                        <div class="col-md-6">
                            <label class="form-label">
                                Password
                            </label>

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
                            Text="Submit Hospital Registration"
                            CssClass="btn btn-healthcare registration-submit w-100"
                            OnClick="btnRegister_Click" />

                    </div>

                    <div class="registration-notice">

                        <strong>Administrator Verification Required</strong>

                        <p class="mb-0 mt-2">
                            Your hospital registration will remain pending
                            until reviewed and approved by an administrator.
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
