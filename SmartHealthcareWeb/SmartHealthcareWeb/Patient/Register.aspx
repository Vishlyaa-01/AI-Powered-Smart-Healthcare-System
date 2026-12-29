
<%@ Page Title="Patient Registration"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Register.aspx.cs"
    Inherits="SmartHealthcareWeb.Patient.Register" %>


<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <style>
        .register-section {
            background: #f4f9fb;
            padding: 60px 15px;
            min-height: 80vh;
        }

        .register-card {
            background: #ffffff;
            max-width: 750px;
            margin: 0 auto;
            padding: 40px;
            border-radius: 16px;
            box-shadow: 0 10px 35px rgba(0,0,0,0.07);
        }

        .register-heading {
            color: #102a43;
            font-weight: 700;
        }

        .register-subtitle {
            color: #64748b;
        }

        .register-card .form-control,
        .register-card .form-select {
            padding: 11px;
            border-radius: 8px;
        }

        .register-card .form-control:focus,
        .register-card .form-select:focus {
            border-color: #087f8c;
            box-shadow: 0 0 0 0.2rem rgba(8,127,140,0.12);
        }

        .register-btn {
            background: #087f8c;
            color: white;
            border: none;
            padding: 12px;
            font-weight: 600;
            border-radius: 8px;
        }

        .register-btn:hover {
            background: #066875;
            color: white;
        }
    </style>

    <section class="registration-section">
        <div class="registration-card patient-registration animate-slide-up">

            <div class="registration-header">

                <span class="hero-eyebrow">
                    PATIENT REGISTRATION
                </span>

                <h2 class="mt-3">
                    Create Your Patient Account
                </h2>

                <p class="text-muted">
                    Start your connected healthcare journey.
                </p>

            </div>

            <h5 class="registration-group-title">
                <span class="registration-group-number">01</span>
                Personal Information
            </h5>

            <div class="row g-3">

                <!-- Full Name -->
                <div class="col-md-6">
                    <asp:Label runat="server"
                        AssociatedControlID="txtFullName"
                        CssClass="form-label fw-semibold"
                        Text="Full Name" />

                    <asp:TextBox ID="txtFullName"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Enter full name"
                        MaxLength="100" />

                    <asp:RequiredFieldValidator
                        runat="server"
                        ControlToValidate="txtFullName"
                        ErrorMessage="Full name is required."
                        CssClass="text-danger small"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                </div>

                <!-- Email -->
                <div class="col-md-6">
                    <asp:Label runat="server"
                        AssociatedControlID="txtEmail"
                        CssClass="form-label fw-semibold"
                        Text="Email Address" />

                    <asp:TextBox ID="txtEmail"
                        runat="server"
                        TextMode="Email"
                        CssClass="form-control"
                        placeholder="Enter email"
                        MaxLength="254" />

                    <asp:RequiredFieldValidator
                        runat="server"
                        ControlToValidate="txtEmail"
                        ErrorMessage="Email is required."
                        CssClass="text-danger small"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                </div>

                <!-- Phone Number -->
                <div class="col-md-6">
                    <asp:Label runat="server"
                        AssociatedControlID="txtPhone"
                        CssClass="form-label fw-semibold"
                        Text="Phone Number" />

                    <asp:TextBox ID="txtPhone"
                        runat="server"
                        TextMode="Phone"
                        CssClass="form-control"
                        placeholder="Enter phone number"
                        MaxLength="15" />

                    <asp:RequiredFieldValidator
                        runat="server"
                        ControlToValidate="txtPhone"
                        ErrorMessage="Phone number is required."
                        CssClass="text-danger small"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                </div>

                <!-- Date of Birth -->
                <div class="col-md-6">
                    <asp:Label runat="server"
                        AssociatedControlID="txtDOB"
                        CssClass="form-label fw-semibold"
                        Text="Date of Birth" />

                    <asp:TextBox ID="txtDOB"
                        runat="server"
                        TextMode="Date"
                        CssClass="form-control" />

                    <asp:RequiredFieldValidator
                        runat="server"
                        ControlToValidate="txtDOB"
                        ErrorMessage="Date of birth is required."
                        CssClass="text-danger small"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                </div>

                <!-- Gender -->
                <div class="col-md-12">
                    <asp:Label runat="server"
                        AssociatedControlID="ddlGender"
                        CssClass="form-label fw-semibold"
                        Text="Gender" />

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

                    <asp:RequiredFieldValidator
                        runat="server"
                        ControlToValidate="ddlGender"
                        InitialValue=""
                        ErrorMessage="Please select gender."
                        CssClass="text-danger small"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                </div>

                <!-- Password -->
                <div class="col-12">
                    <hr />

                    <h5 class="registration-group-title">
                        <span class="registration-group-number">02</span>
                        Account Security
                    </h5>
                </div>
                <div class="col-md-6">
                    <asp:Label runat="server"
                        AssociatedControlID="txtPassword"
                        CssClass="form-label fw-semibold"
                        Text="Password" />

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


                    <asp:RequiredFieldValidator
                        runat="server"
                        ControlToValidate="txtPassword"
                        ErrorMessage="Password is required."
                        CssClass="text-danger small"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                </div>

                <!-- Confirm Password -->
                <div class="col-md-6">
                    <asp:Label runat="server"
                        AssociatedControlID="txtConfirmPassword"
                        CssClass="form-label fw-semibold"
                        Text="Confirm Password" />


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


                    <asp:RequiredFieldValidator
                        runat="server"
                        ControlToValidate="txtConfirmPassword"
                        ErrorMessage="Please confirm your password."
                        CssClass="text-danger small"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />

                    <asp:CompareValidator
                        runat="server"
                        ControlToValidate="txtConfirmPassword"
                        ControlToCompare="txtPassword"
                        ErrorMessage="Passwords do not match."
                        CssClass="text-danger small"
                        Display="Dynamic"
                        ValidationGroup="RegisterGroup" />
                </div>

                <!-- Message -->
                <div class="col-12">
                    <asp:Label ID="lblMessage"
                        runat="server"
                        CssClass="text-danger small"
                        Visible="false" />
                </div>

                <!-- Register Button -->
                <div class="col-12">
                    <asp:Button ID="btnRegister"
                        runat="server"
                        Text="Create Account"
                        CssClass="btn btn-healthcare registration-submit w-100"
                        ValidationGroup="RegisterGroup"
                        OnClick="btnRegister_Click" />
                </div>

                <div class="col-12 text-center mt-3">
                    <p class="text-muted">
                        Already have an account?
                        <a runat="server" href="~/Login.aspx"
                            class="fw-semibold text-decoration-none">
                            Sign In
                        </a>
                    </p>
                </div>

            </div>
        </div>

    </section>

</asp:Content>

