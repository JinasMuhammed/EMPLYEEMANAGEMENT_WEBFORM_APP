using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace EmployeeManagement.Pages.Employees
{
    public partial class EmployeeList : System.Web.UI.Page
    {
        private readonly string conStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCountries();
                LoadRegions();
                LoadCities();
                LoadDepartments();
                LoadEmployees();
                DateTime defaultFrom = new DateTime(DateTime.Now.Year, 1, 1); // Jan 1 of this year
                DateTime defaultTo = DateTime.Today;

                txtHireDateFrom.Text = defaultFrom.ToString("yyyy-MM-dd");
                txtHireDateTo.Text = defaultTo.ToString("yyyy-MM-dd");
            }
        }

        private void LoadCountries()
        {
            using (var con = new SqlConnection(conStr))
            using (var cmd = new SqlCommand("sp_GetCountries", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                ddlCountry.DataSource = cmd.ExecuteReader();
                ddlCountry.DataTextField = "Name";
                ddlCountry.DataValueField = "CountryId";
                ddlCountry.DataBind();
                ddlCountry.Items.Insert(0, new ListItem("-- Select Country --", ""));
            }
        }

        private void LoadRegions()
        {
            ddlRegion.Items.Clear();
            ddlRegion.Items.Insert(0, new ListItem("-- Select Region --", ""));
        }

        private void LoadCities()
        {
            ddlCity.Items.Clear();
            ddlCity.Items.Insert(0, new ListItem("-- Select City --", ""));
        }

        private void LoadDepartments()
        {
            using (var con = new SqlConnection(conStr))
            using (var cmd = new SqlCommand("sp_GetDepartments", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                ddlDepartment.DataSource = cmd.ExecuteReader();
                ddlDepartment.DataTextField = "DepartmentName";
                ddlDepartment.DataValueField = "DepartmentId";
                ddlDepartment.DataBind();
                ddlDepartment.Items.Insert(0, new ListItem("-- Select Department --", ""));
            }
        }

        protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(ddlCountry.SelectedValue, out int countryId))
            {
                LoadRegionsByCountry(countryId);
            }
            else
            {
                LoadRegions();
            }

            LoadCities();
        }

        private void LoadRegionsByCountry(int countryId)
        {
            using (var con = new SqlConnection(conStr))
            using (var cmd = new SqlCommand("sp_GetRegionsByCountry", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CountryId", countryId);
                con.Open();
                ddlRegion.DataSource = cmd.ExecuteReader();
                ddlRegion.DataTextField = "Name";
                ddlRegion.DataValueField = "RegionId";
                ddlRegion.DataBind();
                ddlRegion.Items.Insert(0, new ListItem("-- Select Region --", ""));
            }
        }

        protected void ddlRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(ddlRegion.SelectedValue, out int regionId))
            {
                LoadCitiesByRegion(regionId);
            }
            else
            {
                LoadCities();
            }
        }

        private void LoadCitiesByRegion(int regionId)
        {
            using (var con = new SqlConnection(conStr))
            using (var cmd = new SqlCommand("sp_GetCitiesByRegion", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RegionId", regionId);
                con.Open();
                ddlCity.DataSource = cmd.ExecuteReader();
                ddlCity.DataTextField = "Name";
                ddlCity.DataValueField = "CityId";
                ddlCity.DataBind();
                ddlCity.Items.Insert(0, new ListItem("-- Select City --", ""));
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvEmployees.PageIndex = 0; // Reset to first page on new search
            LoadEmployees();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtEmployeeId.Text = "";
            ddlCountry.SelectedIndex = 0;
            ddlRegion.Items.Clear();
            ddlRegion.Items.Insert(0, new ListItem("-- Select Region --", ""));
            ddlCity.Items.Clear();
            ddlCity.Items.Insert(0, new ListItem("-- Select City --", ""));
            ddlDepartment.SelectedIndex = 0;
            //txtPosition.Text = "";
            txtHireDateFrom.Text = "";
            txtHireDateTo.Text = "";
            //txtBirthDateFrom.Text = "";
            //txtBirthDateTo.Text = "";
            ddlGender.SelectedIndex = 0;
            ddlEmploymentType.SelectedIndex = 0;
            //txtJobLevel.Text = "";
            //txtEducationLevel.Text = "";
            //txtPostalCode.Text = "";
            ddlIsActive.SelectedIndex = 0;
            lblError.Text = "";
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                using (var con = new SqlConnection(conStr))
                using (var cmd = new SqlCommand("sp_GetEmployees", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters for filters; pass DBNull.Value if no filter
                    cmd.Parameters.AddWithValue("@EmployeeId", GetNullableInt(txtEmployeeId.Text));
                    cmd.Parameters.AddWithValue("@EmployeeName", GetNullableInt(txtEmployeeName.Text));
                    cmd.Parameters.AddWithValue("@CountryId", GetNullableInt(ddlCountry.SelectedValue));
                    cmd.Parameters.AddWithValue("@RegionId", GetNullableInt(ddlRegion.SelectedValue));
                    cmd.Parameters.AddWithValue("@CityId", GetNullableInt(ddlCity.SelectedValue));
                    cmd.Parameters.AddWithValue("@DepartmentId", GetNullableInt(ddlDepartment.SelectedValue));
                    //cmd.Parameters.AddWithValue("@Position", GetNullableString(txtPosition.Text));
                    cmd.Parameters.AddWithValue("@HireDateFrom", GetNullableDate(txtHireDateFrom.Text));
                    cmd.Parameters.AddWithValue("@HireDateTo", GetNullableDate(txtHireDateTo.Text));
                    //cmd.Parameters.AddWithValue("@BirthDateFrom", GetNullableDate(txtBirthDateFrom.Text));
                    //cmd.Parameters.AddWithValue("@BirthDateTo", GetNullableDate(txtBirthDateTo.Text));
                    cmd.Parameters.AddWithValue("@Gender", GetNullableString(ddlGender.SelectedValue));
                    cmd.Parameters.AddWithValue("@EmploymentType", GetNullableString(ddlEmploymentType.SelectedValue));
                    //cmd.Parameters.AddWithValue("@JobLevel", GetNullableString(txtJobLevel.Text));
                    //cmd.Parameters.AddWithValue("@EducationLevel", GetNullableString(txtEducationLevel.Text));
                    //cmd.Parameters.AddWithValue("@PostalCode", GetNullableString(txtPostalCode.Text));
                    cmd.Parameters.AddWithValue("@IsActive", GetNullableBool(ddlIsActive.SelectedValue));

                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        gvEmployees.DataSource = dt;
                        gvEmployees.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error loading employees: " + ex.Message;
            }
        }

        protected void gvEmployees_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvEmployees.PageIndex = e.NewPageIndex;
            LoadEmployees();
        }

        protected void gvEmployees_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int employeeId = Convert.ToInt32(e.CommandArgument);
                DeleteEmployee(employeeId);
            }
        }

        protected void gvEmployees_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // We handle delete inside RowCommand; suppress error here
            // This prevents the "event not handled" exception
            e.Cancel = true;
        }

        private void DeleteEmployee(int employeeId)
        {
            try
            {
                using (var con = new SqlConnection(conStr))
                using (var cmd = new SqlCommand("sp_DeleteEmployee", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                lblError.CssClass = "text-success";
                lblError.Text = $"Employee ID {employeeId} deleted successfully.";
                LoadEmployees();
            }
            catch (Exception ex)
            {
                lblError.CssClass = "text-danger";
                lblError.Text = "Error deleting employee: " + ex.Message;
            }
        }

        // Helpers for nullable parameters
        private object GetNullableInt(string value)
        {
            if (int.TryParse(value, out int result))
                return result;
            return DBNull.Value;
        }

        private object GetNullableDate(string value)
        {
            if (DateTime.TryParse(value, out DateTime dt))
                return dt;
            return DBNull.Value;
        }

        private object GetNullableString(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private object GetNullableBool(string value)
        {
            if (value == "1") return true;
            if (value == "0") return false;
            return DBNull.Value;
        }

        protected void btnAddEmployee_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Employees/AddEmployee.aspx");
        }
    }
}
