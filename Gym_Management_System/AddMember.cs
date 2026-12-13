using Microsoft.Data.SqlClient;

namespace Gym_Management_System
{
    public partial class AddMember : Form
    {
        public AddMember()
        {
            InitializeComponent();
            button1.Click += AddMember_Click;
            label4.Text = "Gender:";
            textBox2.PlaceholderText = "Male/Female";
        }

        private void AddMember_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBox5.Text.Trim(), out int memberId) || textBox4.Text.Trim() == "" ||
                !DbHelper.IsValidEmail(textBox3.Text.Trim()) || !DbHelper.IsValidPhone(textBox1.Text.Trim()) ||
                (textBox2.Text.Trim().ToLower() != "male" && textBox2.Text.Trim().ToLower() != "female") ||
                !int.TryParse(textBox6.Text.Trim(), out int trainerId))
            {
                MessageBox.Show("Enter a valid Member ID, name, email, phone, gender (Male/Female) and Trainer ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string query = "INSERT INTO Member (Member_ID, Name, Email, Phone, Gender, User_ID, Trainer_ID) VALUES (@id,@name,@email,@phone,@gender,@user,@trainer)";
                DbHelper.ExecuteQuery(query, new SqlParameter("@id", memberId), new SqlParameter("@name", textBox4.Text.Trim()),
                    new SqlParameter("@email", textBox3.Text.Trim()), new SqlParameter("@phone", textBox1.Text.Trim()),
                    new SqlParameter("@gender", textBox2.Text.Trim()), new SqlParameter("@user", AppSession.CurrentUserId), new SqlParameter("@trainer", trainerId));
                MessageBox.Show("Member added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex) { DbHelper.ShowError(ex); }
        }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
    }
}
