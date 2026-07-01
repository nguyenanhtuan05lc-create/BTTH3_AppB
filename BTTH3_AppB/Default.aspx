<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="BTTH3_AppB._Default" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>AppB - Server</title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>APP B - SERVER (NHẬN DỮ LIỆU)</h2>

        <asp:Label ID="lblInfo" runat="server" Font-Bold="true" />
        <br /><br />

        <asp:Label ID="lblProduct" runat="server" ForeColor="Blue" />
        <br /><br />

        Phản hồi:
        <asp:TextBox ID="txtFeedback" runat="server" Width="300px" />
        <br /><br />

        <asp:Button ID="btnSendBack" runat="server"
            Text="Gửi phản hồi về AppA"
            OnClick="btnSendBack_Click" />

        <br /><br />

        <asp:Label ID="lblStatus" runat="server" ForeColor="Green" />

    </form>
</body>
</html>