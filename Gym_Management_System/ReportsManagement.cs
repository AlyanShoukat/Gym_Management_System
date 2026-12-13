using Microsoft.Data.SqlClient;

namespace Gym_Management_System
{
    public partial class ReportsManagement : Form
    {
        public ReportsManagement()
        {
            InitializeComponent();

            // Each button displays report records from the Report table.
            button1.Click += (s, e) => ShowReport(dataGridView1, "Member Report");
            button2.Click += (s, e) => ShowReport(dataGridView2, "Trainer Report");
            button3.Click += (s, e) => ShowReport(dataGridView3, "Payment Report");
            button4.Click += (s, e) => ShowReport(dataGridView4, "Attendance Report");
        }

        private void ShowReport(DataGridView grid, string reportType)
        {
            try
            {
                string query = "SELECT Report_ID, ReportType, GeneratedDate, User_ID FROM Report WHERE ReportType=@type ORDER BY Report_ID";
                grid.DataSource = DbHelper.GetData(query, new SqlParameter("@type", reportType));

                if (grid.Rows.Count == 0)
                    MessageBox.Show("No " + reportType + " records found.", "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                DbHelper.ShowError(ex);
            }
        }
    }
}
