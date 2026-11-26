using System;
using System.Diagnostics;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace PDTWST
{
    public partial class UC_EmotOilchange : UserControl
    {
        private readonly string data1;
        private readonly string data2;
        private readonly string data3;
        private readonly int _mode;

        private const int maxCommentLength = 255;
        private const int minCommentLength = 20;

        private readonly ToolTip toolTip = new ToolTip();

        public UC_EmotOilchange(string input1, string input2, string input3, int mode)
        {
            InitializeComponent();

            richTextBox1.MaxLength = maxCommentLength;

            data1 = input1;
            data2 = input2;
            data3 = input3;
            _mode = mode;

            switch (_mode)
            {
                case 1:
                    label4.Text = "Olajcsere";
                    break;

                case 2:
                    label4.Text = "Szervíz";
                    break;
            }
        }

        private OracleConnection CreateConnection()
        {
            ConnectionString dbConn = new ConnectionString();

            OracleConnectionStringBuilder connectionBuilder = new OracleConnectionStringBuilder
            {
                Password = dbConn.Password,
                UserID = dbConn.UserID,
                DataSource = Environment.GetEnvironmentVariable("ADMIN") != null ? dbConn.DataSourceOracleClient : dbConn.DataSource
            };

            return new OracleConnection(connectionBuilder.ConnectionString);
        }

        private void AddParameter(OracleCommand command, string name, string value)
        {
            command.Parameters.Add(name, OracleDbType.Varchar2).Value = value;
        }

        private string GetMaintenancePrefix()
        {
            switch (_mode)
            {
                case 1:
                    return "olajcsere: ";

                case 2:
                    return "szerviz: ";

                default:
                    return string.Empty;
            }
        }

        private void CloseParentForm()
        {
            FindForm()?.Close();
        }

        private void pdTbutt2_Click(object sender, EventArgs e)
        {
            CloseParentForm();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            int currentLength = richTextBox1.Text.Length;

            label3.Text = $"{currentLength} / {maxCommentLength}";

            pdTbutt1.Enabled = currentLength > minCommentLength;
        }

        private void InsertMaintenanceLog(string date, string prefix)
        {
            using (OracleConnection con = CreateConnection())
            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;

                command.CommandText = "INSERT INTO KOMPONENTLOG (TYP, SERIALNUMBER, DATUM, DATA1, DATA2, DATA3, DATA4) VALUES ('1', :serialnumber, :datum, :data1, :data2, :data3, :data4)";

                AddParameter(command, "serialnumber", data3);
                AddParameter(command, "datum", date);
                AddParameter(command, "data1", data1);
                AddParameter(command, "data2", data2);
                AddParameter(command, "data3", prefix + richTextBox1.Text);
                AddParameter(command, "data4", Environment.UserName.ToLower());

                con.Open();

                command.ExecuteNonQuery();
            }
        }

        private void pdTbutt1_Click(object sender, EventArgs e)
        {
            string OilOrServ = GetMaintenancePrefix();

            if (richTextBox1.Text == "")
            {
                return;
            }

            DateTime selectedDate = dateTimePicker1.Value;

            string date = selectedDate.Year.ToString() + selectedDate.Month.ToString("00") + selectedDate.Day.ToString("00");

            Debug.WriteLine("adatok: " + data3 + " dátum: " + date + " - " + OilOrServ + richTextBox1.Text + " - bal: " + data1 + " - jobb: " + data2);

            string message = $"Biztosan fel akarod tölteni ezeket az adatokat?\n\n\nKomponens azonosító: {data3}\n\nDátum: {date}\n\nFutásidő bal oldalon: {data1}\n\nFutásidő jobb oldalon: {data2}\n\nMegjegyzés: {richTextBox1.Text}";

            DialogResult dr = MessageBox.Show(message, "Megerősítés", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                InsertMaintenanceLog(date, OilOrServ);
            }

            CloseParentForm();
        }

        private void UC_EmotOilchange_Load(object sender, EventArgs e)
        {
            pdTbutt1.Enabled = false;

            toolTip.AutoPopDelay = 10000;
            toolTip.InitialDelay = 100;
            toolTip.ReshowDelay = 5000;
            toolTip.ShowAlways = true;

            toolTip.SetToolTip(pdTbutt1, "Minimum 20 karakteres megjegyzés megadása kötelező");
        }
    }
}