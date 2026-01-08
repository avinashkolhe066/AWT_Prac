<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Image_Slider_using_AJAX.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Image Slider using AJAX</title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager runat="server" ID="ScriptManager1" />
        <asp:UpdatePanel runat="server" ID="UpdatePanel1">
            <ContentTemplate>
                <asp:Image ID="Image1" runat="server" Width="300px" Height="200px" />
                <asp:Timer ID="Timer1" runat="server" Interval="2000" OnTick="Timer1_Tick" />
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
