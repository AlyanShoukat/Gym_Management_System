using Microsoft.Data.SqlClient;

namespace Gym_Management_System
{
    public partial class MemberManagement : Form
    {
        public MemberManagement()
        {
            InitializeComponent();
            button1.Click += (s, e) => LoadMembers();
            button2.Click += (s, e) => { using (var f = new AddMember()) f.ShowDialog(); };
            button4.Click += EditMember_Click;
            button3.Click += DeleteMember_Click;
        }

        private void LoadMembers()
        {
            try { dataGridView1.DataSource = DbHelper.GetData("SELECT Member_ID, Name, Email, Phone, Gender, User_ID, Trainer_ID FROM Member ORDER BY Member_ID"); }
            catch (Exception ex) { DbHelper.ShowError(ex); }
        }

        private void EditMember_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text.Trim(), out int id)) { MessageBox.Show("Enter a valid Member ID to edit."); return; }
            using (var f = new EditMember(id)) f.ShowDialog();
        }

        private void DeleteMember_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBox6.Text.Trim(), out int id)) { MessageBox.Show("Enter a valid Member ID to delete."); return; }
            if (MessageBox.Show("Are you sure you want to delete this member?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                // Delete related records first so the foreign keys do not block deletion.
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand attendanceCmd = new SqlCommand(
                                "DELETE FROM Attendance WHERE Member_ID=@id", con, transaction))
                            {
                                attendanceCmd.Parameters.AddWithValue("@id", id);
                                attendanceCmd.ExecuteNonQuery();
                            }

                            using (SqlCommand paymentCmd = new SqlCommand(
                                "DELETE FROM Payment WHERE Member_ID=@id", con, transaction))
                            {
                                paymentCmd.Parameters.AddWithValue("@id", id);
                                paymentCmd.ExecuteNonQuery();
                            }

                            int rows;
                            using (SqlCommand memberCmd = new SqlCommand(
                                "DELETE FROM Member WHERE Member_ID=@id", con, transaction))
                            {
                                memberCmd.Parameters.AddWithValue("@id", id);
                                rows = memberCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show(rows > 0 ? "Member and related records deleted successfully." : "Member ID not found.");
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex) { DbHelper.ShowError(ex); }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
