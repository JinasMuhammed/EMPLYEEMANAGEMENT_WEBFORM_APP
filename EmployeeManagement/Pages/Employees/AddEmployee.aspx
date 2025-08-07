<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddEmployee.aspx.cs" Inherits="EmployeeManagement.Pages.Employees.AddEmployee" MasterPageFile="~/MasterPages/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <h2 class="mb-4">Add New Employee</h2>

  <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="alert alert-danger" />

  <asp:Label ID="lblMessage" runat="server" CssClass="alert d-none"></asp:Label>

  <div class="row g-3">
    <div class="col-md-6">
      <asp:Label AssociatedControlID="txtName" runat="server" Text="Name" CssClass="form-label" />
      <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
      <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" ErrorMessage="Name is required" CssClass="text-danger" Display="Dynamic" />
    </div>

    <div class="col-md-6">
      <asp:Label AssociatedControlID="txtEmail" runat="server" Text="Email" CssClass="form-label" />
      <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
      <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email is required" CssClass="text-danger" Display="Dynamic" />
      <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ValidationExpression="^[\w\.-]+@[\w\.-]+\.[a-zA-Z]{2,}$" ErrorMessage="Invalid email format" CssClass="text-danger" Display="Dynamic" />
    </div>

    <div class="col-md-6">
      <asp:Label AssociatedControlID="txtPhoneNumber" runat="server" Text="Phone Number" CssClass="form-label" />
      <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="form-control" />
        <asp:RegularExpressionValidator 
    ID="revPhoneNumber" 
    runat="server" 
    ControlToValidate="txtPhoneNumber" 
    ValidationExpression="^$|^(\+971|971|0)?5[0-9]{7}$" 
    ErrorMessage="Invalid UAE phone number" 
    CssClass="text-danger" 
    Display="Dynamic" 
    EnableClientScript="true" />

    </div>

    <div class="col-md-6">
      <asp:Label AssociatedControlID="ddlCountry" runat="server" Text="Country" CssClass="form-label" />
      <asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged" />
      <asp:RequiredFieldValidator ID="rfvCountry" runat="server" ControlToValidate="ddlCountry" InitialValue="" ErrorMessage="Country is required" CssClass="text-danger" Display="Dynamic" />
    </div>

    <div class="col-md-6">
      <asp:Label AssociatedControlID="ddlRegion" runat="server" Text="Region" CssClass="form-label" />
      <asp:DropDownList ID="ddlRegion" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged" />
      <asp:RequiredFieldValidator ID="rfvRegion" runat="server" ControlToValidate="ddlRegion" InitialValue="" ErrorMessage="Region is required" CssClass="text-danger" Display="Dynamic" />
    </div>

    <div class="col-md-6">
      <asp:Label AssociatedControlID="ddlCity" runat="server" Text="City" CssClass="form-label" />
      <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-select" />
      <asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="ddlCity" InitialValue="" ErrorMessage="City is required" CssClass="text-danger" Display="Dynamic" />
    </div>

    <div class="col-md-6">
      <asp:Label AssociatedControlID="ddlDepartment" runat="server" Text="Department" CssClass="form-label" />
      <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-select" />
      <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="ddlDepartment" InitialValue="" ErrorMessage="Department is required" CssClass="text-danger" Display="Dynamic" />
    </div>

    <div class="col-md-6">
      <asp:Label AssociatedControlID="txtHireDate" runat="server" Text="Hire Date" CssClass="form-label" />
      <asp:TextBox ID="txtHireDate" runat="server" CssClass="form-control" TextMode="Date" />
      <asp:RequiredFieldValidator ID="rfvHireDate" runat="server" ControlToValidate="txtHireDate" ErrorMessage="Hire Date is required" CssClass="text-danger" Display="Dynamic" />
    </div>

    <div class="col-md-6">
      <asp:Label AssociatedControlID="txtBirthDate" runat="server" Text="Birth Date" CssClass="form-label" />
      <asp:TextBox ID="txtBirthDate" runat="server" CssClass="form-control" TextMode="Date" />
    </div>

    <!-- CustomValidator for date validation -->
    <asp:CustomValidator 
        ID="cvHireAndBirthDate" 
        runat="server" 
        ControlToValidate="txtHireDate"
        ErrorMessage="Hire Date and Birth Date cannot be in the future." 
        Display="Dynamic" 
        CssClass="text-danger"
        ClientValidationFunction="validateFutureDates"
        OnServerValidate="cvHireAndBirthDate_ServerValidate" />

    <div class="col-md-6">
      <asp:Label AssociatedControlID="ddlGender" runat="server" Text="Gender" CssClass="form-label" />
      <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
        <asp:ListItem Text="Select Gender" Value="" />
        <asp:ListItem Text="Male" Value="Male" />
        <asp:ListItem Text="Female" Value="Female" />
        <asp:ListItem Text="Other" Value="Other" />
      </asp:DropDownList>
    </div>

    <div class="col-md-6">
      <asp:Label AssociatedControlID="ddlEmploymentType" runat="server" Text="Employment Type" CssClass="form-label" />
      <asp:DropDownList ID="ddlEmploymentType" runat="server" CssClass="form-select">
        <asp:ListItem Text="Select Employment Type" Value="" />
        <asp:ListItem Text="Full-Time" Value="Full-Time" />
        <asp:ListItem Text="Part-Time" Value="Part-Time" />
        <asp:ListItem Text="Contract" Value="Contract" />
      </asp:DropDownList>
      <asp:RequiredFieldValidator ID="rfvEmploymentType" runat="server" ControlToValidate="ddlEmploymentType" InitialValue="" ErrorMessage="Employment Type is required" CssClass="text-danger" Display="Dynamic" />
    </div>

    <div class="col-md-12">
      <asp:Label AssociatedControlID="txtAddress" runat="server" Text="Address" CssClass="form-label" />
      <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
    </div>

    <div class="col-12 mt-3">
      <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnSave_Click" />
      <asp:HyperLink NavigateUrl="~/Pages/Employees/EmployeeList.aspx" CssClass="btn btn-secondary ms-2">Cancel</asp:HyperLink>
    </div>
  </div>

  <!-- Client-side validation script -->
  <script type="text/javascript">
      function validateFutureDates(sender, args) {
          const today = new Date();
          today.setHours(0, 0, 0, 0);

          const hireDateStr = document.getElementById('<%= txtHireDate.ClientID %>').value;
        const birthDateStr = document.getElementById('<%= txtBirthDate.ClientID %>').value;

          let isValid = true;

          if (hireDateStr) {
              const hireDate = new Date(hireDateStr);
              if (hireDate > today) isValid = false;
          }

          if (birthDateStr) {
              const birthDate = new Date(birthDateStr);
              if (birthDate > today) isValid = false;
          }

          args.IsValid = isValid;
      }
  </script>
</asp:Content>
