using System.Data;
using Microsoft.Data.SqlClient;

namespace Gym_Management_System
{
    public static class DbHelper
    {
        // Change the server name here if your SQL Server instance is different.
        private static readonly string connectionString =
            "Server=DESKTOP-RDBGT37;Database=gym_DB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static DataTable GetData(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static int ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object? ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static void ShowError(Exception ex)
        {
            if (ex is SqlException sqlEx)
            {
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                    MessageBox.Show("This ID or value already exists.", "Duplicate Record", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else if (sqlEx.Number == 547)
                    MessageBox.Show("This record is linked with another record. Check the related ID before changing or deleting it.", "Relationship Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else if (sqlEx.Number == 53 || sqlEx.Number == 2 || sqlEx.Number == 18456)
                    MessageBox.Show("Unable to connect to the database. Check the SQL Server name and login settings.", "Database Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("A database error occurred: " + sqlEx.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Something went wrong: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static bool IsValidEmail(string email)
        {
            try { return new System.Net.Mail.MailAddress(email).Address == email; }
            catch { return false; }
        }

        public static bool IsValidPhone(string phone)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(phone, @"^03[0-9]{9}$");
        }
    }
}
