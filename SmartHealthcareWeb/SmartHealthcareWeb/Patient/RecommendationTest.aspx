
<%@ Page Title="Recommendation Test"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="RecommendationTest.aspx.cs"
    Inherits="SmartHealthcareWeb.Patient.RecommendationTest" %>

<asp:Content
    ID="MainContentArea"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container py-5">

        <div class="card shadow-sm border-0">
            <div class="card-body p-4">

                <h3 class="fw-bold mb-3">
                    SmartHealthcare Recommendation Test
                </h3>

                <div class="alert alert-warning">
                    <strong>Development test only.</strong>
                    Recommendations are based on
                    existing medical records and are
                    not medical diagnoses.
                </div>

                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    CssClass="text-muted d-block mb-3" />

                <asp:Button
                    ID="btnGenerate"
                    runat="server"
                    Text="Generate Follow-Up Guidance"
                    CssClass="btn btn-healthcare"
                    CausesValidation="false"
                    OnClick="btnGenerate_Click" />

                <hr />

                <asp:BulletedList
                    ID="lstRecommendations"
                    runat="server"
                    CssClass="list-group" />

            </div>
        </div>

    </div>

</asp:Content>
