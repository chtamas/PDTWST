namespace PDTWST
{
    partial class UC_Report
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_Report));
            comboBox1 = new ComboBox();
            pdTbutt1 = new PDT.PDTbutt();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            button2 = new Button();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton4 = new RadioButton();
            radioButton5 = new RadioButton();
            radioButton6 = new RadioButton();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            radioButton7 = new RadioButton();
            label12 = new Label();
            label13 = new Label();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 11F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(45, 48);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(411, 28);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox1.Click += comboBox1_Click;
            // 
            // pdTbutt1
            // 
            pdTbutt1.BackColor = Color.DarkRed;
            pdTbutt1.FlatAppearance.BorderSize = 0;
            pdTbutt1.FlatStyle = FlatStyle.Flat;
            pdTbutt1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            pdTbutt1.ForeColor = Color.White;
            pdTbutt1.Location = new Point(462, 48);
            pdTbutt1.Name = "pdTbutt1";
            pdTbutt1.Size = new Size(94, 32);
            pdTbutt1.TabIndex = 1;
            pdTbutt1.Text = "Keresés";
            pdTbutt1.UseVisualStyleBackColor = false;
            pdTbutt1.Click += pdTbutt1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6 });
            dataGridView1.Location = new Point(45, 182);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1804, 733);
            dataGridView1.TabIndex = 2;
            dataGridView1.Click += dataGridView1_Click;
            // 
            // Column1
            // 
            Column1.HeaderText = "Név";
            Column1.Name = "Column1";
            Column1.Resizable = DataGridViewTriState.True;
            Column1.Width = 200;
            // 
            // Column2
            // 
            Column2.HeaderText = "Projektszám";
            Column2.Name = "Column2";
            Column2.Width = 200;
            // 
            // Column3
            // 
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            Column3.DefaultCellStyle = dataGridViewCellStyle1;
            Column3.HeaderText = "Dátum";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Óra";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Tevékenység";
            Column5.Name = "Column5";
            Column5.Width = 300;
            // 
            // Column6
            // 
            Column6.HeaderText = "Megjegyzés";
            Column6.Name = "Column6";
            // 
            // button2
            // 
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.Location = new Point(465, 186);
            button2.Name = "button2";
            button2.Size = new Size(19, 19);
            button2.TabIndex = 6;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            radioButton1.ForeColor = Color.White;
            radioButton1.Location = new Point(114, 93);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(104, 19);
            radioButton1.TabIndex = 7;
            radioButton1.TabStop = true;
            radioButton1.Text = "Projekt-Ebene";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButtons_CheckdChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            radioButton2.ForeColor = Color.White;
            radioButton2.Location = new Point(219, 93);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(66, 19);
            radioButton2.TabIndex = 8;
            radioButton2.TabStop = true;
            radioButton2.Text = "Stufe 1";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButtons_CheckdChanged;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            radioButton3.ForeColor = Color.White;
            radioButton3.Location = new Point(286, 93);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(66, 19);
            radioButton3.TabIndex = 9;
            radioButton3.TabStop = true;
            radioButton3.Text = "Stufe 2";
            radioButton3.UseVisualStyleBackColor = true;
            radioButton3.CheckedChanged += radioButtons_CheckdChanged;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            radioButton4.ForeColor = Color.White;
            radioButton4.Location = new Point(356, 93);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(66, 19);
            radioButton4.TabIndex = 10;
            radioButton4.TabStop = true;
            radioButton4.Text = "Stufe 3";
            radioButton4.UseVisualStyleBackColor = true;
            radioButton4.CheckedChanged += radioButtons_CheckdChanged;
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            radioButton5.ForeColor = Color.White;
            radioButton5.Location = new Point(423, 93);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(66, 19);
            radioButton5.TabIndex = 11;
            radioButton5.TabStop = true;
            radioButton5.Text = "Stufe 4";
            radioButton5.UseVisualStyleBackColor = true;
            radioButton5.CheckedChanged += radioButtons_CheckdChanged;
            // 
            // radioButton6
            // 
            radioButton6.AutoSize = true;
            radioButton6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            radioButton6.ForeColor = Color.White;
            radioButton6.Location = new Point(490, 92);
            radioButton6.Name = "radioButton6";
            radioButton6.Size = new Size(66, 19);
            radioButton6.TabIndex = 12;
            radioButton6.TabStop = true;
            radioButton6.Text = "Stufe 5";
            radioButton6.UseVisualStyleBackColor = true;
            radioButton6.CheckedChanged += radioButtons_CheckdChanged;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(114, 115);
            label3.Name = "label3";
            label3.Size = new Size(99, 25);
            label3.TabIndex = 13;
            label3.Text = "label3";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(219, 115);
            label4.Name = "label4";
            label4.Size = new Size(61, 25);
            label4.TabIndex = 14;
            label4.Text = "label4";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label5.ForeColor = Color.White;
            label5.Location = new Point(286, 115);
            label5.Name = "label5";
            label5.Size = new Size(61, 25);
            label5.TabIndex = 15;
            label5.Text = "label5";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label6.ForeColor = Color.White;
            label6.Location = new Point(356, 115);
            label6.Name = "label6";
            label6.Size = new Size(61, 25);
            label6.TabIndex = 16;
            label6.Text = "label6";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label7.ForeColor = Color.White;
            label7.Location = new Point(423, 115);
            label7.Name = "label7";
            label7.Size = new Size(56, 25);
            label7.TabIndex = 17;
            label7.Text = "label7";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label8.ForeColor = Color.White;
            label8.Location = new Point(490, 115);
            label8.Name = "label8";
            label8.Size = new Size(55, 25);
            label8.TabIndex = 18;
            label8.Text = "label8";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // radioButton7
            // 
            radioButton7.AutoSize = true;
            radioButton7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            radioButton7.ForeColor = Color.White;
            radioButton7.Location = new Point(45, 95);
            radioButton7.Name = "radioButton7";
            radioButton7.Size = new Size(38, 19);
            radioButton7.TabIndex = 19;
            radioButton7.TabStop = true;
            radioButton7.Text = "Év";
            radioButton7.UseVisualStyleBackColor = true;
            radioButton7.CheckedChanged += radioButtons_CheckdChanged;
            // 
            // label12
            // 
            label12.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label12.ForeColor = Color.White;
            label12.Location = new Point(45, 115);
            label12.Name = "label12";
            label12.Size = new Size(63, 25);
            label12.TabIndex = 20;
            label12.Text = "label12";
            label12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label13.ForeColor = Color.White;
            label13.Location = new Point(585, 159);
            label13.Name = "label13";
            label13.Size = new Size(60, 20);
            label13.TabIndex = 21;
            label13.Text = "label13";
            // 
            // button3
            // 
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.Location = new Point(265, 186);
            button3.Name = "button3";
            button3.Size = new Size(19, 19);
            button3.TabIndex = 22;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Image = (Image)resources.GetObject("button4.Image");
            button4.Location = new Point(565, 186);
            button4.Name = "button4";
            button4.Size = new Size(19, 19);
            button4.TabIndex = 24;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Image = (Image)resources.GetObject("button5.Image");
            button5.Location = new Point(965, 186);
            button5.Name = "button5";
            button5.Size = new Size(19, 19);
            button5.TabIndex = 25;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // timer1
            // 
            timer1.Interval = 500;
            timer1.Tick += timer1_Tick;
            // 
            // UC_Report
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(radioButton7);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(radioButton6);
            Controls.Add(radioButton5);
            Controls.Add(radioButton4);
            Controls.Add(radioButton3);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(button2);
            Controls.Add(dataGridView1);
            Controls.Add(pdTbutt1);
            Controls.Add(comboBox1);
            Name = "UC_Report";
            Size = new Size(1898, 936);
            Load += UC_Report_Load;
            Click += UC_Report_Click;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private PDT.PDTbutt pdTbutt1;
        private DataGridView dataGridView1;
        private Button button2;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private RadioButton radioButton5;
        private RadioButton radioButton6;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private RadioButton radioButton7;
        private Label label12;
        private Label label13;
        private Button button3;
        private UC_ReportSearch uC_ReportSearch1;
        private Button button4;
        private Button button5;
        private System.Windows.Forms.Timer timer1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
    }
}
