using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI;

namespace EmployeeManagement.Pages.Users
{
    public partial class AddUser : Page
    {
        private readonly string conStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployees();
                LoadRoles();
            }
        }

        private void LoadEmployees()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetEmployeestoUsers", con)) // Your SP to get employees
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
        }

        private void LoadRoles()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetRoles", con)) // Your SP to get roles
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
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (var b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string passwordHash = HashPassword(txtPassword.Text.Trim());
            int employeeId = Convert.ToInt32(ddlEmployee.SelectedValue);
            int roleId = Convert.ToInt32(ddlRole.SelectedValue);
            bool isActive = chkIsActive.Checked;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_CreateUserWithEmployeeRole", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                    cmd.Parameters.AddWithValue("@RoleId", roleId);
                    cmd.Parameters.AddWithValue("@IsActive", isActive);

                    con.Open();
                    try
                    {
                        cmd.ExecuteNonQuery();
                        lblMessage.CssClass = "alert alert-success";
                        lblMessage.Text = "User created successfully!";
                        ClearForm();
                        Response.Redirect("~/Pages/Users/UserList.aspx");
                    }
                    catch (SqlException ex)
                    {
                        lblMessage.CssClass = "alert alert-danger";
                        if (ex.Number == 2627) 
                            lblMessage.Text = "Username already exists.";
                        else
                            lblMessage.Text = "Error: " + ex.Message;
                    }
                }
            }
        }

        private void ClearForm()
        {
            txtUsername.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            ddlEmployee.SelectedIndex = 0;
            ddlRole.SelectedIndex = 0;
            chkIsActive.Checked = true;
        }
    }
}
