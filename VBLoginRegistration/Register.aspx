<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="Register.aspx.vb" Inherits="VBLoginRegistration.Register" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Registration</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="width:293px; margin:auto; height: 340px;">
            <h2>Register</h2>
            <asp:Label Text="Full Name:" runat="server" /><br />
            <asp:TextBox ID="txtFullname" runat="server" /><br />

            <asp:Label Text="Username:" runat="server" /><br />
            <asp:TextBox ID="txtUsername" runat="server" /><br />

            <asp:Label Text="Password:" runat="server" /><br />
            <asp:TextBox ID="txtPassword" TextMode="Password" runat="server" /><br /><br />

            <asp:Button Text="Register" ID="btnRegister" runat="server" OnClick="btnRegister_Click" />
            <asp:Button Text="Go to Login"    ID="btnLogin"   runat="server" OnClick="btnGoLogin_Click" /><br /><br />
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />
        </div>
    </form>
</body>
</html>
