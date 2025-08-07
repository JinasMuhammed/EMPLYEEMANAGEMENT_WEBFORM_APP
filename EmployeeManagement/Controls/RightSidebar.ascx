<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="RightSidebar.ascx.cs" Inherits="EmployeeManagement.Controls.RightSidebar" %>
<div>
  <p><strong>User:</strong> <asp:Label runat="server" ID="lblUser" /></p>
  <p><strong>Role:</strong> <asp:Label runat="server" ID="lblRole" /></p>
  <asp:Button ID="btnLogout" runat="server" CssClass="btn btn-danger w-100" Text="Logout" PostBackUrl="~/Pages/Auth/Login.aspx?logout=1" />
</div>
