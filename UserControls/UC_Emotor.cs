using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Oracle.ManagedDataAccess.Client;

namespace PDTWST
{
    public partial class UC_Emotor : UserControl
    {
        private readonly List<string> lSerialnumber = new List<string>();

        private readonly List<string> lSERIALNUMBERForDGV = new List<string>();
        private readonly List<string> lDATUMForDGV = new List<string>();
        private readonly List<string> lDATA1ForDGV = new List<string>();
        private readonly List<string> lDATA2ForDGV = new List<string>();
        private readonly List<string> lDATA3ForDGV = new List<string>();

        private readonly List<DateTime> lDATUMForChart = new List<DateTime>();
        private readonly List<double> lDATA1ForChart = new List<double>();
        private readonly List<double> lDATA2ForChart = new List<double>();

        private string service = string.Empty;
        private bool init = false;
        private string dbData1 = string.Empty;
        private string dbData2 = string.Empty;

        private string connectionString;

        public UC_Emotor()
        {
            InitializeComponent();
        }

        private void UC_Emotor_Load(object sender, EventArgs e)
        {
            InitConnection();
            SerialNumber_ComboBox_Data();
            DGV_Load();

            init = true;

            chart2.Visible = false;
            chart1.Size = new Size(991, 550);
        }

        private void DGV_Load()
        {
            DataGridView dgv = dataGridView1;

            int[] columnWidths = { 200, 100, 120, 130 };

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
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkRed;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11F, FontStyle.Bold);
            dgv.RowsDefaultCellStyle.Font = new Font("Arial", 11F, FontStyle.Regular);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.GridColor = Color.Black;
            dgv.AllowUserToAddRows = false;

            foreach (DataGridViewColumn column in dgv.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void ConfigureChartAxis(Axis axis, float fontSize)
        {
            axis.MajorGrid.LineColor = Color.FromArgb(235, 235, 235);
            axis.LineColor = Color.FromArgb(200, 200, 200);
            axis.MajorTickMark.LineColor = Color.White;

            axis.LabelStyle.ForeColor = Color.FromArgb(220, 220, 220);
            axis.LabelStyle.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
        }

        private Series CreateChartSeries(string name, Color color)
        {
            Series series = new Series(name)
            {
                ChartType = SeriesChartType.Line,
                Color = color,
                BorderWidth = 4,
                XValueType = ChartValueType.DateTime,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 9,
                MarkerColor = color,
                LabelForeColor = Color.FromArgb(50, 50, 50),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ToolTip = "Dátum: [#VALX{yyyy. MM. dd.}] Érték: [#VALY]"
            };

            series["LineTension"] = "0.4";
            series["LabelStyle"] = "Top";

            series.SmartLabelStyle.Enabled = true;
            series.SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.No;

            return series;
        }

        private Legend CreateChartLegend()
        {
            Legend legend = new Legend("MainLegend");

            legend.Position.Auto = false;
            legend.Position = new ElementPosition(75, 0, 24, 8);

            legend.BackColor = Color.FromArgb(50, 50, 50);
            legend.BackGradientStyle = GradientStyle.None;
            legend.ForeColor = Color.White;
            legend.Font = new Font("Segoe UI", 9, FontStyle.Regular);

            legend.BorderColor = Color.FromArgb(80, 80, 80);
            legend.BorderWidth = 1;

            return legend;
        }

        private void Chart1_Load()
        {
            if (lDATUMForChart.Count != lDATA1ForChart.Count || lDATUMForChart.Count != lDATA2ForChart.Count)
            {
                MessageBox.Show("A listák hossza nem egyezik meg!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Legends.Clear();

            ChartArea chartArea = new ChartArea("MainArea");

            chart1.ChartAreas.Add(chartArea);

            chart1.BackColor = Color.FromArgb(50, 50, 50);
            chartArea.BackColor = Color.White;

            chartArea.AxisX.LabelStyle.Format = "yyyy. MM. dd.";
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.IntervalType = DateTimeIntervalType.Days;

            ConfigureChartAxis(chartArea.AxisX, 8f);
            ConfigureChartAxis(chartArea.AxisY, 10f);

            chartArea.AxisY.Title = "Futásidő [óra]";
            chartArea.AxisY.TitleAlignment = StringAlignment.Center;
            chartArea.AxisY.TitleFont = new Font("Segoe UI", 10, FontStyle.Bold);
            chartArea.AxisY.TitleForeColor = Color.Orange;

            Series series1 = CreateChartSeries("Bal felépítés", Color.FromArgb(0, 120, 215));
            Series series2 = CreateChartSeries("Jobb felépítés", Color.FromArgb(232, 17, 35));

            for (int i = 0; i < lDATUMForChart.Count; i++)
            {
                if (lDATA3ForDGV[i] == "-")
                {
                    series1.Points.AddXY(lDATUMForChart[i], lDATA1ForChart[i]);
                    series2.Points.AddXY(lDATUMForChart[i], lDATA2ForChart[i]);
                }
            }

            const int maxLabels = 25;

            int pointCount = series1.Points.Count;
            int step = pointCount > maxLabels ? (int)Math.Ceiling((double)pointCount / maxLabels) : 1;

            chartArea.AxisX.IntervalType = DateTimeIntervalType.Days;
            chartArea.AxisX.Interval = step;

            chart1.Legends.Add(CreateChartLegend());

            chart1.Series.Add(series1);
            chart1.Series.Add(series2);

            chartArea.Position.Auto = false;
            chartArea.InnerPlotPosition.Auto = false;
            chartArea.Position = new ElementPosition(1, 7, 95, 80);
            chartArea.InnerPlotPosition = new ElementPosition(8, 5, 90, 80);

            chartArea.AxisX.LabelStyle.Angle = 30;

            chartArea.AxisX.IsMarginVisible = true;
            chartArea.AxisY.IsMarginVisible = true;
        }

        private void InitConnection()
        {
            ConnectionString dbConn = new ConnectionString();

            OracleConnectionStringBuilder connectionBuilder = new OracleConnectionStringBuilder
            {
                UserID = dbConn.UserID,
                Password = dbConn.Password,
                DataSource = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ADMIN")) ? dbConn.DataSourceOracleClient : dbConn.DataSource
            };

            connectionString = connectionBuilder.ConnectionString;
        }

        private OracleConnection CreateConnection()
        {
            return new OracleConnection(connectionString);
        }

        private void SerialNumber_ComboBox_Data()
        {
            using (OracleConnection con = CreateConnection())
            using (OracleCommand command = con.CreateCommand())
            {
                command.CommandText = "SELECT SERIALNUMBER FROM KOMPONENT WHERE TYP = '1' ORDER BY SERIALNUMBER";

                con.Open();

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                        {
                            lSerialnumber.Add(reader.GetString(0));
                        }
                    }
                }
            }

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.DataSource = lSerialnumber;
            comboBox1.SelectedIndex = -1;
        }

        private void OpenMotorView(int mode, EventArgs e)
        {
            using (Form3_EmotorView form3 = new Form3_EmotorView(mode, dbData1, dbData2, lSerialnumber[comboBox1.SelectedIndex]))
            {
                form3.Location = new Point(Global.PosX + 400, Global.PosY + 257);
                form3.ShowDialog();

                comboBox1_SelectedIndexChanged(this, e);
            }
        }

        private void pdTbutt1_Click(object sender, EventArgs e)
        {
            OpenMotorView(1, e);
        }

        private void pdTbutt2_Click(object sender, EventArgs e)
        {
            OpenMotorView(2, e);
        }

        private void ClearMotorLists()
        {
            lSERIALNUMBERForDGV.Clear();
            lDATUMForDGV.Clear();
            lDATA1ForDGV.Clear();
            lDATA2ForDGV.Clear();
            lDATA3ForDGV.Clear();

            lDATUMForChart.Clear();
            lDATA1ForChart.Clear();
            lDATA2ForChart.Clear();
        }

        private DataTable CreateMotorTable()
        {
            DataTable table = new DataTable();

            table.Columns.Add("Szériaszám", typeof(string));
            table.Columns.Add("Dátum", typeof(string));
            table.Columns.Add("Futásidő bal", typeof(string));
            table.Columns.Add("Futásidő jobb", typeof(string));
            table.Columns.Add("Megjegyzés", typeof(string));

            return table;
        }

        private string FormatRuntime(TimeSpan time)
        {
            return time.Days.ToString() + " nap " + time.Hours.ToString() + " óra " + time.Minutes.ToString() + " perc";
        }

        private void UpdateRuntime(string value, Label runtimeLabel, Label totalHoursLabel, ref TimeSpan runtime, ref string databaseValue)
        {
            if (value == "0")
            {
                runtimeLabel.Text = "---";
                totalHoursLabel.Text = "---";
            }
            else
            {
                runtime = CalculateTime(value);

                runtimeLabel.Text = FormatRuntime(runtime);
                totalHoursLabel.Text = runtime.TotalHours.ToString("0.0") + " óra";

                databaseValue = value;
            }
        }

        private void UpdateServiceInformation(string raw)
        {
            string[] parts = raw.Split('|');

            if (parts.Length >= 4)
            {
                label21.Text = parts[0];
                label22.Text = parts[1];
                label23.Text = parts[2];
                label24.Text = parts[3];
                label26.Text = parts[4] + " óra";

                service = parts[4];
            }
            else
            {
                label21.Text = "---";
                label22.Text = "---";
                label23.Text = "---";
                label24.Text = "---";
                label26.Text = "---";
            }
        }

        private void LoadMotorInformation(OracleConnection con, string serialnumber, ref TimeSpan ts1, ref TimeSpan ts2)
        {
            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;
                command.CommandText = "SELECT DATA1, DATA2, DATA3, DATA4 FROM KOMPONENT WHERE SERIALNUMBER = :serial";

                command.Parameters.Add("serial", OracleDbType.Varchar2).Value = serialnumber;

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                        {
                            UpdateRuntime(reader.GetString(0), label17, label19, ref ts1, ref dbData1);
                        }

                        if (!reader.IsDBNull(1))
                        {
                            UpdateRuntime(reader.GetString(1), label18, label20, ref ts2, ref dbData2);
                        }

                        if (!reader.IsDBNull(2))
                        {
                            string value = reader.GetString(2);

                            label3.Text = value == "-" || value == "0" ? "Nincs használatban" : value;
                        }

                        if (!reader.IsDBNull(3))
                        {
                            UpdateServiceInformation(reader.GetString(3));
                        }
                    }
                }
            }
        }

        private string GetStringOrDefault(OracleDataReader reader, int index)
        {
            return reader.IsDBNull(index) ? "-" : reader.GetString(index);
        }

        private string FormatDatabaseDate(string value)
        {
            return value.Substring(0, 4) + "." + value.Substring(4, 2) + "." + value.Substring(6, 2) + ".";
        }

        private void LoadMotorHistory(OracleConnection con, string serialnumber)
        {
            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;
                command.CommandText = "SELECT SERIALNUMBER, DATUM, DATA1, DATA2, DATA3 FROM KOMPONENTLOG WHERE TYP = '1' AND SERIALNUMBER = :serial ORDER BY DATUM DESC";

                command.Parameters.Add("serial", OracleDbType.Varchar2).Value = serialnumber;

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string serial = GetStringOrDefault(reader, 0);
                        string date = GetStringOrDefault(reader, 1);
                        string data1 = GetStringOrDefault(reader, 2);
                        string data2 = GetStringOrDefault(reader, 3);
                        string data3 = GetStringOrDefault(reader, 4);

                        lSERIALNUMBERForDGV.Add(serial);
                        lDATUMForDGV.Add(reader.IsDBNull(1) ? "-" : FormatDatabaseDate(date));
                        lDATA1ForDGV.Add(data1);
                        lDATA2ForDGV.Add(data2);
                        lDATA3ForDGV.Add(data3);

                        lDATUMForChart.Add(DateTime.ParseExact(date, "yyyyMMdd", CultureInfo.InvariantCulture));
                        lDATA1ForChart.Add(CalculateTime(data1.Contains(".") ? data1 : data1 + ".0").TotalHours);
                        lDATA2ForChart.Add(CalculateTime(data2.Contains(".") ? data2 : data2 + ".0").TotalHours);
                    }
                }
            }
        }

        private string FormatHistoryComment(string value)
        {
            if (value.Contains("olajcsere"))
            {
                value = value.Replace("olajcsere:", "");
            }

            if (value.Contains("szerviz"))
            {
                value = value.Replace("szerviz:", "");
            }

            return value;
        }

        private void PopulateMotorTable(DataTable table)
        {
            table.BeginLoadData();

            try
            {
                for (int i = 0; i < lDATA3ForDGV.Count; i++)
                {
                    string comment = FormatHistoryComment(lDATA3ForDGV[i]);

                    table.Rows.Add(lSERIALNUMBERForDGV[i], lDATUMForDGV[i], lDATA1ForDGV[i], lDATA2ForDGV[i], comment);
                }
            }
            finally
            {
                table.EndLoadData();
            }
        }

        private void ClearMotorInformation()
        {
            Label[] labels = { label3, label17, label18, label19, label20, label21, label22, label23, label24, label26 };

            foreach (Label label in labels)
            {
                label.Text = "---";
            }

            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
        }

        private void UpdateMaintenanceButtons()
        {
            bool enabled = comboBox1.Text != "";

            pdTbutt1.Enabled = enabled;
            pdTbutt2.Enabled = enabled;
        }

        private void UpdateMaintenanceInformation(TimeSpan ts1, TimeSpan ts2)
        {
            TimeSpan ts3 = CalculateTime(service + ".0");
            TimeSpan totalRuntime = ts1 + ts2;

            label28.Text = FormatRuntime(totalRuntime);
            label29.Text = totalRuntime.TotalHours.ToString("0.0") + " óra";

            string oilLeft = string.Empty;
            string oilRight = string.Empty;

            for (int i = 0; i < lDATA3ForDGV.Count; i++)
            {
                if (lDATA3ForDGV[i].Contains("olajcsere"))
                {
                    oilLeft = lDATA1ForDGV[i];
                    oilRight = lDATA2ForDGV[i];

                    break;
                }
            }

            TimeSpan tsOilLeft = CalculateTime(oilLeft);
            TimeSpan tsOilRight = CalculateTime(oilRight);

            TimeSpan nextOilService = (tsOilLeft + tsOilRight + ts3) - totalRuntime;

            label8.Text = nextOilService.TotalHours.ToString("0.0") + " óra futásidő múlva";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearMotorLists();

            DataTable dataTable = CreateMotorTable();

            dataGridView1.DataSource = dataTable;

            string serialnumber = comboBox1.Text;

            TimeSpan ts1 = TimeSpan.Zero;
            TimeSpan ts2 = TimeSpan.Zero;

            if (comboBox1.SelectedIndex != -1 && comboBox1.Text != "")
            {
                using (OracleConnection con = CreateConnection())
                {
                    con.Open();

                    LoadMotorInformation(con, serialnumber, ref ts1, ref ts2);
                    LoadMotorHistory(con, serialnumber);
                }

                PopulateMotorTable(dataTable);

                Chart1_Load();
                FormatDGV(this, e);
            }
            else
            {
                ClearMotorInformation();
            }

            UpdateMaintenanceButtons();

            if (init)
            {
                UpdateMaintenanceInformation(ts1, ts2);
            }
        }

        private void FormatDGV(object sender, EventArgs e)
        {
            if (!init)
            {
                return;
            }

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                string comment = lDATA3ForDGV[i];

                if (comment.Contains("olajcsere:"))
                {
                    DataGridViewCellStyle style = dataGridView1.Rows[i].DefaultCellStyle;

                    style.BackColor = Color.SaddleBrown;
                    style.ForeColor = Color.White;
                }

                if (comment.Contains("szerviz:"))
                {
                    DataGridViewCellStyle style = dataGridView1.Rows[i].DefaultCellStyle;

                    style.BackColor = Color.Green;
                    style.ForeColor = Color.White;
                }
            }
        }

        public TimeSpan CalculateTime(string input)
        {
            Debug.WriteLine("input: " + input);

            string[] data = new string[2];

            if (input != "0")
            {
                int posDecimal = input.IndexOf(".");

                if (posDecimal > 0)
                {
                    int decimalLength = input.Length - posDecimal;

                    if (decimalLength == 2 || decimalLength == 3)
                    {
                        data[0] = input;
                        data[1] = data[0].Substring(posDecimal + 1, input.Length - (posDecimal + 1));
                    }
                    else if (decimalLength > 3)
                    {
                        data[0] = input.Substring(0, posDecimal + 3);
                        data[1] = data[0].Substring(posDecimal + 1, data[0].Length - (posDecimal + 1));
                    }
                }
                else
                {
                    data[0] = input;
                    data[1] = "0";
                }
            }
            else
            {
                data[0] = "0";
                data[1] = "0";
            }

            if (data[0] != "0")
            {
                int egeszresz = int.Parse(data[0].Substring(0, data[0].IndexOf(".")));
                int egeszresznapok = egeszresz / 24;
                int maradek = egeszresz % 24;

                return new TimeSpan(egeszresznapok, maradek, int.Parse(data[1]), 0);
            }

            return TimeSpan.Zero;
        }

        private void chart1_MouseClick(object sender, MouseEventArgs e)
        {
            var results = chart1.HitTest(e.Location.X, e.Location.Y, false, ChartElementType.DataPoint);

            foreach (var result in results)
            {
                if (result.ChartElementType != ChartElementType.DataPoint)
                {
                    continue;
                }

                DataPoint point = result.Object as DataPoint;

                if (point == null)
                {
                    return;
                }

                DateTime xVal = DateTime.FromOADate(point.XValue);

                for (int i = 0; i < lDATUMForChart.Count; i++)
                {
                    if (lDATUMForChart[i].Date == xVal.Date)
                    {
                        if (i < dataGridView1.Rows.Count)
                        {
                            dataGridView1.ClearSelection();
                            dataGridView1.Rows[i].Selected = true;
                            dataGridView1.FirstDisplayedScrollingRowIndex = i;
                        }

                        break;
                    }
                }
            }
        }
    }
}