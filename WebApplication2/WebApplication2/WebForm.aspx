<%@ Page Language="C#" AutoEventWireup="true" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Font Effects Demo</title>
    <style>
        .controls { margin-bottom: 20px; }
        .checkbox-label { font-size: 1.5em; margin-right: 30px; }
        #outputText { margin-top: 20px; }
    </style>
    <script>
        function updateTextStyle() {
            var fontName = document.getElementById('ddlFont').value;
            var fontSize = document.getElementById('ddlSize').value;
            var isBold = document.getElementById('chkBold').checked;
            var isItalic = document.getElementById('chkItalic').checked;
            var isUnderline = document.getElementById('chkUnderline').checked;

            var output = document.getElementById('outputText');
            output.style.fontFamily = fontName;
            output.style.fontSize = fontSize + "px";
            output.style.fontWeight = isBold ? "bold" : "normal";
            output.style.fontStyle = isItalic ? "italic" : "normal";
            output.style.textDecoration = isUnderline ? "underline" : "none";
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="controls">
            <label for="ddlFont">Select Font :</label>
            <select id="ddlFont" onchange="updateTextStyle()">
                <option value="Arial">Arial</option>
                <option value="Times New Roman">Times New Roman</option>
                <option value="Baskerville Old Face">Baskerville Old Face</option>
                <option value="Verdana">Verdana</option>
                <option value="Courier New">Courier New</option>
            </select>
            <br /><br />
            <label for="ddlSize">Select Size</label>
            <select id="ddlSize" onchange="updateTextStyle()">
                <option value="16">16</option>
                <option value="18">18</option>
                <option value="20">20</option>
                <option value="24">24</option>
                <option value="28">28</option>
            </select>
            <br /><br />
            <label class="checkbox-label">
                <input type="checkbox" id="chkBold" onclick="updateTextStyle()" /> <b>BOLD</b>
            </label>
            <label class="checkbox-label">
                <input type="checkbox" id="chkItalic" onclick="updateTextStyle()" /> <i>Italic</i>
            </label>
            <label class="checkbox-label">
                <input type="checkbox" id="chkUnderline" onclick="updateTextStyle()" /> <u>UnderLine</u>
            </label>
        </div>
        <div>
            <span id="outputText" style="font-family: 'Baskerville Old Face'; font-size: 20px; font-weight: bold; font-style: italic; text-decoration: underline;">
                Hello students, Welcome to MCA!
            </span>
        </div>
        <script>
            // Initialize style on page load
            window.onload = updateTextStyle;
        </script>
    </form>
</body>
</html>
