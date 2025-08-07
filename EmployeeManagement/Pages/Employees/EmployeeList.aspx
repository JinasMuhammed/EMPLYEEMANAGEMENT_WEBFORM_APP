<%@ Page Title="Employee List" Language="C#" AutoEventWireup="true" CodeBehind="EmployeeList.aspx.cs" Inherits="EmployeeManagement.Pages.Employees.EmployeeList" MasterPageFile="~/MasterPages/Site.master" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid mt-4">
        <h2>Filter</h2>

        <asp:Panel ID="pnlSearch" runat="server" CssClass="card card-body bg-light border rounded shadow-sm mb-4">
            <div class="row g-3">
                <div class="col-sm-6 col-md-3">
                    <asp:TextBox ID="txtEmployeeId" runat="server" CssClass="form-control" placeholder="Employee ID" />
                </div>
                  <div class="col-sm-6 col-md-3">
      <asp:TextBox ID="txtEmployeeName" runat="server" CssClass="form-control" placeholder="Employee Name" />
  </div>

                <div class="col-sm-6 col-md-3">
                    <asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged" />
                </div>
                <div class="col-sm-6 col-md-3">
                    <asp:DropDownList ID="ddlRegion" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged" />
                </div>
                <div class="col-sm-6 col-md-3">
                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-select" />
                </div>

                <div class="col-sm-6 col-md-3">
                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-select" />
                </div>
                <%--   <div class="col-sm-6 col-md-3">
          <asp:TextBox ID="txtPosition" runat="server" CssClass="form-control" placeholder="Position" />
        </div>--%>
               <div class="col-sm-6 col-md-3">
    <asp:TextBox ID="txtHireDateFrom" runat="server" CssClass="form-control" TextMode="Date" placeholder="Hire Date From" />
</div>
<div class="col-sm-6 col-md-3">
    <asp:TextBox ID="txtHireDateTo" runat="server" CssClass="form-control" TextMode="Date" placeholder="Hire Date To" />
</div>

                <%--        <div class="col-sm-6 col-md-3">
          <asp:TextBox ID="txtBirthDateFrom" runat="server" CssClass="form-control" TextMode="Date" placeholder="Birth Date From" />
        </div>
        <div class="col-sm-6 col-md-3">
          <asp:TextBox ID="txtBirthDateTo" runat="server" CssClass="form-control" TextMode="Date" placeholder="Birth Date To" />
        </div>--%>

                <div class="col-sm-6 col-md-3">
                    <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Select Gender" Value="" />
                        <asp:ListItem Text="Male" Value="Male" />
                        <asp:ListItem Text="Female" Value="Female" />
                    </asp:DropDownList>
                </div>

                <div class="col-sm-6 col-md-3">
                    <asp:DropDownList ID="ddlEmploymentType" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Select Employment Type" Value="" />
                        <asp:ListItem Text="Full-Time" Value="Full-Time" />
                        <asp:ListItem Text="Part-Time" Value="Part-Time" />
                        <asp:ListItem Text="Contract" Value="Contract" />
                    </asp:DropDownList>
                </div>

                <%--        <div class="col-sm-6 col-md-3">
          <asp:TextBox ID="txtJobLevel" runat="server" CssClass="form-control" placeholder="Job Level" />
        </div>--%>

     <%--           <div class="col-sm-6 col-md-3">
                    <asp:TextBox ID="txtEducationLevel" runat="server" CssClass="form-control" placeholder="Education Level" />
                </div>--%>

            <%--    <div class="col-sm-6 col-md-3">
                    <asp:TextBox ID="txtPostalCode" runat="server" CssClass="form-control" placeholder="Postal Code" />
                </div>--%>

                <div class="col-sm-6 col-md-3">
                    <asp:DropDownList ID="ddlIsActive" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Is Active?" Value="" />
                        <asp:ListItem Text="Yes" Value="1" />
                        <asp:ListItem Text="No" Value="0" />
                    </asp:DropDownList>
                </div>

                <div class="col-12 d-flex gap-2">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-success" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnClear_Click" />
                    <asp:Button ID="btnAddEmployee" runat="server" Text="Add Employee" CssClass="btn btn-primary ms-auto" OnClick="btnAddEmployee_Click" />
                </div>
            </div>
        </asp:Panel>

        <asp:Label ID="lblError" runat="server" ForeColor="Red" CssClass="mb-3 d-block" />
         <h2>Employee List</h2>

        <asp:GridView ID="gvEmployees" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped table-responsive"
            DataKeyNames="EmployeeId"
            AllowPaging="true"
            PageSize="10"
            OnPageIndexChanging="gvEmployees_PageIndexChanging"
            OnRowCommand="gvEmployees_RowCommand"
            OnRowDeleting="gvEmployees_RowDeleting">
            <Columns>
                <asp:BoundField DataField="EmployeeId" HeaderText="ID" ItemStyle-CssClass="text-center" />
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="PhoneNumber" HeaderText="Phone" />
                <asp:BoundField DataField="CountryName" HeaderText="Country" />
                <%--<asp:BoundField DataField="CityName" HeaderText="City" />--%>
                <asp:BoundField DataField="DepartmentName" HeaderText="Department" />
                <asp:BoundField DataField="HireDate" HeaderText="Hire Date" DataFormatString="{0:yyyy-MM-dd}" />
                <%--<asp:BoundField DataField="BirthDate" HeaderText="Birth Date" DataFormatString="{0:yyyy-MM-dd}" />--%>
                <asp:BoundField DataField="Gender" HeaderText="Gender" />
                <%--<asp:BoundField DataField="EmploymentType" HeaderText="Employment Type" />--%>
                <%--<asp:BoundField DataField="IsActive" HeaderText="Active" ItemStyle-CssClass="text-center" />--%>
                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-center">
                    <ItemTemplate>
                        <asp:HyperLink ID="lnkEdit" runat="server"
                            NavigateUrl='<%# "~/Pages/Employees/EditEmployee.aspx?ID=" + Eval("EmployeeId") %>'
                            CssClass="btn btn-sm btn-primary me-2">
              <i class="fa fa-edit"></i> Edit
                        </asp:HyperLink>
                        <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete"
                            CommandArgument='<%# Eval("EmployeeId") %>'
                            CssClass="btn btn-sm btn-danger"
                            OnClientClick="return confirm('Are you sure to delete this employee?');">
              <i class="fa fa-trash"></i> Delete
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
