
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="MLAssessmentHistory.aspx.cs"
    Inherits="SmartHealthcareWeb.MLAssessmentHistory"
    Async="true" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>ML Assessment History</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="padding:30px; font-family:Arial;">

            <h2>ML Assessment History</h2>

            <p>
                Fictional demonstration assessments only.
                Results are not medical diagnoses.
            </p>

            <asp:GridView
                ID="gvAssessments"
                runat="server"
                AutoGenerateColumns="False"
                EmptyDataText="No demonstration assessments found.">

                <Columns>
                    <asp:BoundField
                        DataField="AssessmentCode"
                        HeaderText="Assessment Code" />

                    <asp:BoundField
                        DataField="Age"
                        HeaderText="Age" />

                    <asp:BoundField
                        DataField="BMI"
                        HeaderText="BMI"
                        DataFormatString="{0:F1}" />

                    <asp:BoundField
                        DataField="PredictedClass"
                        HeaderText="Class" />

                    <asp:BoundField
                        DataField="ModelScore"
                        HeaderText="Model Score"
                        DataFormatString="{0:F4}" />

                    <asp:BoundField
                        DataField="CreatedAt"
                        HeaderText="Created At (UTC)"
                        DataFormatString="{0:yyyy-MM-dd HH:mm:ss}" />
                </Columns>
            </asp:GridView>

            <br />

            <asp:Label
                ID="lblMessage"
                runat="server" />

        </div>
    </form>
</body>
</html>
