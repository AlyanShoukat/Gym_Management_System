using Microsoft.Data.SqlClient;

namespace Gym_Management_System
{
    public partial class EditMember : Form
    {
        // Keep Member_ID internally so the correct record is updated.
        // It is not displayed or changed by the user.
        private readonly int memberId;

        public EditMember(int id)
        {
            InitializeComponent();
            memberId = id;
            button2.Click += UpdateMember_Click;
            LoadMember();
        }

        private void LoadMember()
        {
            try
            {
                var data = DbHelper.GetData(
                    "SELECT Name, Email, Phone, Trainer_ID FROM Member WHERE Member_ID=@id",
                    new SqlParameter("@id", memberId));

                if (data.Rows.Count == 0)
                {
                    MessageBox.Show("Member not found.");
                    Close();
                    return;
                }

                var row = data.Rows[0];
                textBox4.Text = row["Name"].ToString();
                textBox3.Text = row["Email"].ToString();
                textBox2.Text = row["Phone"].ToString();
                textBox6.Text = row["Trainer_ID"].ToString();
            }
            catch (Exception ex)
            {
                DbHelper.ShowError(ex);
            }
        }

        private void UpdateMember_Click(object? sender, EventArgs e)
        {
            string name = textBox4.Text.Trim();
            string email = textBox3.Text.Trim();
            string number = textBox2.Text.Trim();

            if (name == "" || !DbHelper.IsValidEmail(email) ||
                !DbHelper.IsValidPhone(number) ||
                !int.TryParse(textBox6.Text.Trim(), out int trainerId))
            {
                MessageBox.Show(
                    "Please enter a name, valid email, valid number and Trainer ID.",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE Member SET Name=@name, Email=@email, Phone=@phone, Trainer_ID=@trainer WHERE Member_ID=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@phone", number);
                        cmd.Parameters.AddWithValue("@trainer", trainerId);
                        cmd.Parameters.AddWithValue("@id", memberId);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Member updated successfully.", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Close();
                        }
                        else
                        {
                            MessageBox.Show("Member not found.", "Warning",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowError(ex);
            }
        }
    }
}
