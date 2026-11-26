namespace PDTWST
{
    partial class UC_Booking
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dataGridView1 = new DataGridView();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            pdTbutt1 = new PDT.PDTbutt();
            label1 = new Label();
            textBox1 = new TextBox();
            comboBox3 = new ComboBox();
            numericUpDown1 = new NumericUpDown();
            label5 = new Label();
            comboBox2 = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            comboBox1 = new ComboBox();
            label9 = new Label();
            label7 = new Label();
            pdTbutt2 = new PDT.PDTbutt();
            label6 = new Label();
            panel2 = new Panel();
            label8 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            panel3 = new Panel();
            panel1 = new Panel();
            label16 = new Label();
            pictureBox1 = new PictureBox();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = SystemColors.ScrollBar;
            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.GridColor = SystemColors.HighlightText;
            dataGridView1.Location = new Point(521, 64);
            dataGridView1.Margin = new Padding(3, 2, 3, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1320, 771);
            dataGridView1.TabIndex = 24;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(11, 424);
            label4.Name = "label4";
            label4.Size = new Size(108, 21);
            label4.TabIndex = 23;
            label4.Text = "Tevékenység";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(11, 515);
            label3.Name = "label3";
            label3.Size = new Size(37, 21);
            label3.TabIndex = 22;
            label3.Text = "Óra";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(11, 281);
            label2.Name = "label2";
            label2.Size = new Size(104, 21);
            label2.TabIndex = 21;
            label2.Text = "Projektszám";
            // 
            // pdTbutt1
            // 
            pdTbutt1.BackColor = Color.DarkRed;
            pdTbutt1.FlatAppearance.BorderSize = 0;
            pdTbutt1.FlatStyle = FlatStyle.Flat;
            pdTbutt1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            pdTbutt1.ForeColor = Color.White;
            pdTbutt1.Location = new Point(28, 782);
            pdTbutt1.Margin = new Padding(3, 2, 3, 2);
            pdTbutt1.Name = "pdTbutt1";
            pdTbutt1.Size = new Size(364, 50);
            pdTbutt1.TabIndex = 26;
            pdTbutt1.Text = "Adatok feltöltése";
            pdTbutt1.UseVisualStyleBackColor = false;
            pdTbutt1.Click += pdTbutt1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(9, 202);
            label1.Name = "label1";
            label1.Size = new Size(41, 21);
            label1.TabIndex = 20;
            label1.Text = "Név";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            textBox1.Location = new Point(28, 615);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.MaxLength = 255;
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(364, 134);
            textBox1.TabIndex = 19;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // comboBox3
            // 
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "Szabadság", "Betegszabadság" });
            comboBox3.Location = new Point(28, 448);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(364, 23);
            comboBox3.TabIndex = 34;
            comboBox3.SelectedIndexChanged += comboBox3_SelectedIndexChanged;
            comboBox3.TextChanged += comboBox3_TextChanged;
            // 
            // numericUpDown1
            // 
            numericUpDown1.DecimalPlaces = 1;
            numericUpDown1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            numericUpDown1.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numericUpDown1.Location = new Point(29, 538);
            numericUpDown1.Margin = new Padding(3, 9, 3, 9);
            numericUpDown1.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(70, 23);
            numericUpDown1.TabIndex = 18;
            numericUpDown1.Value = new decimal(new int[] { 5, 0, 0, 65536 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.White;
            label5.Location = new Point(11, 592);
            label5.Name = "label5";
            label5.Size = new Size(203, 21);
            label5.TabIndex = 35;
            label5.Text = "Tevékenység megjegyzés";
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(29, 305);
            comboBox2.Margin = new Padding(3, 2, 3, 2);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(363, 23);
            comboBox2.TabIndex = 17;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Microsoft Sans Serif", 9F);
            dateTimePicker1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(26, 154);
            dateTimePicker1.Margin = new Padding(3, 2, 3, 2);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(115, 23);
            dateTimePicker1.TabIndex = 36;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(26, 226);
            comboBox1.Margin = new Padding(3, 2, 3, 2);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(298, 23);
            comboBox1.TabIndex = 16;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.ForeColor = Color.White;
            label9.Location = new Point(11, 131);
            label9.Name = "label9";
            label9.Size = new Size(62, 21);
            label9.TabIndex = 37;
            label9.Text = "Dátum";
            // 
            // label7
            // 
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label7.ForeColor = Color.White;
            label7.Location = new Point(3, 32);
            label7.Name = "label7";
            label7.Size = new Size(415, 37);
            label7.TabIndex = 33;
            label7.Text = "Könyvelés";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pdTbutt2
            // 
            pdTbutt2.BackColor = Color.DarkRed;
            pdTbutt2.FlatAppearance.BorderSize = 0;
            pdTbutt2.FlatStyle = FlatStyle.Flat;
            pdTbutt2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 238);
            pdTbutt2.ForeColor = Color.White;
            pdTbutt2.Location = new Point(1175, 816);
            pdTbutt2.Margin = new Padding(3, 2, 3, 2);
            pdTbutt2.Name = "pdTbutt2";
            pdTbutt2.Size = new Size(169, 50);
            pdTbutt2.TabIndex = 38;
            pdTbutt2.Text = "Frissítés";
            pdTbutt2.UseVisualStyleBackColor = false;
            pdTbutt2.Click += pdTbutt2_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.White;
            label6.Location = new Point(26, 12);
            label6.Name = "label6";
            label6.Size = new Size(228, 21);
            label6.TabIndex = 39;
            label6.Text = "Kiválasztott nap könyvelései";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(50, 50, 50);
            panel2.Controls.Add(pdTbutt2);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(497, 23);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(1367, 875);
            panel2.TabIndex = 48;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label8.ForeColor = Color.White;
            label8.Location = new Point(959, 13);
            label8.Name = "label8";
            label8.Size = new Size(303, 19);
            label8.TabIndex = 45;
            label8.Text = "Kiválasztott napon lekönyvelt órák összege:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label10.ForeColor = Color.White;
            label10.Location = new Point(1289, 13);
            label10.Name = "label10";
            label10.Size = new Size(45, 19);
            label10.TabIndex = 46;
            label10.Text = "Szám";
            label10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label11
            // 
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label11.ForeColor = Color.White;
            label11.Location = new Point(3, 75);
            label11.Name = "label11";
            label11.Size = new Size(415, 30);
            label11.TabIndex = 49;
            label11.Text = ".";
            label11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            label12.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label12.ForeColor = Color.White;
            label12.Location = new Point(37, 344);
            label12.Name = "label12";
            label12.Size = new Size(350, 30);
            label12.TabIndex = 50;
            label12.Text = ".";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(64, 64, 64);
            panel3.Controls.Add(panel1);
            panel3.Location = new Point(16, 11);
            panel3.Name = "panel3";
            panel3.Size = new Size(1875, 925);
            panel3.TabIndex = 51;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(50, 50, 50);
            panel1.Controls.Add(label16);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label15);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(pdTbutt1);
            panel1.Controls.Add(comboBox3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(numericUpDown1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(comboBox2);
            panel1.Location = new Point(16, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(421, 875);
            panel1.TabIndex = 53;
            // 
            // label16
            // 
            label16.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label16.ForeColor = Color.White;
            label16.Location = new Point(37, 386);
            label16.Name = "label16";
            label16.Size = new Size(350, 30);
            label16.TabIndex = 55;
            label16.Text = "-";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(151, 108);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(120, 110);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 54;
            pictureBox1.TabStop = false;
            // 
            // label15
            // 
            label15.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label15.ForeColor = Color.DarkOrange;
            label15.Location = new Point(37, 365);
            label15.Name = "label15";
            label15.Size = new Size(350, 30);
            label15.TabIndex = 53;
            label15.Text = ".";
            // 
            // label14
            // 
            label14.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label14.ForeColor = Color.White;
            label14.Location = new Point(37, 480);
            label14.Name = "label14";
            label14.Size = new Size(366, 23);
            label14.TabIndex = 52;
            label14.Text = ".";
            // 
            // label13
            // 
            label13.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label13.ForeColor = Color.White;
            label13.Location = new Point(295, 597);
            label13.Name = "label13";
            label13.Size = new Size(97, 16);
            label13.TabIndex = 51;
            label13.Text = "225 / 225";
            label13.TextAlign = ContentAlignment.MiddleRight;
            // 
            // UC_Label1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(dataGridView1);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Margin = new Padding(3, 2, 3, 2);
            Name = "UC_Label1";
            Size = new Size(1882, 936);
            Load += UC_Label1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dataGridView1;
        private Label label4;
        private Label label3;
        private Label label2;
        private PDT.PDTbutt pdTbutt1;
        private Label label1;
        private TextBox textBox1;
        private ComboBox comboBox3;
        private NumericUpDown numericUpDown1;
        private Label label5;
        private ComboBox comboBox2;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBox1;
        private Label label9;
        private Label label7;
        private PDT.PDTbutt pdTbutt2;
        private Label label6;
        private Panel panel2;
        private Label label8;
        private Label label10;
        private Label label11;
        private Label label12;
        private Panel panel3;
        private Label label13;
        private Label label14;
        private Panel panel1;
        private Label label15;
        private PictureBox pictureBox1;
        private Label label16;
    }
}
