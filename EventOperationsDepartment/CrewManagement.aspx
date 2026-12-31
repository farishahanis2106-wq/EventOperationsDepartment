<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CrewManagement.aspx.cs" Inherits="EventOperationsDepartment.CrewManagement" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Crew Management</title>

    <link href="styles.css" rel="stylesheet" />
</head>

<body>
<form id="form1" runat="server">

    <div class="crewContainer">

        <h1>Crew Management</h1>
        <p>View and manage registered event crew members.</p>

        <div class="navbar">

            <asp:TextBox ID="txtSearch"
                runat="server"
                placeholder="Search crew name or ID..." />

            <asp:Button ID="btnSearch"
                runat="server"
                Text="Search"
                OnClick="btnSearch_Click" />

            <asp:Button ID="btnViewAll"
                runat="server"
                Text="View All"
                OnClick="btnViewAll_Click" />

            <asp:Button ID="btnAdd"
                runat="server"
                Text="+ Add New Crew"
                OnClick="btnAdd_Click" />

        </div>

        <asp:GridView ID="gvCrew"
            runat="server"
            AutoGenerateColumns="False"
            DataKeyNames="CrewID"
            CssClass="crewTable"
            OnRowEditing="gvCrew_editRow"
            OnRowCancelingEdit="gvCrew_cancelEdit"
            OnRowUpdating="gvCrew_updateRow"
            OnRowDeleting="gvCrew_deleteRow" >

            <Columns>

                <asp:BoundField DataField="CrewID"
                    HeaderText="Crew ID"
                    ReadOnly="True" />

                <asp:BoundField DataField="crewName"
                    HeaderText="Full Name" />

                <asp:BoundField DataField="crewEmail"
                    HeaderText="Email" />

                <asp:BoundField DataField="crewPhoneNum"
                    HeaderText="Phone Number" />

                <asp:BoundField DataField="crewGender"
                    HeaderText="Gender" />

                <asp:BoundField DataField="crewPosition"
                    HeaderText="Position" />

                <asp:CommandField ShowEditButton="True"
                    ShowDeleteButton="True"
                    HeaderText="Actions" />

            </Columns>

        </asp:GridView>

    </div>

</form>
</body>
</html>
