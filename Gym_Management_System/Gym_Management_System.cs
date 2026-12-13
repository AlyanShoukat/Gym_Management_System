using Microsoft.Data.SqlClient;

namespace Gym_Management_System
{
    public partial class Gym_Management_System : Form
    {
        public Gym_Management_System()
        {
            InitializeComponent();
            textBox2.UseSystemPasswordChar = true;
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "" || textBox2.Text.Trim() == "")
            {
                MessageBox.Show("Please enter username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "SELECT User_ID FROM Users WHERE UserName=@username AND Password=@password AND Role='Admin'";
                object? result = DbHelper.ExecuteScalar(query,
                    new SqlParameter("@username", textBox1.Text.Trim()),
                    new SqlParameter("@password", textBox2.Text));

                if (result != null && result != DBNull.Value)
                {
                    AppSession.CurrentUserId = Convert.ToInt32(result);
                    MessageBox.Show("Login successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    ManagementSelection menu = new ManagementSelection();
                    menu.FormClosed += (s, args) => this.Close();
                    menu.Show();
                }
                else
                {
                    MessageBox.Show("Incorrect username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex) { DbHelper.ShowError(ex); }
        }
    }
}
