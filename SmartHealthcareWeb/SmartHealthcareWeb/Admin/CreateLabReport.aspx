
<%@ Page Title="Create Lab Report"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="CreateLabReport.aspx.cs"
    Inherits="SmartHealthcareWeb.Admin.CreateLabReport" %>

<asp:Content ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container py-5">

        <h2 class="fw-bold mb-2">
            Create Laboratory Report
        </h2>

        <p class="text-muted mb-4">
            Enter fictional laboratory results
            for system demonstration.
        </p>

        <asp:Label ID="lblMessage"
            runat="server"
            Visible="false" />

        <div class="card shadow-sm border-0">
            <div class="card-body p-4">

                <div class="mb-3">
                    <label class="form-label">
                        Patient
                    </label>

                    <asp:DropDownList
                        ID="ddlPatient"
                        runat="server"
                        CssClass="form-select" />
                </div>

                <div class="mb-3">
                    <label class="form-label">
                        Laboratory
                    </label>

                    <asp:DropDownList
                        ID="ddlLaboratory"
                        runat="server"
                        CssClass="form-select" />
                </div>

                <div class="mb-3">
                    <label class="form-label">
                        Test Name
                    </label>

                    <asp:TextBox
                        ID="txtTestName"
                        runat="server"
                        CssClass="form-control" />
                </div>

                <div class="mb-3">
                    <label class="form-label">
                        Test Category
                    </label>

                    <asp:DropDownList
                        ID="ddlCategory"
                        runat="server"
                        CssClass="form-select">

                        <asp:ListItem Text="Blood"
                            Value="Blood" />

                        <asp:ListItem Text="Urine"
                            Value="Urine" />

                        <asp:ListItem Text="Other"
                            Value="Other" />

                    </asp:DropDownList>
                </div>

                <h5 class="mt-4 mb-3">
                    Test Result Details
                </h5>

                <div class="mb-3">
                    <label class="form-label">
                        Parameter Name
                    </label>

                    <asp:TextBox
                        ID="txtParameter"
                        runat="server"
                        CssClass="form-control" />
                </div>

                <div class="row">

                    <div class="col-md-6 mb-3">
                        <label class="form-label">
                            Result Value
                        </label>

                        <asp:TextBox
                            ID="txtResult"
                            runat="server"
                            CssClass="form-control" />
                    </div>

                    <div class="col-md-6 mb-3">
                        <label class="form-label">
                            Unit
                        </label>

                        <asp:TextBox
                            ID="txtUnit"
                            runat="server"
                            CssClass="form-control" />
                    </div>

                </div>

                <div class="mb-3">
                    <label class="form-label">
                        Reference Range
                    </label>

                    <asp:TextBox
                        ID="txtNormalRange"
                        runat="server"
                        CssClass="form-control" />
                </div>

                <div class="mb-3">
                    <label class="form-label">
                        Result Status
                    </label>

                    <asp:DropDownList
                        ID="ddlResultStatus"
                        runat="server"
                        CssClass="form-select">

                        <asp:ListItem Text="Normal"
                            Value="Normal" />

                        <asp:ListItem Text="High"
                            Value="High" />

                        <asp:ListItem Text="Low"
                            Value="Low" />

                        <asp:ListItem Text="Critical"
                            Value="Critical" />

                    </asp:DropDownList>
                </div>

                <div class="mb-3">
                    <label class="form-label">
                        Report Remarks
                    </label>

                    <asp:TextBox
                        ID="txtRemarks"
                        runat="server"
                        TextMode="MultiLine"
                        Rows="3"
                        CssClass="form-control" />
                </div>

                <asp:Button
                    ID="btnSaveReport"
                    runat="server"
                    Text="Save Laboratory Report"
                    CssClass="btn btn-healthcare"
                    OnClick="btnSaveReport_Click" />

            </div>
        </div>

    </div>

</asp:Content>
