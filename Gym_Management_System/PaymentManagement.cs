using Microsoft.Data.SqlClient;

namespace Gym_Management_System
{
    public partial class PaymentManagement : Form
    {
        public PaymentManagement()
        {
            InitializeComponent();
            button1.Click += (s, e) => LoadPayments();
            button2.Click += NewPayment_Click;
        }

        private void LoadPayments()
        {
            try { dataGridView1.DataSource = DbHelper.GetData("SELECT * FROM Payment ORDER BY Payment_ID"); }
            catch (Exception ex) { DbHelper.ShowError(ex); }
        }

        private void NewPayment_Click(object? sender, EventArgs e)
        {
            using (Form form = new Form())
            {
                form.Text = "Process Payment"; form.Size = new Size(390, 330); form.StartPosition = FormStartPosition.CenterParent;
                Label l1 = new Label { Text = "Payment ID:", Location = new Point(20, 25), AutoSize = true };
                Label l2 = new Label { Text = "Amount:", Location = new Point(20, 70), AutoSize = true };
                Label l3 = new Label { Text = "Payment Type:", Location = new Point(20, 115), AutoSize = true };
                Label l4 = new Label { Text = "Member ID:", Location = new Point(20, 160), AutoSize = true };
                TextBox t1 = new TextBox { Location = new Point(140, 22), Width = 190 };
                TextBox t2 = new TextBox { Location = new Point(140, 67), Width = 190 };
                ComboBox t3 = new ComboBox { Location = new Point(140, 112), Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
                t3.Items.AddRange(new object[] { "Cash", "Card", "Bank Transfer" }); t3.SelectedIndex = 0;
                TextBox t4 = new TextBox { Location = new Point(140, 157), Width = 190 };
                Button save = new Button { Text = "Save Payment", Location = new Point(140, 215), Width = 130, Height = 35 };
                save.Click += (s, args) =>
                {
                    if (!int.TryParse(t1.Text.Trim(), out int paymentId) || !decimal.TryParse(t2.Text.Trim(), out decimal amount) || amount <= 0 || !int.TryParse(t4.Text.Trim(), out int memberId))
                    { MessageBox.Show("Enter a valid Payment ID, amount and Member ID."); return; }
                    try
                    {
                        DbHelper.ExecuteQuery("INSERT INTO Payment (Payment_ID, Amount, PaymentType, PaymentDate, Description, Member_ID) VALUES (@id,@amount,@type,@date,@description,@member)",
                            new SqlParameter("@id", paymentId), new SqlParameter("@amount", amount), new SqlParameter("@type", t3.Text),
                            new SqlParameter("@date", DateTime.Today), new SqlParameter("@description", "Membership Payment"), new SqlParameter("@member", memberId));
                        MessageBox.Show("Payment saved successfully."); form.DialogResult = DialogResult.OK; form.Close();
                    }
                    catch (Exception ex) { DbHelper.ShowError(ex); }
                };
                form.Controls.AddRange(new Control[] { l1, l2, l3, l4, t1, t2, t3, t4, save });
                form.ShowDialog(this);
            }
        }
    }
}
