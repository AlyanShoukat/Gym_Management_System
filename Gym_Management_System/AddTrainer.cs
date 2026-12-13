using Microsoft.Data.SqlClient;

namespace Gym_Management_System
{
    public partial class AddTrainer : Form
    {
        public AddTrainer()
        {
            InitializeComponent();
            button1.Click += AddTrainer_Click;
        }

        private void AddTrainer_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBox4.Text.Trim(), out int id) || textBox3.Text.Trim() == "" ||
                !DbHelper.IsValidPhone(textBox1.Text.Trim()) ||
                !decimal.TryParse(textBox2.Text.Trim(), out decimal salary) || salary <= 0 || textBox6.Text.Trim() == "")
            {
                MessageBox.Show("Enter a valid Trainer ID, name, Pakistani phone number, salary and specialization.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string query = "INSERT INTO Trainer (Trainer_ID, Name, Phone, Salary, Specialization) VALUES (@id,@name,@phone,@salary,@specialization)";
                DbHelper.ExecuteQuery(query,
                    new SqlParameter("@id", id), new SqlParameter("@name", textBox3.Text.Trim()),
                    new SqlParameter("@phone", textBox1.Text.Trim()), new SqlParameter("@salary", salary),
                    new SqlParameter("@specialization", textBox6.Text.Trim()));
                MessageBox.Show("Trainer added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex) { DbHelper.ShowError(ex); }
        }
    }
}
