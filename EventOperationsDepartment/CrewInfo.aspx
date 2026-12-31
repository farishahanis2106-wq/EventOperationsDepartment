
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CrewInfo.aspx.cs" Inherits="EventOperationsDepartment.CrewInfo" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Crew Information</title>
    <link href="styles.css" rel="stylesheet" />
</head>

<body>
    <form id="form1" runat="server">

        <div class="crewContainer">

            <h1>Crew Information</h1>
            <p>Enter the details of a new crew member.</p>

            <div class="crewForm">

                <label>Full Name</label>
                <asp:TextBox ID="txtName" runat="server"
                    placeholder="Enter full name" />

                <label>Email Address</label>
                <asp:TextBox ID="txtEmail" runat="server"
                    TextMode="Email"
                    placeholder="Enter email address" />

                <label>Phone Number</label>
                <asp:TextBox ID="txtPhone" runat="server"
                    placeholder="Enter phone number" />

                <label>Gender</label>
                <asp:RadioButtonList ID="rblGender" runat="server"
                    RepeatDirection="Horizontal">
                    <asp:ListItem Text="Male" Value="Male" />
                    <asp:ListItem Text="Female" Value="Female" />
                </asp:RadioButtonList>

                <label>Position</label>
                <asp:DropDownList ID="ddlPosition" runat="server">
                    <asp:ListItem Text="-- Select Position --" Value="" />
                    <asp:ListItem Text="Event Coordinator" Value="Event Coordinator" />
                    <asp:ListItem Text="Registration Crew" Value="Registration Crew" />
                    <asp:ListItem Text="Technical Crew" Value="Technical Crew" />
                    <asp:ListItem Text="Logistics Crew" Value="Logistics Crew" />
                    <asp:ListItem Text="Security Crew" Value="Security Crew" />
                    <asp:ListItem Text="Protocol Crew" Value="Protocol Crew" />
                    <asp:ListItem Text="Multimedia Crew" Value="Mulitimedia Crew" />
                    <asp:ListItem Text="Publicity Crew" Value="Publicity Crew" />
                </asp:DropDownList>

                <br /><br />

                <asp:Button ID="btnSave" runat="server"
                    Text="Save Crew"
                    OnClick="btnSave_Click" />

                <asp:Button ID="btnCancel" runat="server"
                    Text="Cancel"
                    OnClick="btnCancel_Click"
                    CausesValidation="False" />

            </div>

        </div>

    </form>
</body>
</html>
