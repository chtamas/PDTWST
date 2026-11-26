using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Oracle.ManagedDataAccess.Client;

namespace PDTWST
{
    public partial class Form2_PersonView : Form
    {
        private const int startYear = 2025;
        private const string ineffProjectToken = "/0";

        // Az eredeti vállalati környezetben több különböző projektszám azonosítja az indirekt ineffektív tevékenységeket. Ezek adatvédelmi okokból egységes demonstrációs projektszámra lettek cserélve.
        private const string indirectIneffProject = "T/12/345-67-89-10-11-12";

        private float OsszesOrak = 0;
        private float OsszesIneffOrak = 0;
        private float NemIneff = 0;

        private readonly List<string> listYears = new List<string>();
        private readonly List<string> lfullName = new List<string>();
        private readonly List<string> luserID = new List<string>();

        private readonly NumberFormatInfo nfi = new NumberFormatInfo();
        private readonly ToolTip toolTip = new ToolTip();

        public Form2_PersonView()
        {
            InitializeComponent();

            Text = "Személyek megtekintése";
            StartPosition = FormStartPosition.CenterParent;

            InitializeCustomComponents();

            nfi.NumberDecimalSeparator = ",";
        }

        private OracleConnection CreateConnection()
        {
            ConnectionString dbConn = new ConnectionString();

            string envVar = Environment.GetEnvironmentVariable("ADMIN");

            OracleConnectionStringBuilder connectionBuilder = new OracleConnectionStringBuilder
            {
                Password = dbConn.Password,
                UserID = dbConn.UserID,
                DataSource = envVar != null ? dbConn.DataSourceOracleClient : dbConn.DataSource
            };

            Debug.WriteLine("DataSource = " + connectionBuilder.DataSource + " envVar = " + envVar);

            return new OracleConnection(connectionBuilder.ConnectionString);
        }

        private void AddParameter(OracleCommand command, string name, string value)
        {
            command.Parameters.Add(name, OracleDbType.Varchar2).Value = value;
        }

        private void Form2_PersoníView_Load(object sender, EventArgs e)
        {
            LoadYears(this, e);

            comboBox2.DataSource = listYears;
            comboBox2.SelectedIndex = comboBox2.FindStringExact(DateTime.Now.Year.ToString());

            InitializeToolTips();
        }

        private void InitializeToolTips()
        {
            toolTip.AutoPopDelay = 10000;
            toolTip.InitialDelay = 100;
            toolTip.ReshowDelay = 5000;
            toolTip.ShowAlways = true;

            toolTip.SetToolTip(comboBox2, "Válaszd ki melyik év adatait szeretnéd lekérdezni.\n\nA kiválasztott év adott személyhez tartozó összes könyvelése lesz a kimutatás alapja");
        }

        private void LoadYears(object sender, EventArgs e)
        {
            int currentYear = DateTime.Now.Year;

            listYears.Clear();

            for (int year = startYear; year <= currentYear; year++)
            {
                listYears.Add(year.ToString());
            }
        }

        private void InitializeCustomComponents()
        {
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            using (OracleConnection con = CreateConnection())
            using (OracleCommand command = con.CreateCommand())
            {
                command.CommandText = "SELECT FIRSTNAME, LASTNAME, OU, EMPLOYEID, USERNAME FROM USERSEC WHERE CUSSEC02 = '1' ORDER BY LASTNAME, FIRSTNAME, EMPLOYEID";

                con.Open();

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (!reader.IsDBNull(3))
                        {
                            string trimmedEmployeeID = reader.GetString(3).TrimStart('0');
                            string fullName = reader.GetString(1) + " " + reader.GetString(0) + " (" + reader.GetString(2) + ") - " + trimmedEmployeeID;

                            lfullName.Add(fullName);
                        }

                        if (!reader.IsDBNull(4))
                        {
                            luserID.Add(reader.GetString(4));
                        }
                    }
                }

                comboBox1.DataSource = lfullName;
                comboBox1.SelectedIndex = -1;
            }
        }

        private void ResetHours()
        {
            OsszesOrak = 0;
            OsszesIneffOrak = 0;
            NemIneff = 0;
        }

        private void ClearResults()
        {
            label5.Text = "0";
            label4.Text = "0";
            label6.Text = "0";

            chart1.Series.Clear();
        }

        private bool IsIneffProject(string projectNumber)
        {
            return projectNumber.Contains(ineffProjectToken) && projectNumber != indirectIneffProject;
        }

        private void LoadPersonHours(string username, string startDate, string endDate)
        {
            using (OracleConnection con = CreateConnection())
            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;
                command.CommandText = "SELECT STUNDEN, PROJNUM FROM WSTBUCHUNG WHERE USERNAME = :username AND PROJNUM <> 'Szabadság' AND PROJNUM <> 'Betegszabadság' AND DATUM BETWEEN :startDate AND :endDate";

                AddParameter(command, "username", username);
                AddParameter(command, "startDate", startDate);
                AddParameter(command, "endDate", endDate);

                con.Open();

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string stunden = reader.GetString(0);
                        string projnum = reader.GetString(1);

                        if (!string.IsNullOrEmpty(stunden) && !string.IsNullOrEmpty(projnum))
                        {
                            float hours = float.Parse(stunden, nfi);

                            if (IsIneffProject(projnum))
                            {
                                OsszesIneffOrak += hours;
                            }
                            else
                            {
                                NemIneff += hours;
                            }

                            OsszesOrak += hours;
                        }
                    }
                }
            }
        }

        private void UpdateResultLabels()
        {
            label5.Text = OsszesOrak.ToString();
            label4.Text = OsszesIneffOrak.ToString();

            if (OsszesIneffOrak != 0)
            {
                double atlag = (OsszesIneffOrak / (double)OsszesOrak) * 100;

                label6.Text = atlag.ToString("0.00") + " %";
            }
            else
            {
                label6.Text = "0%";
            }
        }

        private void UpdateChart()
        {
            chart1.Series.Clear();

            Series series = chart1.Series.Add("Hours");

            series.ChartType = SeriesChartType.Pie;

            series.Points.AddXY("Effektív", NemIneff);
            series.Points.AddXY("Ineffektív", OsszesIneffOrak);

            series["PieLabelStyle"] = "Outside";
            series["PieStartAngle"] = "270";

            series.Points[0].Color = Color.SeaGreen;
            series.Points[1].Color = Color.IndianRed;

            float totalHours = NemIneff + OsszesIneffOrak;

            series.Points[0].Label = string.Format("{0} ({1:P1})", NemIneff, (double)NemIneff / totalHours);
            series.Points[1].Label = string.Format("{0} ({1:P1})", OsszesIneffOrak, (double)OsszesIneffOrak / totalHours);

            chart1.Legends.Clear();

            Legend legend = chart1.Legends.Add("Default");

            legend.Docking = Docking.Bottom;
            legend.Alignment = StringAlignment.Center;
            legend.BackColor = Color.DarkGray;
            legend.ForeColor = Color.White;
            legend.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold);

            series.Legend = "Default";

            series.LabelForeColor = Color.White;
            series.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold);

            series.Points[0].LegendText = "Effektív";
            series.Points[1].LegendText = "Ineffektív";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetHours();

            if (comboBox1.SelectedIndex == -1)
            {
                ClearResults();
                return;
            }

            string username = luserID[comboBox1.SelectedIndex];

            string startDate = comboBox2.Text + "0101";
            string endDate = comboBox2.Text + "1231";

            LoadPersonHours(username, startDate, endDate);

            UpdateResultLabels();
            UpdateChart();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1_SelectedIndexChanged(this, e);
        }
    }
}