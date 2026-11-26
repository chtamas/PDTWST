namespace PDTWST
{
    partial class UC_EmotOilchange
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            richTextBox1 = new RichTextBox();
            pdTbutt2 = new PDT.PDTbutt();
            pdTbutt1 = new PDT.PDTbutt();
            dateTimePicker1 = new DateTimePicker();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(50, 50, 50);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(richTextBox1);
            panel1.Controls.Add(pdTbutt2);
            panel1.Controls.Add(pdTbutt1);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Location = new Point(4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(311, 322);
            panel1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label4.ForeColor = Color.White;
            label4.Location = new Point(9, 9);
            label4.Name = "label4";
            label4.Size = new Size(37, 30);
            label4.TabIndex = 7;
            label4.Text = "---";
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label3.ForeColor = Color.White;
            label3.Location = new Point(229, 114);
            label3.Name = "label3";
            label3.Size = new Size(68, 13);
            label3.TabIndex = 6;
            label3.Text = "0 / 255";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label2.ForeColor = Color.White;
            label2.Location = new Point(15, 110);
            label2.Name = "label2";
            label2.Size = new Size(194, 17);
            label2.TabIndex = 5;
            label2.Text = "Megjegyzés (min. 20 karakter)";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.ForeColor = Color.White;
            label1.Location = new Point(15, 61);
            label1.Name = "label1";
            label1.Size = new Size(50, 17);
            label1.TabIndex = 4;
            label1.Text = "Dátum";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(15, 130);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(282, 139);
            richTextBox1.TabIndex = 3;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // pdTbutt2
            // 
            pdTbutt2.BackColor = Color.DarkRed;
            pdTbutt2.FlatAppearance.BorderSize = 0;
            pdTbutt2.FlatStyle = FlatStyle.Flat;
            pdTbutt2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            pdTbutt2.ForeColor = Color.White;
            pdTbutt2.Location = new Point(158, 270);
            pdTbutt2.Name = "pdTbutt2";
            pdTbutt2.Size = new Size(149, 49);
            pdTbutt2.TabIndex = 2;
            pdTbutt2.Text = "Mégsem";
            pdTbutt2.UseVisualStyleBackColor = false;
            pdTbutt2.Click += pdTbutt2_Click;
            // 
            // pdTbutt1
            // 
            pdTbutt1.BackColor = Color.DarkRed;
            pdTbutt1.FlatAppearance.BorderSize = 0;
            pdTbutt1.FlatStyle = FlatStyle.Flat;
            pdTbutt1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            pdTbutt1.ForeColor = Color.White;
            pdTbutt1.Location = new Point(3, 270);
            pdTbutt1.Name = "pdTbutt1";
            pdTbutt1.Size = new Size(149, 49);
            pdTbutt1.TabIndex = 1;
            pdTbutt1.Text = "Rögzítés";
            pdTbutt1.UseVisualStyleBackColor = false;
            pdTbutt1.Click += pdTbutt1_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(15, 81);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(110, 23);
            dateTimePicker1.TabIndex = 0;
            // 
            // UC_EmotOilchange
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(panel1);
            Name = "UC_EmotOilchange";
            Size = new Size(319, 329);
            Load += UC_EmotOilchange_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PDT.PDTbutt pdTbutt2;
        private PDT.PDTbutt pdTbutt1;
        private DateTimePicker dateTimePicker1;
        private RichTextBox richTextBox1;
        private Label label2;
        private Label label1;
        private Label label4;
        private Label label3;
    }
}
