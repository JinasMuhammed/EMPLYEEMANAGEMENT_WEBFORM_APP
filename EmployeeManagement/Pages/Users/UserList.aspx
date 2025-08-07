<%@ Page Title="User List" Language="C#" AutoEventWireup="true" CodeBehind="UserList.aspx.cs" Inherits="EmployeeManagement.Pages.Users.UserList" MasterPageFile="~/MasterPages/Site.master" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
  <div class="container-fluid mt-4">
    <h2>User List</h2>

    <div class="mb-3 text-end">
      <asp:Button ID="btnAddUser" runat="server" Text="Add User" CssClass="btn btn-primary" OnClick="btnAddUser_Click" />
    </div>

    <asp:Label ID="lblError" runat="server" ForeColor="Red" CssClass="mb-3 d-block" />

    <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped table-responsive"
      DataKeyNames="UserId"
      AllowPaging="true"
      PageSize="10"
      OnPageIndexChanging="gvUsers_PageIndexChanging"
      OnRowDeleting="gvUsers_RowDeleting">
      <Columns>
        <asp:BoundField DataField="UserId" HeaderText="ID" ItemStyle-CssClass="text-center" />
        <asp:BoundField DataField="Username" HeaderText="Username" />
        <asp:BoundField DataField="Email" HeaderText="Email" />
        <asp:CheckBoxField DataField="IsActive" HeaderText="Active" ReadOnly="true" ItemStyle-CssClass="text-center" />
        <asp:BoundField DataField="RoleName" HeaderText="Role" />

        <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-center">
          <ItemTemplate>
            <asp:HyperLink ID="lnkEdit" runat="server"
              NavigateUrl='<%# "~/Pages/Users/EditUser.aspx?ID=" + Eval("UserId") %>'
              CssClass="btn btn-sm btn-primary me-2">
              <i class="fa fa-edit"></i> Edit
            </asp:HyperLink>

            <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete"
              CommandArgument='<%# Eval("UserId") %>'
              CssClass="btn btn-sm btn-danger"
              OnClientClick="return confirm('Are you sure you want to delete this user?');">
              <i class="fa fa-trash"></i> Delete
            </asp:LinkButton>
          </ItemTemplate>
        </asp:TemplateField>
      </Columns>
    </asp:GridView>
  </div>
</asp:Content>
