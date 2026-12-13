using Microsoft.Data.SqlClient;

namespace Gym_Management_System
{
    public partial class ClassManagement : Form
    {
        public ClassManagement()
        {
            InitializeComponent();
            button1.Click += (s, e) => LoadClasses();
            button2.Click += (s, e) => { using (var f = new AddClass()) f.ShowDialog(); };
            button4.Click += ViewSchedule_Click;
            button3.Click += SetTimings_Click;
        }

        private void LoadClasses()
        {
            try { dataGridView1.DataSource = DbHelper.GetData("SELECT * FROM Class ORDER BY Class_ID"); }
            catch (Exception ex) { DbHelper.ShowError(ex); }
        }

        private void ViewSchedule_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text.Trim(), out int id)) { MessageBox.Show("Enter a valid Class ID."); return; }
            try
            {
                var table = DbHelper.GetData("SELECT Class_ID, Name, StartTime, EndTime, Capacity, Trainer_ID FROM Class WHERE Class_ID=@id", new SqlParameter("@id", id));
                if (table.Rows.Count == 0) MessageBox.Show("Class not found.");
                else MessageBox.Show("Class: " + table.Rows[0]["Name"] + "\nStart: " + table.Rows[0]["StartTime"] + "\nEnd: " + table.Rows[0]["EndTime"], "Class Schedule");
            }
            catch (Exception ex) { DbHelper.ShowError(ex); }
        }

        private void SetTimings_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBox2.Text.Trim(), out int id)) { MessageBox.Show("Enter a valid Class ID."); return; }
            using (var f = new SetClassTimings(id)) f.ShowDialog();
        }

        private void ClassManagement_Load(object sender, EventArgs e)
        {

        }
    }
}
