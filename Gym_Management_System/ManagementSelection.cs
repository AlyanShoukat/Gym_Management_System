namespace Gym_Management_System
{
    public partial class ManagementSelection : Form
    {
        public ManagementSelection()
        {
            InitializeComponent();
            button5.Click += (s, e) => OpenForm(new MemberManagement());
            button4.Click += (s, e) => OpenForm(new TrainerManagement());
            button3.Click += (s, e) => OpenForm(new ClassManagement());
            button1.Click += (s, e) => OpenForm(new PaymentManagement());
            button2.Click += (s, e) => OpenForm(new ReportsManagement());
        }

        private void OpenForm(Form form)
        {
            form.ShowDialog();
        }
    }
}
