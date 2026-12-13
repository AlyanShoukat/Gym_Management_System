using Microsoft.Data.SqlClient;

namespace Gym_Management_System
{
    public partial class SetClassTimings : Form
    {
        private readonly int classId;

        public SetClassTimings(int id)
        {
            InitializeComponent();
            classId = id;

            dateTimePicker1.Format = DateTimePickerFormat.Time;
            dateTimePicker1.ShowUpDown = true;
            dateTimePicker2.Format = DateTimePickerFormat.Time;
            dateTimePicker2.ShowUpDown = true;

            button1.Click += SetTimings_Click;
        }

        private void SetTimings_Click(object? sender, EventArgs e)
        {
            TimeSpan startTime = dateTimePicker1.Value.TimeOfDay;
            TimeSpan endTime = dateTimePicker2.Value.TimeOfDay;

            if (endTime <= startTime)
            {
                MessageBox.Show("New end time must be later than new start time.",
                    "Invalid Timings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Check whether this time overlaps another class.
                string checkQuery = @"SELECT COUNT(*) FROM Class
                    WHERE Class_ID <> @id
                    AND @start < EndTime
                    AND @end > StartTime";

                var result = DbHelper.GetData(checkQuery,
                    new SqlParameter("@id", classId),
                    new SqlParameter("@start", startTime),
                    new SqlParameter("@end", endTime));

                int conflicts = Convert.ToInt32(result.Rows[0][0]);

                if (conflicts > 0)
                {
                    MessageBox.Show("These timings conflict with another class. Please choose a different time.",
                        "Time Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string updateQuery = @"UPDATE Class
                    SET StartTime = @start, EndTime = @end
                    WHERE Class_ID = @id";

                int rows = DbHelper.ExecuteQuery(updateQuery,
                    new SqlParameter("@start", startTime),
                    new SqlParameter("@end", endTime),
                    new SqlParameter("@id", classId));

                if (rows > 0)
                {
                    MessageBox.Show("Class start and end times updated successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    MessageBox.Show("Class ID not found.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowError(ex);
            }
        }
    }
}
