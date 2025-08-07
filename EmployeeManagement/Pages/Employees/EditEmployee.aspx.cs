using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeManagement.Pages.Employees
{
    public partial class EditEmployee : Page
    {
        private string conStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected int EmployeeId => int.TryParse(Request.QueryString["id"], out var id) ? id : 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCountries();
                LoadDepartments();
                if (EmployeeId > 0)
                {
                    LoadEmployeeData(EmployeeId);
                }
                else
                {
                    Response.Redirect("~/Pages/Employees/EmployeeList.aspx");
                }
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

        private void LoadRegions(int countryId)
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

        private void LoadCities(int regionId)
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

        private void LoadEmployeeData(int employeeId)
        {
            using (var con = new SqlConnection(conStr))
            using (var cmd = new SqlCommand("sp_GetEmployeeById", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtName.Text = reader["Name"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                        txtPhoneNumber.Text = reader["PhoneNumber"]?.ToString();

                        if (reader["CountryId"] != DBNull.Value)
                        {
                            ddlCountry.SelectedValue = reader["CountryId"].ToString();
                            LoadRegions(int.Parse(reader["CountryId"].ToString()));
                        }
                        if (reader["RegionId"] != DBNull.Value)
                        {
                            ddlRegion.SelectedValue = reader["RegionId"].ToString();
                            LoadCities(int.Parse(reader["RegionId"].ToString()));
                        }
                        if (reader["CityId"] != DBNull.Value)
                        {
                            ddlCity.SelectedValue = reader["CityId"].ToString();
                        }
                        if (reader["DepartmentId"] != DBNull.Value)
                        {
                            ddlDepartment.SelectedValue = reader["DepartmentId"].ToString();
                        }
                        txtHireDate.Text = reader["HireDate"] != DBNull.Value ? Convert.ToDateTime(reader["HireDate"]).ToString("yyyy-MM-dd") : "";
                        txtBirthDate.Text = reader["BirthDate"] != DBNull.Value ? Convert.ToDateTime(reader["BirthDate"]).ToString("yyyy-MM-dd") : "";
                        ddlGender.SelectedValue = reader["Gender"].ToString();
                        ddlEmploymentType.SelectedValue = reader["EmploymentType"].ToString();
                        txtAddress.Text = reader["Address"]?.ToString();
                    }
                }
            }
        }

        protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlRegion.Items.Clear();
            ddlCity.Items.Clear();

            if (int.TryParse(ddlCountry.SelectedValue, out int countryId))
            {
                LoadRegions(countryId);
            }

            ddlCity.Items.Insert(0, new ListItem("-- Select City --", ""));
        }

        protected void ddlRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlCity.Items.Clear();

            if (int.TryParse(ddlRegion.SelectedValue, out int regionId))
            {
                LoadCities(regionId);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            try
            {
                using (var con = new SqlConnection(conStr))
                using (var cmd = new SqlCommand("sp_UpdateEmployee", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@PhoneNumber", string.IsNullOrWhiteSpace(txtPhoneNumber.Text) ? (object)DBNull.Value : txtPhoneNumber.Text.Trim());

                    if (int.TryParse(ddlCountry.SelectedValue, out int countryId))
                        cmd.Parameters.AddWithValue("@CountryId", countryId);
                    else
                        cmd.Parameters.AddWithValue("@CountryId", DBNull.Value);

                    if (int.TryParse(ddlRegion.SelectedValue, out int regionId))
                        cmd.Parameters.AddWithValue("@RegionId", regionId);
                    else
                        cmd.Parameters.AddWithValue("@RegionId", DBNull.Value);

                    if (int.TryParse(ddlCity.SelectedValue, out int cityId))
                        cmd.Parameters.AddWithValue("@CityId", cityId);
                    else
                        cmd.Parameters.AddWithValue("@CityId", DBNull.Value);

                    if (int.TryParse(ddlDepartment.SelectedValue, out int departmentId))
                        cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
                    else
                        cmd.Parameters.AddWithValue("@DepartmentId", DBNull.Value);

                    cmd.Parameters.AddWithValue("@HireDate", DateTime.Parse(txtHireDate.Text));
                    cmd.Parameters.AddWithValue("@BirthDate", string.IsNullOrWhiteSpace(txtBirthDate.Text) ? (object)DBNull.Value : DateTime.Parse(txtBirthDate.Text));
                    cmd.Parameters.AddWithValue("@Gender", string.IsNullOrWhiteSpace(ddlGender.SelectedValue) ? (object)DBNull.Value : ddlGender.SelectedValue);
                    cmd.Parameters.AddWithValue("@EmploymentType", ddlEmploymentType.SelectedValue);
                    cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMessage.CssClass = "alert alert-success";
                lblMessage.Text = "Employee updated successfully!";
                Response.Redirect("~/Pages/Employees/EmployeeList.aspx");
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Text = "Error: " + ex.Message;
            }
        }
    }
}
