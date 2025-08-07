using System;
namespace EmployeeManagement.Controls
{
    public partial class RightSidebar : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblUser.Text = Session["Username"]?.ToString() ?? "Guest";
            lblRole.Text = Session["UserRole"]?.ToString() ?? "";
        }
    }
}
