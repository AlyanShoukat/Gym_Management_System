namespace Gym_Management_System
{
    partial class AddClass
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            label6 = new Label();
            textBox6 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            label5 = new Label();
            textBox5 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.BackgroundImageLayout = ImageLayout.None;
            button1.Cursor = Cursors.Hand;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(492, 364);
            button1.Name = "button1";
            button1.Size = new Size(127, 51);
            button1.TabIndex = 52;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label6.Location = new Point(181, 252);
            label6.Name = "label6";
            label6.Size = new Size(122, 35);
            label6.TabIndex = 51;
            label6.Text = "Capacity:";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(309, 260);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(125, 27);
            textBox6.TabIndex = 50;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(303, 31);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 49;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(280, 86);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 48;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label4.Location = new Point(181, 188);
            label4.Name = "label4";
            label4.Size = new Size(134, 35);
            label4.TabIndex = 45;
            label4.Text = "End_Time:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label3.Location = new Point(181, 23);
            label3.Name = "label3";
            label3.Size = new Size(116, 35);
            label3.TabIndex = 44;
            label3.Text = "Class_ID:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label1.Location = new Point(181, 78);
            label1.Name = "label1";
            label1.Size = new Size(92, 35);
            label1.TabIndex = 43;
            label1.Text = "Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label2.Location = new Point(181, 131);
            label2.Name = "label2";
            label2.Size = new Size(148, 35);
            label2.TabIndex = 42;
            label2.Text = "Start_Time:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label5.Location = new Point(181, 310);
            label5.Name = "label5";
            label5.Size = new Size(140, 35);
            label5.TabIndex = 54;
            label5.Text = "Trainer_ID:";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(321, 318);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(125, 27);
            textBox5.TabIndex = 53;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(335, 139);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 55;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(321, 195);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(250, 27);
            dateTimePicker2.TabIndex = 56;
            // 
            // AddClass
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(label5);
            Controls.Add(textBox5);
            Controls.Add(button1);
            Controls.Add(label6);
            Controls.Add(textBox6);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label2);
            Name = "AddClass";
            Text = "AddClass";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label6;
        private TextBox textBox6;
        private TextBox textBox4;
        private TextBox textBox3;
        private Label label4;
        private Label label3;
        private Label label1;
        private Label label2;
        private Label label5;
        private TextBox textBox5;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
    }
}