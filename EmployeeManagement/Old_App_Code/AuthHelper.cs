using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

public static class AuthHelper
{
    public static string HashPassword(string input)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] hashedBytes = sha256.ComputeHash(inputBytes);
            return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
        }
    }

    public static string[] GetRoles(int userId)
    {
        string[] roles = new string[0];
        string conStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        using (SqlConnection con = new SqlConnection(conStr))
        {
            string query = @"SELECT R.RoleName ,u.userId
                             FROM Users U 
                             JOIN Roles R ON U.RoleId = R.RoleId 
                             WHERE U.UserId = @UserId";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    roles = new[] { result.ToString() };
                }
            }
        }

        return roles;
    }
}
