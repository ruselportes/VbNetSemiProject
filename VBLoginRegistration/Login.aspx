<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="Login.aspx.vb" Inherits="VBLoginRegistration.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Login</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="width:300px;margin:auto;">
            <h2>Login</h2>
            <asp:Label Text="Username:" runat="server" /><br />
            <asp:TextBox ID="txtUsername" runat="server" /><br />

            <asp:Label Text="Password:" runat="server" /><br />
            <asp:TextBox ID="txtPassword" TextMode="Password" runat="server" /><br /><br />

            <asp:Button Text="Login" ID="btnLogin" runat="server" OnClick="btnLogin_Click" />
           
         

            <asp:Button Text="Go to Registration" ID="btnRegistration" runat="server" OnClick="btnRegistration_Click" /><br /><br />
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />
        </div>
    </form>
</body>
</html>
