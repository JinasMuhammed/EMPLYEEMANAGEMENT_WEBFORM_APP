<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LeftSidebar.ascx.cs" Inherits="EmployeeManagement.Controls.LeftSidebar" %>

<nav class="nav flex-column">
  <asp:HyperLink ID="hlDashboard" runat="server" NavigateUrl="~/Pages/Dashboard.aspx" CssClass="nav-link"  Text='<%$ Resources:Strings, Dashboard %>' /> 
  <asp:HyperLink ID="hlUsers" runat="server" NavigateUrl="~/Pages/Users/UserList.aspx" CssClass="nav-link" Text='<%$ Resources:Strings, Users %>' /> 
  <asp:HyperLink ID="hlEmployees" runat="server" NavigateUrl="~/Pages/Employees/EmployeeList.aspx" CssClass="nav-link" Text='<%$ Resources:Strings, Employees %>' /> 
  <asp:HyperLink ID="hlUsersDashboard" runat="server" NavigateUrl="~/Pages/UserDashboard.aspx" CssClass="nav-link" Text='<%$ Resources:Strings, Profile %>' /> 
</nav>