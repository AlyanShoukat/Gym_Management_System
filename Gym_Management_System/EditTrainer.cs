using Microsoft.Data.SqlClient;

namespace Gym_Management_System
{
    public partial class EditTrainer : Form
    {
        private readonly int trainerId;
        public EditTrainer(int id)
        {
            InitializeComponent();
            trainerId = id;
            button2.Click += UpdateTrainer_Click;
            LoadTrainer();
        }

        private void LoadTrainer()
        {
            try
            {
                var data = DbHelper.GetData("SELECT * FROM Trainer WHERE Trainer_ID=@id", new SqlParameter("@id", trainerId));
                if (data.Rows.Count == 0) { MessageBox.Show("Trainer not found."); Close(); return; }
                var row = data.Rows[0];
                textBox4.Text = row["Name"].ToString();
                textBox3.Text = row["Phone"].ToString();
                textBox1.Text = row["Salary"].ToString();
                textBox2.Text = row["Specialization"].ToString();
            }
            catch (Exception ex) { DbHelper.ShowError(ex); }
        }

        private void UpdateTrainer_Click(object? sender, EventArgs e)
        {
            if (textBox4.Text.Trim() == "" || !DbHelper.IsValidPhone(textBox3.Text.Trim()) ||
                !decimal.TryParse(textBox1.Text.Trim(), out decimal salary) || salary <= 0 || textBox2.Text.Trim() == "")
            { MessageBox.Show("Please enter valid trainer details.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                string query = "UPDATE Trainer SET Name=@name, Phone=@phone, Salary=@salary, Specialization=@specialization WHERE Trainer_ID=@id";
                int rows = DbHelper.ExecuteQuery(query, new SqlParameter("@name", textBox4.Text.Trim()),
                    new SqlParameter("@phone", textBox3.Text.Trim()), new SqlParameter("@salary", salary),
                    new SqlParameter("@specialization", textBox2.Text.Trim()), new SqlParameter("@id", trainerId));
                MessageBox.Show(rows > 0 ? "Trainer updated successfully." : "Trainer not found.", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (rows > 0) Close();
            }
            catch (Exception ex) { DbHelper.ShowError(ex); }
        }
        private void label2_Click(object sender, EventArgs e) { }
    }
}
