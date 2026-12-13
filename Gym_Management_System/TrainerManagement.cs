using Microsoft.Data.SqlClient;

namespace Gym_Management_System
{
    public partial class TrainerManagement : Form
    {
        public TrainerManagement()
        {
            InitializeComponent();
            button1.Click += (s, e) => LoadTrainers();
            button2.Click += (s, e) => { using (var f = new AddTrainer()) f.ShowDialog(); };
            button4.Click += EditTrainer_Click;
            button3.Click += DeleteTrainer_Click;
        }

        private void LoadTrainers()
        {
            try { dataGridView1.DataSource = DbHelper.GetData("SELECT * FROM Trainer ORDER BY Trainer_ID"); }
            catch (Exception ex) { DbHelper.ShowError(ex); }
        }

        private void EditTrainer_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text.Trim(), out int id)) { MessageBox.Show("Enter a valid Trainer ID to edit."); return; }
            using (var f = new EditTrainer(id)) f.ShowDialog();
        }

        private void DeleteTrainer_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBox6.Text.Trim(), out int id)) { MessageBox.Show("Enter a valid Trainer ID to delete."); return; }
            if (MessageBox.Show("Are you sure you want to delete this trainer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int rows = DbHelper.ExecuteQuery("DELETE FROM Trainer WHERE Trainer_ID=@id", new SqlParameter("@id", id));
                MessageBox.Show(rows > 0 ? "Trainer deleted successfully." : "Trainer ID not found.");
            }
            catch (Exception ex) { DbHelper.ShowError(ex); }
        }
    }
}
