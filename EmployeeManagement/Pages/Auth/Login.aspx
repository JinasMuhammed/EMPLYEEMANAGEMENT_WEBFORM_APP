<%@ Page Language="C#" AutoEventWireup="True" CodeBehind="Login.aspx.cs" Inherits="EmployeeManagement.Pages.Auth.Login" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1" />
  <title>EMS Login</title>
  <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
  <link href="<%= ResolveUrl("~/Styles/site.css") %>" rel="stylesheet" />
</head>
<body class="bg-light d-flex align-items-center" style="height:100vh;">
  <form id="form1" runat="server" class="mx-auto bg-white rounded shadow p-4" style="max-width:400px; width:100%;">
    
    <h3 class="text-center mb-4">EMS Login</h3>
    <div class="mb-3">
      <asp:TextBox ID="txtUser" runat="server" CssClass="form-control" placeholder="Username" />
    </div>
    <div class="mb-4">
      <asp:TextBox ID="txtPass" runat="server" TextMode="Password" CssClass="form-control" placeholder="Password" />
    </div>
    <asp:Button ID="btnLogin" runat="server" Text="Sign In" CssClass="btn btn-success w-100 mb-3" OnClick="btnLogin_Click" />
    <div class="text-center">
        <asp:Label ID="lblError" runat="server" CssClass="text-danger mb-3" />
      <%--<a href="#" class="link-secondary">Forgot password?</a>--%>
    </div>
  </form>
  <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
