<%@ Page Language="C#" AutoEventWireup="True" CodeBehind="AddUser.aspx.cs" Inherits="EmployeeManagement.Pages.Users.AddUser" MasterPageFile="~/MasterPages/Site.master" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="mb-4">Add New User</h2>

    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="alert alert-danger" />

    <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-success d-none"></asp:Label>

    <div class="row g-3">

        <div class="col-md-6">
            <asp:Label AssociatedControlID="txtUsername" runat="server" Text="Username" />
            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername" 
                ErrorMessage="Username is required" CssClass="text-danger" Display="Dynamic" />
        </div>

        <div class="col-md-6">
            <asp:Label AssociatedControlID="txtEmail" runat="server" Text="Email" />
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" 
                ErrorMessage="Email is required" CssClass="text-danger" Display="Dynamic" />
            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" CssClass="text-danger"
                ErrorMessage="Invalid email format" ValidationExpression="^\w+@[a-zA-Z_]+?\.[a-zA-Z]{2,3}$" Display="Dynamic" />
        </div>

        <div class="col-md-6">
            <asp:Label AssociatedControlID="txtPassword" runat="server" Text="Password" />
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" 
                ErrorMessage="Password is required" CssClass="text-danger" Display="Dynamic" />
            <asp:RegularExpressionValidator ID="revPassword" runat="server" ControlToValidate="txtPassword" CssClass="text-danger"
                ErrorMessage="Password must be at least 6 characters" ValidationExpression=".{6,}" Display="Dynamic" />
        </div>

        <div class="col-md-6">
            <asp:Label AssociatedControlID="ddlEmployee" runat="server" Text="Employee" />
            <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-select" />
            <asp:RequiredFieldValidator ID="rfvEmployee" runat="server" ControlToValidate="ddlEmployee" InitialValue="" 
                ErrorMessage="Please select employee" CssClass="text-danger" Display="Dynamic" />
        </div>

        <div class="col-md-6">
            <asp:Label AssociatedControlID="ddlRole" runat="server" Text="Role" />
            <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select" />
            <asp:RequiredFieldValidator ID="rfvRole" runat="server" ControlToValidate="ddlRole" InitialValue="" 
                ErrorMessage="Please select role" CssClass="text-danger" Display="Dynamic" />
        </div>

        <div class="col-md-6 form-check">
            <asp:CheckBox ID="chkIsActive" runat="server" CssClass="form-check-input" Checked="true" />
            <asp:Label AssociatedControlID="chkIsActive" runat="server" CssClass="form-check-label">Is Active</asp:Label>
        </div>

        <div class="col-12">
            <asp:Button ID="btnSave" runat="server" Text="Create User" CssClass="btn btn-success" OnClick="btnSave_Click" />
            <asp:HyperLink NavigateUrl="UserList.aspx" CssClass="btn btn-secondary ms-2" runat="server">Cancel</asp:HyperLink>
        </div>

    </div>
</asp:Content>
