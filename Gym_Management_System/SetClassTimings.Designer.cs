namespace Gym_Management_System
{
    partial class SetClassTimings
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label3 = new Label();
            labelStart = new Label();
            labelEnd = new Label();
            button1 = new Button();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label3.Location = new Point(285, 55);
            label3.Name = "label3";
            label3.Size = new Size(176, 35);
            label3.TabIndex = 50;
            label3.Text = "New Timings";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelStart.Location = new Point(155, 145);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(112, 25);
            labelStart.TabIndex = 51;
            labelStart.Text = "New Start Time:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Time;
            dateTimePicker1.Location = new Point(340, 145);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 52;
            // 
            // labelEnd
            // 
            labelEnd.AutoSize = true;
            labelEnd.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelEnd.Location = new Point(155, 205);
            labelEnd.Name = "labelEnd";
            labelEnd.Size = new Size(103, 25);
            labelEnd.TabIndex = 53;
            labelEnd.Text = "New End Time:";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Format = DateTimePickerFormat.Time;
            dateTimePicker2.Location = new Point(340, 205);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(250, 27);
            dateTimePicker2.TabIndex = 54;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Cursor = Cursors.Hand;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button1.Location = new Point(320, 285);
            button1.Name = "button1";
            button1.Size = new Size(127, 51);
            button1.TabIndex = 55;
            button1.Text = "Set";
            button1.UseVisualStyleBackColor = false;
            // 
            // SetClassTimings
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(labelStart);
            Controls.Add(dateTimePicker1);
            Controls.Add(labelEnd);
            Controls.Add(dateTimePicker2);
            Controls.Add(button1);
            Name = "SetClassTimings";
            Text = "Set Class Timings";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label3;
        private Label labelStart;
        private Label labelEnd;
        private Button button1;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
    }
}
