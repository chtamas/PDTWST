using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Oracle.ManagedDataAccess.Client;

namespace PDTWST
{
    public partial class UC_SollIst : UserControl
    {
        private readonly List<string> ProjnumList = new List<string>();
        private readonly List<string> MotornumList = new List<string>();
        private readonly ToolTip toolTip = new ToolTip();
        private readonly NumberFormatInfo nfi = new NumberFormatInfo();

        private float projekreKonyveltOrak = 0;
        private float projektSoll = 0;
        private int WichOneToRefresh = 0;

        public UC_SollIst()
        {
            nfi.NumberDecimalSeparator = ",";

            InitializeComponent();
            LoadChart();

            label13.Visible = false;
            label5.Visible = false;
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

        private void UCSollIst_Load(object sender, EventArgs e)
        {
            InitializeCustomComponents();

            label1.Visible = false;

            comboBox1.Enabled = false;
            comboBox1.Visible = false;

            pdTbutt3.Enabled = false;
            pdTbutt3.Visible = false;

            InitializeToolTips();
        }

        private void InitializeToolTips()
        {
            toolTip.AutoPopDelay = 10000;
            toolTip.InitialDelay = 100;
            toolTip.ReshowDelay = 5000;
            toolTip.ShowAlways = true;

            toolTip.SetToolTip(comboBox2, "Válaszd ki, hogy melyik projektszámot szeretnéd megtekinteni");
            toolTip.SetToolTip(pdTbutt1, "A kiválasztott projektszámra tudsz rákeresni");
        }

        private DataTable CreateBookingTable()
        {
            DataTable table = new DataTable();

            table.Columns.Add("Név", typeof(string));
            table.Columns.Add("Dátum", typeof(string));
            table.Columns.Add("Óra", typeof(string));
            table.Columns.Add("Tevékenység", typeof(string));
            table.Columns.Add("Megjegyzés", typeof(string));

            return table;
        }

        private void InitializeCustomComponents()
        {
            dataGridView1.DataSource = CreateBookingTable();

            using (OracleConnection con = CreateConnection())
            {
                con.Open();

                ProjnumList.Clear();
                ProjnumList.AddRange(LoadProjectNumbers(con));

                comboBox2.DataSource = ProjnumList;

                MotornumList.Clear();
                LoadMotorNumbers(con, ProjnumList);

                comboBox1.DataSource = MotornumList;
            }

            ConfigureDataGridView(true);

            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;

            InitializeAutoComplete();
        }

        private List<string> LoadProjectNumbers(OracleConnection con)
        {
            List<string> projects = new List<string>();
            HashSet<string> uniqueProjects = new HashSet<string>();

            using (OracleCommand command = con.CreateCommand())
            {
                command.CommandText = "SELECT DISTINCT B.PROJNUM FROM WSTBUCHUNG B INNER JOIN PLANUNGSTABELLE P ON B.PROJNUM = P.PROJNR WHERE P.WSTSOLL > 0 ORDER BY B.PROJNUM";

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string projectNumber = reader["PROJNUM"].ToString();

                        if (uniqueProjects.Add(projectNumber))
                        {
                            projects.Add(projectNumber);
                        }
                    }
                }
            }

            return projects;
        }

        private void LoadMotorNumbers(OracleConnection con, List<string> projects)
        {
            if (projects.Count == 0)
            {
                return;
            }

            Dictionary<string, List<string>> motorsByProject = new Dictionary<string, List<string>>();

            for (int startIndex = 0; startIndex < projects.Count; startIndex += 900)
            {
                using (OracleCommand command = con.CreateCommand())
                {
                    command.BindByName = true;

                    List<string> parameterNames = new List<string>();

                    int endIndex = Math.Min(startIndex + 900, projects.Count);

                    for (int i = startIndex; i < endIndex; i++)
                    {
                        string parameterName = "project" + i;

                        parameterNames.Add(":" + parameterName);

                        AddParameter(command, parameterName, projects[i]);
                    }

                    command.CommandText = "SELECT PROJNR, MOTNR FROM PLANUNGSTABELLE WHERE PROJNR IN (" + string.Join(", ", parameterNames) + ")";

                    using (OracleDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string projectNumber = reader["PROJNR"].ToString();
                            string motorNumber = reader["MOTNR"].ToString();

                            if (!motorsByProject.TryGetValue(projectNumber, out List<string> motors))
                            {
                                motors = new List<string>();

                                motorsByProject.Add(projectNumber, motors);
                            }

                            motors.Add(motorNumber);
                        }
                    }
                }
            }

            foreach (string projectNumber in projects)
            {
                if (motorsByProject.TryGetValue(projectNumber, out List<string> motors))
                {
                    MotornumList.AddRange(motors);
                }
            }
        }

        private void InitializeAutoComplete()
        {
            AutoCompleteStringCollection collection = new AutoCompleteStringCollection();

            collection.AddRange(ProjnumList.ToArray());

            comboBox2.AutoCompleteCustomSource = collection;
            comboBox2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox2.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

        private void ConfigureDataGridView(bool initialConfiguration)
        {
            DataGridView dgv = dataGridView1;

            int[] columnWidths = { 270, 140, 70, 200 };

            for (int i = 0; i < columnWidths.Length; i++)
            {
                dgv.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgv.Columns[i].Width = columnWidths[i];
            }

            dgv.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgv.ReadOnly = true;
            dgv.DefaultCellStyle.SelectionBackColor = Color.AntiqueWhite;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgv.EnableHeadersVisualStyles = false;
            dgv.AllowUserToAddRows = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkRed;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 13F, FontStyle.Bold);
            dgv.RowsDefaultCellStyle.Font = new Font("Arial", 11F, FontStyle.Regular);

            if (initialConfiguration)
            {
                dgv.Columns[2].DefaultCellStyle.Format = "yyyy.MM.dd";
            }
            else
            {
                dgv.Columns[1].DefaultCellStyle.Format = "yyyy. MM. dd";
            }

            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.GridColor = Color.Black;

            dgv.Sort(dgv.Columns[0], ListSortDirection.Ascending);
        }

        private void LoadChart()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            ChartArea chartArea = new ChartArea();

            chart1.ChartAreas.Add(chartArea);

            Series series = chart1.Series.Add("adatok");

            series.ChartType = SeriesChartType.Column;

            DataPoint sollPoint = new DataPoint(1, projektSoll);
            sollPoint.Color = Color.DarkSeaGreen;

            DataPoint istPoint = new DataPoint(2, projekreKonyveltOrak);
            istPoint.Color = Color.LightSkyBlue;

            series.Points.Add(sollPoint);
            series.Points.Add(istPoint);

            chartArea.AxisX.Title = "Soll / Ist ";
            chartArea.AxisY.Title = "Értékek";

            ConfigureChartAxis(chartArea.AxisX);
            ConfigureChartAxis(chartArea.AxisY);

            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.LabelStyle.Angle = 0;
            chartArea.AxisX.LabelStyle.IsEndLabelVisible = true;

            chart1.BackColor = Color.FromArgb(50, 50, 50);

            chart1.Invalidate();
            chart1.Update();
        }

        private void ConfigureChartAxis(Axis axis)
        {
            axis.TitleAlignment = StringAlignment.Center;
            axis.TitleFont = new Font("Segoe UI", 10, FontStyle.Bold);
            axis.TitleForeColor = Color.Orange;

            axis.MajorGrid.LineColor = Color.LightGray;
            axis.MajorTickMark.LineColor = Color.White;

            axis.LabelStyle.ForeColor = Color.White;
            axis.LineColor = Color.White;
        }

        private string LoadPlanningValue(OracleConnection con, string query, string parameterName, string parameterValue)
        {
            string result = "";

            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;
                command.CommandText = query;

                AddParameter(command, parameterName, parameterValue);

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result = reader.GetValue(0).ToString();
                    }
                }
            }

            return result;
        }

        private DataTable LoadProjectBookings(OracleConnection con, string projectNumber)
        {
            DataTable table = CreateBookingTable();

            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;
                command.CommandText = "SELECT B.DATUM, B.STUNDEN, B.AKTIVITAET, B.BEMERKUNG, U.USERNAME AS MATCHED_USERNAME, U.LASTNAME, U.FIRSTNAME, U.OU, U.EMPLOYEID FROM WSTBUCHUNG B LEFT JOIN USERSEC U ON B.USERNAME = U.USERNAME WHERE B.PROJNUM = :projnum";

                AddParameter(command, "projnum", projectNumber);

                table.BeginLoadData();

                try
                {
                    using (OracleDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DataRow row = table.NewRow();

                            if (reader["MATCHED_USERNAME"] != DBNull.Value)
                            {
                                row["Név"] = $"{reader["LASTNAME"]} {reader["FIRSTNAME"]} ({reader["OU"]}) - {reader["EMPLOYEID"].ToString().TrimStart('0')}";
                            }

                            DateTime datum = DateTime.ParseExact(reader["DATUM"].ToString(), "yyyyMMdd", null);

                            row["Dátum"] = datum.ToString("yyyy. MM. dd");
                            row["Óra"] = reader["STUNDEN"];
                            row["Tevékenység"] = reader["AKTIVITAET"];
                            row["Megjegyzés"] = reader["BEMERKUNG"];

                            table.Rows.Add(row);
                        }
                    }
                }
                finally
                {
                    table.EndLoadData();
                }
            }

            return table;
        }

        private float LoadHourSum(OracleConnection con, string query, string projectNumber, bool useNumberFormat)
        {
            float totalHours = 0;

            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;
                command.CommandText = query;

                AddParameter(command, "projnum", projectNumber);

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                        {
                            string value = reader.GetString(0);

                            totalHours += useNumberFormat ? float.Parse(value, nfi) : float.Parse(value);
                        }
                    }
                }
            }

            return totalHours;
        }

        private void LoadProjectHours(OracleConnection con, string projectNumber, bool useNumberFormat)
        {
            projekreKonyveltOrak = LoadHourSum(con, "SELECT STUNDEN FROM WSTBUCHUNG WHERE PROJNUM LIKE :projnum", projectNumber, useNumberFormat);

            projektSoll = LoadHourSum(con, "SELECT WSTSOLL FROM PLANUNGSTABELLE WHERE PROJNR LIKE :projnum", projectNumber, useNumberFormat);
        }

        private void UpdateHourLabels()
        {
            if (comboBox2.Text == "Betegszabadság" || comboBox2.Text == "Szabadság" || comboBox2.Text == "Külső Projekt")
            {
                label7.Text = "0";
                label6.Text = "0";
            }
            else
            {
                label7.Text = projekreKonyveltOrak.ToString();
                label6.Text = projektSoll.ToString() != "-1" ? projektSoll.ToString() : "N/A";
            }
        }

        private void pdTbutt2_Click(object sender, EventArgs e)
        {
            if (WichOneToRefresh == 2)
            {
                pdTbutt3_Click(null, e);
            }
            else
            {
                pdTbutt1_Click(null, e);
            }

            LoadChart();
        }

        private void pdTbutt1_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = -1;

            WichOneToRefresh = 1;

            label5.Visible = true;
            label13.Visible = true;

            projekreKonyveltOrak = 0;
            projektSoll = 0;

            string selectedProjnum = comboBox2.Text;

            using (OracleConnection con = CreateConnection())
            {
                con.Open();

                string selectedMotnum = LoadPlanningValue(con, "SELECT MOTNR FROM PLANUNGSTABELLE WHERE PROJNR = :projnum", "projnum", selectedProjnum);

                label5.Text = selectedProjnum + "   (" + selectedMotnum + ")";
                label5.Visible = true;
                label5.Enabled = true;
                label5.ForeColor = Color.White;

                dataGridView1.DataSource = LoadProjectBookings(con, selectedProjnum);

                ConfigureDataGridView(false);

                LoadProjectHours(con, comboBox2.Text, true);
            }

            UpdateHourLabels();
            LoadChart();

            label13.Visible = false;
        }

        private void pdTbutt3_Click(object sender, EventArgs e)
        {
            comboBox2.SelectedIndex = -1;

            WichOneToRefresh = 2;

            projekreKonyveltOrak = 0;
            projektSoll = 0;

            label13.Visible = true;
            label5.Visible = true;

            label1.Text = Environment.UserName;

            using (OracleConnection con = CreateConnection())
            {
                con.Open();

                string selectedProjnum = LoadPlanningValue(con, "SELECT PROJNR FROM PLANUNGSTABELLE WHERE MOTNR = :motnum", "motnum", MotornumList[comboBox1.SelectedIndex]);

                label5.Text = comboBox1.Text + "   (" + selectedProjnum + ")";
                label5.Visible = true;
                label5.ForeColor = Color.White;

                dataGridView1.DataSource = LoadProjectBookings(con, selectedProjnum);

                ConfigureDataGridView(false);

                LoadProjectHours(con, selectedProjnum, false);
            }

            UpdateHourLabels();
            LoadChart();

            label13.Visible = false;
        }
    }
}