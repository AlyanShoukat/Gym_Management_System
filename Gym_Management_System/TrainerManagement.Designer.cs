namespace Gym_Management_System
{
    partial class TrainerManagement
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
            label1 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox6 = new TextBox();
            dataGridView1 = new DataGridView();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.Location = new Point(42, 268);
            label1.Name = "label1";
            label1.Size = new Size(215, 23);
            label1.TabIndex = 27;
            label1.Text = "Enter Trainer ID to Delete";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.Location = new Point(42, 145);
            label4.Name = "label4";
            label4.Size = new Size(195, 23);
            label4.TabIndex = 26;
            label4.Text = "Enter Trainer ID to Edit";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(255, 145);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(38, 27);
            textBox1.TabIndex = 25;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(275, 268);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(38, 27);
            textBox6.TabIndex = 24;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(465, 38);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(731, 599);
            dataGridView1.TabIndex = 23;
            // 
            // button4
            // 
            button4.BackColor = Color.White;
            button4.BackgroundImageLayout = ImageLayout.None;
            button4.Cursor = Cursors.Hand;
            button4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.Location = new Point(42, 191);
            button4.Name = "button4";
            button4.Size = new Size(200, 51);
            button4.TabIndex = 22;
            button4.Text = "Edit a Trainer";
            button4.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.White;
            button3.BackgroundImageLayout = ImageLayout.None;
            button3.Cursor = Cursors.Hand;
            button3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(42, 316);
            button3.Name = "button3";
            button3.Size = new Size(200, 51);
            button3.TabIndex = 21;
            button3.Text = "Delete a Trainer";
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.BackgroundImageLayout = ImageLayout.None;
            button2.Cursor = Cursors.Hand;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(65, 38);
            button2.Name = "button2";
            button2.Size = new Size(200, 51);
            button2.TabIndex = 20;
            button2.Text = "Add a Trainer";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.BackgroundImageLayout = ImageLayout.None;
            button1.Cursor = Cursors.Hand;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(315, 38);
            button1.Name = "button1";
            button1.Size = new Size(133, 83);
            button1.TabIndex = 19;
            button1.Text = "View All Trainers";
            button1.UseVisualStyleBackColor = false;
            // 
            // TrainerManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1273, 701);
            Controls.Add(label1);
            Controls.Add(label4);
            Controls.Add(textBox1);
            Controls.Add(textBox6);
            Controls.Add(dataGridView1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "TrainerManagement";
            Text = "TrainerManagement";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox6;
        private DataGridView dataGridView1;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
    }
}