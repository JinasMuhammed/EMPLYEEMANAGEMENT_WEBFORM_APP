using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.Security;

namespace EmployeeManagement.Pages.Auth
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();
            string hashedPassword = ComputeSha256Hash(password);

            string conStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("sp_ValidateUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", hashedPassword);

                SqlParameter outUserId = new SqlParameter("@UserId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter outRole = new SqlParameter("@RoleName", SqlDbType.NVarChar, 50) { Direction = ParameterDirection.Output };

                cmd.Parameters.Add(outUserId);
                cmd.Parameters.Add(outRole);

                con.Open();
                cmd.ExecuteNonQuery();

                if (outUserId.Value != DBNull.Value)
                {
                    int userId = Convert.ToInt32(outUserId.Value);
                    string role = outRole.Value.ToString();

                    Session["UserId"] = userId;
                    Session["Username"] = username;
                    Session["Role"] = role;

                    FormsAuthentication.SetAuthCookie(username, false);

                    // Role-based redirection
                    if (role == "Admin")
                        Response.Redirect("~/Pages/Dashboard.aspx");
                    else if (role == "Employee")
                        Response.Redirect("~/Pages/UserDashboard.aspx");
                    else
                        Response.Redirect("~/Pages/auth/Login.aspx");
                }
                else
                {
                    lblError.Text = "Invalid username or password.";
                }
            }
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
    }
}
