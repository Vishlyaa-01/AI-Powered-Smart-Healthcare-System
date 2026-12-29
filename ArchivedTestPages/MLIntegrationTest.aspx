
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="MLIntegrationTest.aspx.cs"
    Inherits="SmartHealthcareWeb.MLIntegrationTest"
    Async="true" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>SmartHealthcare ML Integration Test</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="padding:30px; font-family:Arial;">
            <h2>SmartHealthcare ML Integration Test</h2>

            <p>
                This page uses fictional demonstration data.
            </p>

            <asp:Button
                ID="btnTestPrediction"
                runat="server"
                Text="Test ML Prediction"
                OnClick="btnTestPrediction_Click" />

            <hr />

            <asp:Label
                ID="lblResult"
                runat="server" />
        </div>
    </form>
</body>
</html>
