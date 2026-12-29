<%@ Page Title="Laboratory Verification" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VerifyLaboratories.aspx.cs" Inherits="SmartHealthcareWeb.Admin.VerifyLaboratories" %>

<asp:Content ID="MainContentArea" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .admin-work .admin-hero {
            background: linear-gradient(110deg,#102f45,#087e89);
            color: white;
            padding: 38px;
            border-radius: 24px;
            margin-bottom: 28px;
        }

            .admin-work .admin-hero h2 {
                color: white;
                font-size: 36px;
                font-weight: 700;
            }

            .admin-work .admin-hero p {
                color: #e0f2f4;
                margin: 0;
            }

        .admin-work .portal-tag {
            display: inline-block;
            background: rgba(255,255,255,.15);
            border-radius: 30px;
            padding: 8px 16px;
            font-size: 12px;
            font-weight: 600;
            margin-bottom: 16px;
        }

        .admin-work .card {
            border-radius: 24px;
            border: 1px solid #e5eaed !important;
            box-shadow: 0 8px 28px rgba(16,47,69,.06) !important;
        }

        .admin-work .card-body {
            padding: 30px !important;
        }

        .admin-work h4, .admin-work h5 {
            color: #102f45;
            font-weight: 700;
        }

        .admin-work .table-responsive {
            border: 1px solid #e5eaed;
            border-radius: 12px;
            margin-bottom: 20px;
            overflow-x: auto;
        }

        .admin-work .admin-table {
            margin: 0;
            vertical-align: middle;
        }

            .admin-work .admin-table th {
                background: #e5f3f3 !important;
                color: #102f45;
                padding: 16px 14px !important;
                white-space: nowrap;
                font-size: 13px;
                border: 0;
            }

            .admin-work .admin-table td {
                padding: 17px 14px !important;
                color: #374151;
                font-size: 14px;
                vertical-align: middle;
                overflow-wrap: anywhere;
                min-width: 100px;
            }

                .admin-work .admin-table td:first-child {
                    font-weight: 600;
                    color: #102f45;
                    min-width: 150px;
                }

            .admin-work .admin-table .btn {
                white-space: nowrap;
            }

        .admin-work .status-pill {
            display: inline-block;
            border-radius: 30px;
            padding: 7px 12px;
            font-size: 12px;
            font-weight: 600;
            white-space: nowrap;
            background: #f1f3f5;
            color: #475569;
        }

        .admin-work .status-good {
            background: #dcf3e7;
            color: #18734d;
        }

        .admin-work .status-wait {
            background: #fff3d6;
            color: #946200;
        }

        .admin-work .status-bad {
            background: #fce4e4;
            color: #b33b3b;
        }

        .admin-work .btn-primary {
            background: #087e89;
            border-color: #087e89;
        }

        .admin-work .btn {
            border-radius: 10px;
        }

        .admin-work .form-control, .admin-work .form-select {
            border-radius: 10px;
            padding: 12px;
        }

        .admin-work .form-label {
            font-weight: 600;
            color: #102f45;
        }

        .admin-work input[type=checkbox] {
            margin-right: 6px;
            accent-color: #087e89;
        }

        .admin-work .admin-note {
            background: #e5f3f3;
            color: #176b75;
            padding: 15px;
            border-radius: 10px;
        }

        @media(max-width:767px) {
            .admin-work .admin-hero {
                padding: 24px
            }

                .admin-work .admin-hero h2 {
                    font-size: 28px
                }

            .admin-work .card-body {
                padding: 18px !important;
            }
        }
    </style>
    <div class="container py-4 admin-work">
        <div class="admin-hero"><span class="portal-tag">ADMIN PORTAL | LABORATORY VERIFICATION</span><h2>Laboratory Verification</h2>
            <p>Review laboratory facilities and maintain payment information.</p>
        </div>
        <asp:Label ID="lblMessage" runat="server" Visible="false" />
        <div class="card mb-4">
            <div class="card-body">
                <h4 class="mb-4">Registered Laboratories</h4>
                <div class="table-responsive">
                    <asp:GridView ID="gvLaboratories" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="table table-hover admin-table" EmptyDataText="No laboratories found." OnRowCommand="gvLaboratories_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="LabCode" HeaderText="Lab Code" />
                            <asp:BoundField DataField="LabName" HeaderText="Laboratory Name" />
                            <asp:BoundField DataField="LabType" HeaderText="Type" />
                            <asp:BoundField DataField="RegistrationNumber" HeaderText="Registration No." />
                            <asp:TemplateField HeaderText="Active">
                                <ItemTemplate><span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "status-pill status-good" : "status-pill status-bad" %>'><%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %></span></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Verification">
                                <ItemTemplate><span class='<%# Convert.ToBoolean(Eval("IsVerified")) ? "status-pill status-good" : "status-pill status-wait" %>'><%# Convert.ToBoolean(Eval("IsVerified")) ? "Verified" : "Pending" %></span></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Payment Methods">
                                <ItemTemplate><%# Eval("AcceptedPaymentMethods") == null ? "Not provided" : Server.HtmlEncode(string.Join(", ", (System.Collections.Generic.List<string>)Eval("AcceptedPaymentMethods"))) %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="UpiId" HeaderText="UPI ID" NullDisplayText="Not provided" HtmlEncode="true" />
                            <asp:BoundField DataField="PaymentInstructions" HeaderText="Payment Instructions" NullDisplayText="Not provided" HtmlEncode="true" />
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:Button ID="btnApprove" runat="server" Text="Approve" CommandName="ApproveLaboratory" CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-sm btn-success" CausesValidation="false" Enabled='<%# !(bool)Eval("IsVerified") && (bool)Eval("IsActive") %>' /></ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
        <div class="card mb-4">
            <div class="card-body">
                <h4 class="mb-4">Update Laboratory Payment Information</h4>
                <p class="admin-note">Enter only accepted payment methods and the laboratory payment UPI ID. Do not enter passwords, card details or sensitive credentials.</p>
                <div class="mb-3">
                    <asp:Label runat="server" AssociatedControlID="ddlPaymentLaboratory" CssClass="form-label" Text="Select Laboratory" /><asp:DropDownList ID="ddlPaymentLaboratory" runat="server" CssClass="form-select" /></div>
                <div class="mb-3">
                    <div class="form-label">Accepted Payment Methods</div>
                    <asp:CheckBoxList ID="cblLabPaymentMethods" runat="server" RepeatDirection="Horizontal" RepeatLayout="Table" CellPadding="8">
                        <asp:ListItem Value="Cash">Cash</asp:ListItem>
                        <asp:ListItem Value="UPI">UPI</asp:ListItem>
                        <asp:ListItem Value="Card">Card</asp:ListItem>
                        <asp:ListItem Value="Net Banking">Net Banking</asp:ListItem>
                    </asp:CheckBoxList></div>
                <div class="mb-3">
                    <asp:Label runat="server" AssociatedControlID="txtLabUpiId" CssClass="form-label" Text="UPI ID" /><asp:TextBox ID="txtLabUpiId" runat="server" CssClass="form-control" MaxLength="100" placeholder="demo.lab@upi" /></div>
                <div class="mb-3">
                    <asp:Label runat="server" AssociatedControlID="txtLabPaymentInstructions" CssClass="form-label" Text="Payment Instructions" /><asp:TextBox ID="txtLabPaymentInstructions" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" CssClass="form-control" /></div>
                <asp:Label ID="lblLabPaymentMessage" runat="server" Visible="false" CssClass="d-block mb-3" />
                <asp:Button ID="btnSaveLabPayment" runat="server" Text="Save Laboratory Payment Information" CssClass="btn btn-primary" Enabled="true" CausesValidation="false" OnClick="btnSaveLabPayment_Click" />
            </div>
        </div>
        <a runat="server" href="~/Admin/Dashboard.aspx" class="btn btn-outline-secondary mt-3">&larr; Back to Dashboard</a>
    </div>
</asp:Content>
