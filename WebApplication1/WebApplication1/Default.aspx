<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebApplication1._Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Color Label Demo</title>
    <style>
        body { font-family: Arial; margin: 40px; }
        .color-btn { width: 100px; height: 50px; font-size: 20px; margin-right: 10px; border: none; border-radius: 8px; cursor: pointer; }
        .btn-red { background: #e74c3c; color: #fff; }
        .btn-green { background: #218c5b; color: #fff; }
        .btn-blue { background: #1677ef; color: #fff; }
        .label-red { color: white; background-color: #ff0000; padding: 10px 40px; border-radius: 8px; font-size: 22px; display: inline-block; margin-top: 20px; }
        .label-green { color: white; background-color: #218c5b; padding: 10px 40px; border-radius: 8px; font-size: 22px; display: inline-block; margin-top: 20px; }
        .label-blue { color: white; background-color: #1677ef; padding: 10px 40px; border-radius: 8px; font-size: 22px; display: inline-block; margin-top: 20px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Button ID="btnRed" runat="server" Text="Red" OnClick="btnRed_Click" CssClass="color-btn btn-red" />
            <asp:Button ID="btnGreen" runat="server" Text="Green" OnClick="btnGreen_Click" CssClass="color-btn btn-green" />
            <asp:Button ID="btnBlue" runat="server" Text="Blue" OnClick="btnBlue_Click" CssClass="color-btn btn-blue" />
            <br />
            <asp:Label ID="lblColor" runat="server" Text="Color Label" CssClass="label-red" />
        </div>
    </form>
</body>
</html>
