namespace PDTWST
{
    partial class UC_ReportSearch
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button1 = new Button();
            checkedListBox1 = new CheckedListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 9);
            label1.Name = "label1";
            label1.Size = new Size(196, 23);
            label1.TabIndex = 0;
            label1.Text = "Rendezés (A-Z)";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.MouseLeave += label1_MouseLeave;
            label1.MouseHover += label1_MouseHover;
            // 
            // label2
            // 
            label2.ForeColor = Color.White;
            label2.Location = new Point(3, 32);
            label2.Name = "label2";
            label2.Size = new Size(196, 23);
            label2.TabIndex = 1;
            label2.Text = "Rendezés (Z-A)";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            label2.MouseLeave += label2_MouseLeave;
            label2.MouseHover += label2_MouseHover;
            // 
            // label3
            // 
            label3.ForeColor = Color.White;
            label3.Location = new Point(3, 55);
            label3.Name = "label3";
            label3.Size = new Size(196, 23);
            label3.TabIndex = 2;
            label3.Text = "Összes kijelölése";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            label3.Click += label3_Click;
            label3.MouseLeave += label3_MouseLeave;
            label3.MouseHover += label3_MouseHover;
            // 
            // label4
            // 
            label4.ForeColor = Color.White;
            label4.Location = new Point(3, 78);
            label4.Name = "label4";
            label4.Size = new Size(196, 23);
            label4.TabIndex = 3;
            label4.Text = "Összes kijelölés törlése";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            label4.Click += label4_Click;
            label4.MouseLeave += label4_MouseLeave;
            label4.MouseHover += label4_MouseHover;
            // 
            // label5
            // 
            label5.ForeColor = Color.White;
            label5.Location = new Point(3, 101);
            label5.Name = "label5";
            label5.Size = new Size(196, 23);
            label5.TabIndex = 4;
            label5.Text = "Kijelölés megfordítása";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            label5.Click += label5_Click;
            label5.MouseLeave += label5_MouseLeave;
            label5.MouseHover += label5_MouseHover;
            // 
            // button1
            // 
            button1.Location = new Point(3, 280);
            button1.Name = "button1";
            button1.Size = new Size(49, 23);
            button1.TabIndex = 5;
            button1.Text = "Szűrés";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(3, 127);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(196, 148);
            checkedListBox1.TabIndex = 6;
            // 
            // UC_ReportSearch
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            Controls.Add(checkedListBox1);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UC_ReportSearch";
            Size = new Size(202, 308);
            Load += UC_ReportSearch_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button1;
        private CheckedListBox checkedListBox1;
    }
}
