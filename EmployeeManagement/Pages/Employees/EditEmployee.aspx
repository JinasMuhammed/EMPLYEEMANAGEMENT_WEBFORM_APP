<%@ Page Language="C#" AutoEventWireup="True" CodeBehind="EditEmployee.aspx.cs" Inherits="EmployeeManagement.Pages.Employees.EditEmployee" MasterPageFile="~/MasterPages/Site.master" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="mb-4">Edit Employee</h2>

    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="alert alert-danger" />

    <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-success d-none"></asp:Label>

    <div class="row g-3">

        <!-- Name -->
        <div class="col-md-6">
            <asp:Label AssociatedControlID="txtName" runat="server" Text="Name" />
            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
                ErrorMessage="Name is required" CssClass="text-danger" Display="Dynamic" />
        </div>

        <!-- Email -->
        <div class="col-md-6">
            <asp:Label AssociatedControlID="txtEmail" runat="server" Text="Email" />
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                ErrorMessage="Email is required" CssClass="text-danger" Display="Dynamic" />
            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                ErrorMessage="Invalid email format" CssClass="text-danger"
                ValidationExpression="^[\w\.-]+@[\w\.-]+\.[a-zA-Z]{2,}$" Display="Dynamic" />
        </div>

        <!-- Phone Number -->
        <div class="col-md-4">
            <asp:Label AssociatedControlID="txtPhoneNumber" runat="server" Text="Phone Number" />
            <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="form-control" />
        </div>

        <!-- Country -->
        <div class="col-md-4">
            <asp:Label AssociatedControlID="ddlCountry" runat="server" Text="Country" />
            <asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged" />
            <asp:RequiredFieldValidator ID="rfvCountry" runat="server" ControlToValidate="ddlCountry" InitialValue=""
                ErrorMessage="Country is required" CssClass="text-danger" Display="Dynamic" />
        </div>

        <!-- Region -->
        <div class="col-md-4">
            <asp:Label AssociatedControlID="ddlRegion" runat="server" Text="Region" />
            <asp:DropDownList ID="ddlRegion" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged" />
            <asp:RequiredFieldValidator ID="rfvRegion" runat="server" ControlToValidate="ddlRegion" InitialValue=""
                ErrorMessage="Region is required" CssClass="text-danger" Display="Dynamic" />
        </div>

        <!-- City -->
        <div class="col-md-4">
            <asp:Label AssociatedControlID="ddlCity" runat="server" Text="City" />
            <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-select" />
            <asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="ddlCity" InitialValue=""
                ErrorMessage="City is required" CssClass="text-danger" Display="Dynamic" />
        </div>

        <!-- Department -->
        <div class="col-md-4">
            <asp:Label AssociatedControlID="ddlDepartment" runat="server" Text="Department" />
            <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-select" />
            <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="ddlDepartment" InitialValue=""
                ErrorMessage="Department is required" CssClass="text-danger" Display="Dynamic" />
        </div>

        <!-- Hire Date -->
        <div class="col-md-4">
            <asp:Label AssociatedControlID="txtHireDate" runat="server" Text="Hire Date" />
            <asp:TextBox ID="txtHireDate" runat="server" CssClass="form-control" TextMode="Date" />
            <asp:RequiredFieldValidator ID="rfvHireDate" runat="server" ControlToValidate="txtHireDate"
                ErrorMessage="Hire Date is required" CssClass="text-danger" Display="Dynamic" />
        </div>

        <!-- Birth Date -->
        <div class="col-md-4">
            <asp:Label AssociatedControlID="txtBirthDate" runat="server" Text="Birth Date" />
            <asp:TextBox ID="txtBirthDate" runat="server" CssClass="form-control" TextMode="Date" />
        </div>

        <!-- Gender -->
        <div class="col-md-4">
            <asp:Label AssociatedControlID="ddlGender" runat="server" Text="Gender" />
            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                <asp:ListItem Text="Select Gender" Value="" />
                <asp:ListItem Text="Male" Value="Male" />
                <asp:ListItem Text="Female" Value="Female" />
                <asp:ListItem Text="Other" Value="Other" />
            </asp:DropDownList>
        </div>

        <!-- Employment Type -->
        <div class="col-md-4">
            <asp:Label AssociatedControlID="ddlEmploymentType" runat="server" Text="Employment Type" />
            <asp:DropDownList ID="ddlEmploymentType" runat="server" CssClass="form-select">
                <asp:ListItem Text="Select Employment Type" Value="" />
                <asp:ListItem Text="Full-Time" Value="Full-Time" />
                <asp:ListItem Text="Part-Time" Value="Part-Time" />
                <asp:ListItem Text="Contract" Value="Contract" />
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="rfvEmploymentType" runat="server" ControlToValidate="ddlEmploymentType" InitialValue=""
                ErrorMessage="Employment Type is required" CssClass="text-danger" Display="Dynamic" />
        </div>

        <!-- Address -->
        <div class="col-md-12">
            <asp:Label AssociatedControlID="txtAddress" runat="server" Text="Address" />
            <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
        </div>

        <!-- Buttons -->
        <div class="col-12">
            <asp:Button ID="btnSave" runat="server" Text="Update" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <asp:HyperLink NavigateUrl="~/Pages/Employees/EmployeeList.aspx" CssClass="btn btn-secondary ms-2" runat="server">Cancel</asp:HyperLink>
        </div>
    </div>
</asp:Content>
