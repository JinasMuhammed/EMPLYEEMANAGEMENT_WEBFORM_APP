using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeManagement.Pages.Employees
{
    public partial class AddEmployee : Page
    {
        private readonly string conStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCountries();
                LoadDepartments();
                string today = DateTime.Today.ToString("yyyy-MM-dd");
                txtHireDate.Attributes["max"] = today;
                txtBirthDate.Attributes["max"] = today;

            }
        }

        private void LoadCountries()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("sp_GetCountries", con))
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

        private void LoadRegions(int countryId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("sp_GetRegionsByCountry", con))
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

        private void LoadCities(int regionId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("sp_GetCitiesByRegion", con))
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

        private void LoadDepartments()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("sp_GetDepartments", con))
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
            ddlRegion.Items.Clear();
            ddlCity.Items.Clear();

            if (int.TryParse(ddlCountry.SelectedValue, out int countryId))
                LoadRegions(countryId);

            ddlCity.Items.Insert(0, new ListItem("-- Select City --", ""));
        }

        protected void ddlRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlCity.Items.Clear();

            if (int.TryParse(ddlRegion.SelectedValue, out int regionId))
                LoadCities(regionId);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Page.Validate();  // Ensure all validations run

            if (!Page.IsValid)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("sp_AddEmployee", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@PhoneNumber", string.IsNullOrWhiteSpace(txtPhoneNumber.Text) ? (object)DBNull.Value : txtPhoneNumber.Text.Trim());

                    cmd.Parameters.AddWithValue("@CountryId", TryParseOrNull(ddlCountry.SelectedValue));
                    cmd.Parameters.AddWithValue("@RegionId", TryParseOrNull(ddlRegion.SelectedValue));
                    cmd.Parameters.AddWithValue("@CityId", TryParseOrNull(ddlCity.SelectedValue));
                    cmd.Parameters.AddWithValue("@DepartmentId", TryParseOrNull(ddlDepartment.SelectedValue));

                    cmd.Parameters.AddWithValue("@HireDate", DateTime.Parse(txtHireDate.Text));
                    cmd.Parameters.AddWithValue("@BirthDate", NullableDate(txtBirthDate.Text));
                    cmd.Parameters.AddWithValue("@Gender", NullableString(ddlGender.SelectedValue));
                    cmd.Parameters.AddWithValue("@EmploymentType", ddlEmploymentType.SelectedValue);

                    cmd.Parameters.AddWithValue("@Address", NullableString(txtAddress.Text));
                    cmd.Parameters.AddWithValue("@PhotoUrl", DBNull.Value); // Placeholder
                    cmd.Parameters.AddWithValue("@IsActive", true);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMessage.Text = "Employee added successfully!";
                lblMessage.CssClass = "text-success";
                ClearForm();
                Response.Redirect("~/Pages/Employees/EmployeeList.aspx");
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        protected void cvHireAndBirthDate_ServerValidate(object source, ServerValidateEventArgs args)
        {
            DateTime today = DateTime.UtcNow.Date;
            bool isValid = true;

            if (DateTime.TryParse(txtHireDate.Text, out DateTime hireDate))
            {
                if (hireDate > today)
                    isValid = false;
            }

            if (!string.IsNullOrWhiteSpace(txtBirthDate.Text) && DateTime.TryParse(txtBirthDate.Text, out DateTime birthDate))
            {
                if (birthDate > today)
                    isValid = false;
            }

            args.IsValid = isValid;
        }

        private object TryParseOrNull(string value) =>
            int.TryParse(value, out int result) ? (object)result : DBNull.Value;

        private object NullableDate(string value) =>
            DateTime.TryParse(value, out DateTime date) ? (object)date : DBNull.Value;

        private object NullableString(string value) =>
            string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();

        private void ClearForm()
        {
            txtName.Text = "";
            txtEmail.Text = "";
            txtPhoneNumber.Text = "";
            ddlCountry.SelectedIndex = 0;
            ddlRegion.Items.Clear();
            ddlCity.Items.Clear();
            ddlDepartment.SelectedIndex = 0;
            txtHireDate.Text = "";
            txtBirthDate.Text = "";
            ddlGender.SelectedIndex = 0;
            ddlEmploymentType.SelectedIndex = 0;
            txtAddress.Text = "";
        }
    }
}
