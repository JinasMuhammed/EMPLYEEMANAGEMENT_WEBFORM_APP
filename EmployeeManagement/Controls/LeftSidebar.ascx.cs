using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeManagement.Controls
{
    public partial class LeftSidebar : UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string role = Session["Role"]?.ToString();
            string path = Request.Url.AbsolutePath.ToLowerInvariant();

            if (string.IsNullOrEmpty(role))
            {
                Response.Redirect("~/Pages/Auth/Login.aspx");
                return;
            }

            // Hide all links initially
            hlDashboard.Visible = false;
            hlEmployees.Visible = false;
            hlUsers.Visible = false;
            hlUsersDashboard.Visible = false;

            // Show links based on role
            switch (role)
            {
                case "Admin":
                    hlDashboard.Visible = true;
                    hlEmployees.Visible = true;
                    hlUsers.Visible = true;
                    break;

                case "Employee":
                    hlUsersDashboard.Visible = true;
                    break;

                case "HR":
                    hlDashboard.Visible = true; // Customize per your needs
                    break;

                default:
                    break;
            }

            // Highlight active link
            if (path.EndsWith("/dashboard.aspx")) ActivateLink(hlDashboard);
            else if (path.Contains("/employees/employeelist.aspx")) ActivateLink(hlEmployees);
            else if (path.Contains("/users/userlist.aspx")) ActivateLink(hlUsers);
            else if (path.Contains("/Pages/userdashboard.aspx")) ActivateLink(hlUsersDashboard);
        }

        private void ActivateLink(HyperLink link)
        {
            if (link != null)
            {
                if (!link.CssClass.Contains("active"))
                    link.CssClass += " active fw-bold text-primary";
            }
        }
    }
}
