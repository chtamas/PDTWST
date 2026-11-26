namespace PDTWST
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox3 = new PictureBox();
            label1 = new Label();
            pdTbutt1 = new PDT.PDTbutt();
            pdTbutt2 = new PDT.PDTbutt();
            pdTbutt4 = new PDT.PDTbutt();
            panel1 = new Panel();
            panel3 = new Panel();
            pdTbutt6 = new PDT.PDTbutt();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            pdTbutt5 = new PDT.PDTbutt();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            pdTbutt8 = new PDT.PDTbutt();
            pdTbutt7 = new PDT.PDTbutt();
            pdTbutt3 = new PDT.PDTbutt();
            label2 = new Label();
            timer2 = new System.Windows.Forms.Timer(components);
            label6 = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(1397, 12);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(30, 30);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 18;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.DarkRed;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.ForeColor = Color.White;
            label1.Location = new Point(1433, 12);
            label1.Name = "label1";
            label1.Size = new Size(329, 31);
            label1.TabIndex = 16;
            label1.Text = "label1";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pdTbutt1
            // 
            pdTbutt1.BackColor = Color.DimGray;
            pdTbutt1.FlatAppearance.BorderSize = 0;
            pdTbutt1.FlatStyle = FlatStyle.Flat;
            pdTbutt1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 238);
            pdTbutt1.ForeColor = Color.White;
            pdTbutt1.Location = new Point(193, 4);
            pdTbutt1.Margin = new Padding(3, 2, 3, 2);
            pdTbutt1.Name = "pdTbutt1";
            pdTbutt1.Size = new Size(180, 46);
            pdTbutt1.TabIndex = 0;
            pdTbutt1.Text = "Megtekintés";
            pdTbutt1.UseVisualStyleBackColor = false;
            pdTbutt1.Click += pdTbutt1_Click;
            // 
            // pdTbutt2
            // 
            pdTbutt2.BackColor = Color.DimGray;
            pdTbutt2.FlatAppearance.BorderSize = 0;
            pdTbutt2.FlatStyle = FlatStyle.Flat;
            pdTbutt2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 238);
            pdTbutt2.ForeColor = Color.White;
            pdTbutt2.Location = new Point(379, 4);
            pdTbutt2.Margin = new Padding(3, 2, 3, 2);
            pdTbutt2.Name = "pdTbutt2";
            pdTbutt2.Size = new Size(180, 46);
            pdTbutt2.TabIndex = 20;
            pdTbutt2.Text = "Soll / Ist";
            pdTbutt2.UseVisualStyleBackColor = false;
            pdTbutt2.Click += pdTbutt2_Click;
            // 
            // pdTbutt4
            // 
            pdTbutt4.BackColor = Color.DimGray;
            pdTbutt4.FlatAppearance.BorderSize = 0;
            pdTbutt4.FlatStyle = FlatStyle.Flat;
            pdTbutt4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 238);
            pdTbutt4.ForeColor = Color.White;
            pdTbutt4.Location = new Point(565, 4);
            pdTbutt4.Margin = new Padding(3, 2, 3, 2);
            pdTbutt4.Name = "pdTbutt4";
            pdTbutt4.Size = new Size(180, 46);
            pdTbutt4.TabIndex = 22;
            pdTbutt4.Text = "Számítások";
            pdTbutt4.UseVisualStyleBackColor = false;
            pdTbutt4.Click += pdTbutt4_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(1, 59);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1898, 936);
            panel1.TabIndex = 23;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(64, 64, 64);
            panel3.Controls.Add(pdTbutt6);
            panel3.Location = new Point(837, 403);
            panel3.Name = "panel3";
            panel3.Size = new Size(225, 61);
            panel3.TabIndex = 2;
            // 
            // pdTbutt6
            // 
            pdTbutt6.BackColor = Color.DarkRed;
            pdTbutt6.FlatAppearance.BorderSize = 0;
            pdTbutt6.FlatStyle = FlatStyle.Flat;
            pdTbutt6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            pdTbutt6.ForeColor = Color.White;
            pdTbutt6.Location = new Point(20, 2);
            pdTbutt6.Margin = new Padding(3, 2, 3, 2);
            pdTbutt6.Name = "pdTbutt6";
            pdTbutt6.Size = new Size(185, 57);
            pdTbutt6.TabIndex = 1;
            pdTbutt6.Text = "Ok";
            pdTbutt6.UseVisualStyleBackColor = false;
            pdTbutt6.Click += pdTbutt6_Click;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label3.ForeColor = Color.DarkRed;
            label3.Location = new Point(0, 307);
            label3.Name = "label3";
            label3.Size = new Size(1895, 93);
            label3.TabIndex = 0;
            label3.Text = ".";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.BackColor = Color.Yellow;
            label4.Font = new Font("Segoe UI", 16.8F, FontStyle.Bold);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(0, 950);
            label4.Name = "label4";
            label4.Size = new Size(1892, 40);
            label4.TabIndex = 3;
            label4.Text = "label4";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DarkOrange;
            label5.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(1597, 13);
            label5.Name = "label5";
            label5.Size = new Size(163, 28);
            label5.TabIndex = 2;
            label5.Text = "Teszt adatbázis!";
            // 
            // pdTbutt5
            // 
            pdTbutt5.BackColor = Color.DimGray;
            pdTbutt5.FlatAppearance.BorderSize = 0;
            pdTbutt5.FlatStyle = FlatStyle.Flat;
            pdTbutt5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 238);
            pdTbutt5.ForeColor = Color.White;
            pdTbutt5.Location = new Point(7, 4);
            pdTbutt5.Margin = new Padding(3, 2, 3, 2);
            pdTbutt5.Name = "pdTbutt5";
            pdTbutt5.Size = new Size(180, 46);
            pdTbutt5.TabIndex = 24;
            pdTbutt5.Text = "Könyvelés";
            pdTbutt5.UseVisualStyleBackColor = false;
            pdTbutt5.Click += pdTbutt5_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Rings_wh_RGB;
            pictureBox1.Location = new Point(1772, 9);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(119, 37);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(35, 36, 37);
            panel2.Controls.Add(pdTbutt8);
            panel2.Controls.Add(pdTbutt7);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(pdTbutt3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(pdTbutt2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pdTbutt5);
            panel2.Controls.Add(pdTbutt1);
            panel2.Controls.Add(pdTbutt4);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(-2, 0);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(1900, 55);
            panel2.TabIndex = 0;
            // 
            // pdTbutt8
            // 
            pdTbutt8.BackColor = Color.DimGray;
            pdTbutt8.FlatAppearance.BorderSize = 0;
            pdTbutt8.FlatStyle = FlatStyle.Flat;
            pdTbutt8.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            pdTbutt8.ForeColor = Color.White;
            pdTbutt8.Location = new Point(1123, 4);
            pdTbutt8.Name = "pdTbutt8";
            pdTbutt8.Size = new Size(180, 46);
            pdTbutt8.TabIndex = 26;
            pdTbutt8.Text = "Komponens";
            pdTbutt8.UseVisualStyleBackColor = false;
            pdTbutt8.Click += pdTbutt8_Click;
            // 
            // pdTbutt7
            // 
            pdTbutt7.BackColor = Color.DimGray;
            pdTbutt7.FlatAppearance.BorderSize = 0;
            pdTbutt7.FlatStyle = FlatStyle.Flat;
            pdTbutt7.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            pdTbutt7.ForeColor = Color.White;
            pdTbutt7.Location = new Point(937, 4);
            pdTbutt7.Name = "pdTbutt7";
            pdTbutt7.Size = new Size(180, 46);
            pdTbutt7.TabIndex = 3;
            pdTbutt7.Text = "Riport";
            pdTbutt7.UseVisualStyleBackColor = false;
            pdTbutt7.Click += pdTbutt7_Click;
            // 
            // pdTbutt3
            // 
            pdTbutt3.BackColor = Color.DimGray;
            pdTbutt3.FlatAppearance.BorderSize = 0;
            pdTbutt3.FlatStyle = FlatStyle.Flat;
            pdTbutt3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            pdTbutt3.ForeColor = Color.White;
            pdTbutt3.Location = new Point(751, 4);
            pdTbutt3.Name = "pdTbutt3";
            pdTbutt3.Size = new Size(180, 46);
            pdTbutt3.TabIndex = 25;
            pdTbutt3.Text = "SAP";
            pdTbutt3.UseVisualStyleBackColor = false;
            pdTbutt3.Click += pdTbutt3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkRed;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label2.ForeColor = Color.White;
            label2.Location = new Point(1600, 18);
            label2.Name = "label2";
            label2.Size = new Size(50, 19);
            label2.TabIndex = 0;
            label2.Text = "label2";
            // 
            // timer2
            // 
            timer2.Enabled = true;
            timer2.Interval = 1000;
            timer2.Tick += timer2_Tick;
            // 
            // label6
            // 
            label6.BackColor = Color.Red;
            label6.Location = new Point(6, 952);
            label6.Name = "label6";
            label6.Size = new Size(200, 35);
            label6.TabIndex = 27;
            label6.Text = "label6";
            // 
            // label7
            // 
            label7.BackColor = Color.Red;
            label7.Location = new Point(1688, 952);
            label7.Name = "label7";
            label7.Size = new Size(200, 35);
            label7.TabIndex = 28;
            label7.Text = "label7";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(1897, 994);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(panel1);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            MaximumSize = new Size(1915, 1053);
            MinimumSize = new Size(1680, 781);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PDTWST";
            Load += Form1_Load;
            LocationChanged += Form1_LocationChanged;
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox pictureBox3;
        private Label label1;
        private PDT.PDTbutt pdTbutt1;
        private PDT.PDTbutt pdTbutt2;
        private PDT.PDTbutt pdTbutt4;
        private Panel panel1;
        private PDT.PDTbutt pdTbutt5;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label label2;
        private Label label3;
        private PDT.PDTbutt pdTbutt6;
        private Label label5;
        private System.Windows.Forms.Timer timer2;
        private Panel panel3;
        private PDT.PDTbutt pdTbutt3;
        private Label label4;
        private Label label6;
        private Label label7;
        private PDT.PDTbutt pdTbutt7;
        private PDT.PDTbutt pdTbutt8;
    }
}
