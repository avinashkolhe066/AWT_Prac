<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="IdealWeightApp.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Ideal Weight Input</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label Text="Name" runat="server" />
            <asp:TextBox ID="txtName" runat="server" />
            <asp:RequiredFieldValidator ControlToValidate="txtName" ErrorMessage="Name required" runat="server" ForeColor="Red" />
            <br /><br />
            <asp:Label Text="Age" runat="server" />
            <asp:TextBox ID="txtAge" runat="server" />
            <asp:RangeValidator ControlToValidate="txtAge" MinimumValue="1" MaximumValue="100" Type="Integer" ErrorMessage="Age must be 1–100" runat="server" ForeColor="Red" />
            <br /><br />
            <asp:Label Text="Height (cm)" runat="server" />
            <asp:TextBox ID="txtHeight" runat="server" />
            <asp:RangeValidator ControlToValidate="txtHeight" MinimumValue="150" MaximumValue="190" Type="Integer" ErrorMessage="Height must be 150–190 cm" runat="server" ForeColor="Red" />
            <br /><br />
            <asp:Label Text="Email" runat="server" />
            <asp:TextBox ID="txtEmail" runat="server" />
            <asp:RegularExpressionValidator ControlToValidate="txtEmail" ValidationExpression="\w+@\w+\.\w+" ErrorMessage="Invalid Email" runat="server" ForeColor="Red" />
            <br /><br />
            <asp:Label Text="Gender" runat="server" />
            <asp:RadioButtonList ID="rblGender" runat="server">
                <asp:ListItem>Male</asp:ListItem>
                <asp:ListItem>Female</asp:ListItem>
            </asp:RadioButtonList>
            <asp:RequiredFieldValidator ControlToValidate="rblGender" ErrorMessage="Select Gender" runat="server" ForeColor="Red" />
            <br /><br />
            <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
        </div>
    </form>
</body>
</html>
