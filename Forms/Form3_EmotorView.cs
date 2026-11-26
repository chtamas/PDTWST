using System;
using System.Windows.Forms;

namespace PDTWST
{
    public partial class Form3_EmotorView : Form
    {
        private readonly int _mode;
        private readonly string data1;
        private readonly string data2;
        private readonly string data3;

        public Form3_EmotorView(int mode, string input1, string input2, string input3)
        {
            InitializeComponent();

            _mode = mode;
            data1 = input1;
            data2 = input2;
            data3 = input3;
        }

        private void Form3_EmotorView_Load(object sender, EventArgs e)
        {
            UC_EmotOilchange uC_Oilchange = new UC_EmotOilchange(data1, data2, data3, _mode);

            panel1.Controls.Clear();
            panel1.Controls.Add(uC_Oilchange);
        }
    }
}