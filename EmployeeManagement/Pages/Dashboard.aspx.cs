using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace EmployeeManagement.Pages
{
    public partial class Dashboard : Page
    {
        private string conStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected int TotalEmployees = 0;
        protected int TotalDepartments = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboardStats();
              
            }
        }

        private void LoadDashboardStats()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Employees", con);
                TotalEmployees = (int)cmd1.ExecuteScalar();

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(DISTINCT DepartmentID) FROM Employees", con);
                TotalDepartments = (int)cmd2.ExecuteScalar();
            }
        }

   

      
    }
}
