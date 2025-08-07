using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace EmployeeManagement.Pages.Users
{
    public partial class EditUser : Page
    {
        private readonly string conStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindEmployees();
                BindRoles();

                if (int.TryParse(Request.QueryString["ID"], out int userId))
                {
                    LoadUserDetails(userId);
                }
                else
                {
                    Response.Redirect("UserList.aspx");
                }
            }
        }

        private void BindEmployees()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("sp_GetEmployeestoUsers", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                ddlEmployee.DataSource = cmd.ExecuteReader();
                ddlEmployee.DataTextField = "Name";
                ddlEmployee.DataValueField = "EmployeeId";
                ddlEmployee.DataBind();
                ddlEmployee.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Employee --", ""));
            }
        }

        private void BindRoles()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("sp_GetRoles", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                ddlRole.DataSource = cmd.ExecuteReader();
                ddlRole.DataTextField = "RoleName";
                ddlRole.DataValueField = "RoleId";
                ddlRole.DataBind();
                ddlRole.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Role --", ""));
            }
        }

        private void LoadUserDetails(int userId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("sp_GetUserById", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtUsername.Text = reader["Username"].ToString();
                        txtEmail.Text = reader["Email"].ToString();

                        string employeeId = reader["EmployeeId"]?.ToString();
                        if (!string.IsNullOrEmpty(employeeId))
                            ddlEmployee.SelectedValue = employeeId;

                        string roleId = reader["RoleId"]?.ToString();
                        if (!string.IsNullOrEmpty(roleId))
                            ddlRole.SelectedValue = roleId;

                        chkIsActive.Checked = Convert.ToBoolean(reader["IsActive"]);
                    }
                    else
                    {
                        // If no user found, redirect back
                        Response.Redirect("UserList.aspx");
                    }
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            if (!int.TryParse(Request.QueryString["ID"], out int userId))
            {
                Response.Redirect("UserList.aspx");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("sp_UpdateUser", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@EmployeeId", string.IsNullOrEmpty(ddlEmployee.SelectedValue) ? (object)DBNull.Value : ddlEmployee.SelectedValue);
                    cmd.Parameters.AddWithValue("@RoleId", string.IsNullOrEmpty(ddlRole.SelectedValue) ? (object)DBNull.Value : ddlRole.SelectedValue);
                    cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    lblMessage.Text = "User updated successfully!";
                    lblMessage.CssClass = "alert alert-success";
                    lblMessage.Visible = true;
                    Response.Redirect("~/Pages/Users/UserList.aspx");
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
            }
        }
    }
}
