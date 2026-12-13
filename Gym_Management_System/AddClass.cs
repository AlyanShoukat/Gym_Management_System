using Microsoft.Data.SqlClient;

namespace Gym_Management_System
{
    public partial class AddClass : Form
    {
        public AddClass()
        {
            InitializeComponent();
            dateTimePicker1.Format = DateTimePickerFormat.Time;
            dateTimePicker1.ShowUpDown = true;
            dateTimePicker2.Format = DateTimePickerFormat.Time;
            dateTimePicker2.ShowUpDown = true;
            button1.Click += AddClass_Click;
        }

        private void AddClass_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBox4.Text.Trim(), out int classId) || textBox3.Text.Trim() == "" ||
                !int.TryParse(textBox6.Text.Trim(), out int capacity) || capacity <= 0 ||
                !int.TryParse(textBox5.Text.Trim(), out int trainerId) || dateTimePicker2.Value.TimeOfDay <= dateTimePicker1.Value.TimeOfDay)
            { MessageBox.Show("Enter a valid Class ID, name, capacity, Trainer ID and correct class timings.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                string query = "INSERT INTO Class (Class_ID, Name, StartTime, EndTime, Capacity, Trainer_ID) VALUES (@id,@name,@start,@end,@capacity,@trainer)";
                DbHelper.ExecuteQuery(query, new SqlParameter("@id", classId), new SqlParameter("@name", textBox3.Text.Trim()),
                    new SqlParameter("@start", dateTimePicker1.Value.TimeOfDay), new SqlParameter("@end", dateTimePicker2.Value.TimeOfDay),
                    new SqlParameter("@capacity", capacity), new SqlParameter("@trainer", trainerId));
                MessageBox.Show("Class added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex) { DbHelper.ShowError(ex); }
        }
    }
}
