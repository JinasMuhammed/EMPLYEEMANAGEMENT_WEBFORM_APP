using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeManagement.Pages
{
    public partial class UserDashboard : System.Web.UI.Page
    {
        private string conStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserId"] == null)
                {
                    Response.Redirect("~/Pages/Auth/Login.aspx");
                    return;
                }

                int userId = Convert.ToInt32(Session["UserId"]);
                LoadEmployeeProfile(userId);
            }
        }

        private void LoadEmployeeProfile(int userId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetEmployeeProfile", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblName.InnerText = reader["Name"].ToString();
                            lblEmail.InnerText = reader["Email"].ToString();
                            lblPhone.InnerText = reader["PhoneNumber"].ToString();

                            // Location string example: City, Region, Country
                            string location = $"{reader["CityName"]}, {reader["RegionName"]}, {reader["CountryName"]}";
                            lblLocation.InnerText = location;

                            lblDepartment.InnerText = reader["DepartmentName"].ToString();
                            lblPosition.InnerText = reader["Position"].ToString();

                            // Dates - format nicely
                            lblHireDate.InnerText = FormatDate(reader["HireDate"]);
                            //lblBirthDate.InnerText = FormatDate(reader["BirthDate"]);
                            lblTerminationDate.InnerText = FormatDate(reader["TerminationDate"]);

                            lblGender.InnerText = reader["Gender"].ToString();
                            lblEmploymentType.InnerText = reader["EmploymentType"].ToString();
                            //lblJobLevel.InnerText = reader["JobLevel"].ToString();
                            lblEducationLevel.InnerText = reader["EducationLevel"].ToString();
                            lblPerformanceScore.InnerText = reader["PerformanceScore"].ToString();
                            lblAddress.InnerText = reader["Address"].ToString();

                            string photoUrl = reader["PhotoUrl"]?.ToString();
                            imgProfile.ImageUrl = !string.IsNullOrEmpty(photoUrl) ? photoUrl : "~/Images/default-profile.png";
                        }
                        else
                        {
                            Response.Write("<div class='alert alert-warning'>Employee profile not found.</div>");
                        }
                    }
                }
            }
        }

        private string FormatDate(object dateObj)
        {
            if (dateObj == DBNull.Value) return "-";
            DateTime date = Convert.ToDateTime(dateObj);
            return date.ToString("MMMM dd, yyyy");
        }
    }
}
