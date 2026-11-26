using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Oracle.ManagedDataAccess.Client;

namespace PDTWST
{
    public partial class UC_Calculations : UserControl
    {
        private const int startYear = 2025;
        private const int weeksPerGrid = 10;

        // Az eredeti vállalati környezetben több különböző projektszám azonosítja az indirekt ineffektív tevékenységeket. Ezek adatvédelmi okokból egységes demonstrációs projektszámra lettek cserélve.
        private const string indirectIneffProject = "T/12/345-67-89-10-11-12";

        private readonly List<string> listKW = new List<string>();
        private readonly List<string> listYears = new List<string>();
        private readonly List<DateTime> listKWStartDate = new List<DateTime>();

        private readonly List<string> lWSTusernames = new List<string>();
        private readonly List<string> lMBusernames = new List<string>();
        private readonly List<string> lFZGusernames = new List<string>();

        private readonly List<string> WeeksStartDate = new List<string>();
        private readonly List<string> WeeksEndDate = new List<string>();

        private readonly ToolTip toolTip = new ToolTip();

        private bool formInit = false;

        private float OsszesOrak = 0;
        private float OsszesIneffOrak = 0;
        private float OsszesIndIneffOrak = 0;

        private float OsszesOrakWS = 0;
        private float OsszesIneffOrakWS = 0;
        private float OsszesIndIneffOrakWS = 0;

        private float OsszesOrakMB = 0;
        private float OsszesIneffOrakMB = 0;
        private float OsszesIndIneffOrakMB = 0;

        private float OsszesOrakFZG = 0;
        private float OsszesIneffOrakFZG = 0;
        private float OsszesIndIneffOrakFZG = 0;

        private string separatorGood = string.Empty;
        private string separatorBad = string.Empty;

        private sealed class WeeklyHours
        {
            public float TotalHours { get; set; }
            public float IneffHours { get; set; }
        }

        private sealed class BookingHours
        {
            public string Username { get; set; }
            public string ProjectNumber { get; set; }
            public float Hours { get; set; }
            public bool IsIneff { get; set; }
            public bool IsIndirectIneff { get; set; }
        }

        private sealed class DepartmentHours
        {
            public float TotalHours { get; set; }
            public float IneffHours { get; set; }
            public float IndirectIneffHours { get; set; }
        }

        public UC_Calculations()
        {
            InitializeComponent();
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

        private float ParseHours(string value)
        {
            return float.Parse(value.Replace(separatorBad, separatorGood));
        }

        private DataGridView[] GetDataGridViews()
        {
            return new DataGridView[] { dataGridView1, dataGridView2, dataGridView3, dataGridView4, dataGridView5, dataGridView6 };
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

        private void InitializeDecimalSeparators()
        {
            try
            {
                float.Parse("3,5");

                separatorGood = ",";
                separatorBad = ".";

                Debug.WriteLine("vessző");
            }
            catch
            {
                separatorGood = ".";
                separatorBad = ",";

                Debug.WriteLine("pont");
            }
        }

        private void InitializeToolTips()
        {
            toolTip.AutoPopDelay = 10000;
            toolTip.InitialDelay = 100;
            toolTip.ReshowDelay = 5000;
            toolTip.ShowAlways = true;

            toolTip.SetToolTip(comboBox1, "Válaszd ki melyik év adatait szeretnéd lekérdezni");
            toolTip.SetToolTip(comboBox2, "Válaszd ki melyik naptári hét adatait szeretnéd lekérdezni");
            toolTip.SetToolTip(pdTbutt1, "A kiválasztott év és naptári hét pároshoz tartozó adatokat tudod lekérdezni");
            toolTip.SetToolTip(pdTbutt3, "A megnyíló ablakban az egyes kollégák effektivitását tudod lekérdezni");
            toolTip.SetToolTip(pdTbutt2, "A kiválasztott év lekérdezett adatait tudod frissíteni");
        }

        private void UC_Calculations_Load(object sender, EventArgs e)
        {
            label36.Visible = false;
            panel16.Visible = false;

            InitializeDecimalSeparators();

            LoadYears(this, e);

            comboBox1.DataSource = listYears;
            comboBox1.SelectedIndex = comboBox1.FindStringExact(DateTime.Now.Year.ToString());

            formInit = true;

            comboBox1_SelectedIndexChanged(this, e);

            DGV_Data_Upload();
            BindDataToChart();

            progressBar1.Visible = false;

            InitializeToolTips();
        }

        private void ConfigureChartAxis(Axis axis, string title)
        {
            axis.Title = title;
            axis.TitleFont = new Font("Microsoft Sans Serif", 12, FontStyle.Bold);
            axis.TitleForeColor = Color.Orange;

            axis.LabelStyle.ForeColor = Color.White;
            axis.LabelStyle.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);

            axis.MajorGrid.LineColor = Color.LightGray;
        }

        private void BindDataToChart()
        {
            chart1.Series.Clear();

            Series series = new Series("Kumulált érték")
            {
                ChartType = SeriesChartType.Column,
                BorderWidth = 5
            };

            List<float> chartSeries = new List<float>();

            foreach (DataGridView dgv in GetDataGridViews())
            {
                if (dgv.Rows.Count > 1)
                {
                    DataGridViewRow cumulativeRow = dgv.Rows[1];

                    foreach (DataGridViewCell cell in cumulativeRow.Cells)
                    {
                        string cellValue = cell.Value?.ToString() ?? "---";

                        if (cellValue == "---")
                        {
                            chartSeries.Add(0f);
                        }
                        else if (float.TryParse(cellValue.Replace("%", ""), out float result))
                        {
                            chartSeries.Add(result);
                        }
                    }
                }
            }

            Font pointFont = new Font("Microsoft Sans Serif", 7, FontStyle.Bold);

            for (int i = 0; i < chartSeries.Count; i++)
            {
                DataPoint point = new DataPoint(i + 1, chartSeries[i])
                {
                    Label = chartSeries[i].ToString("F2"),
                    Color = Color.DarkRed,
                    Font = pointFont,
                    LabelForeColor = Color.Black
                };

                series.Points.Add(point);
            }

            chart1.Series.Add(series);

            ChartArea chartArea = chart1.ChartAreas[0];

            ConfigureChartAxis(chartArea.AxisX, "Naptári hetek");
            ConfigureChartAxis(chartArea.AxisY, "Kumulált teljesítmény [%]");

            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.Minimum = 1;
            chartArea.AxisX.Maximum = 54;
            chartArea.AxisX.LabelStyle.Interval = 1;
            chartArea.AxisX.MajorGrid.LineWidth = 0;

            chartArea.AxisY.MajorGrid.LineWidth = 1;
            chartArea.AxisY.Maximum = 100;

            series.IsValueShownAsLabel = true;
        }

        private void pdTbutt2_Click(object sender, EventArgs e)
        {
            DGV_Data_Upload();
            BindDataToChart();
        }

        private void CalculateKW(object sender, EventArgs e, string Year)
        {
            int inputYear = int.Parse(Year);

            DateTime firstDayOfYear = new DateTime(inputYear, 1, 1);
            DateTime lastDayOfYear = new DateTime(inputYear, 12, 31);

            comboBox1.Text = inputYear.ToString();

            listKWStartDate.Clear();
            listKWStartDate.Add(firstDayOfYear);

            for (DateTime date = firstDayOfYear.AddDays(1); date <= lastDayOfYear; date = date.AddDays(1))
            {
                if (date.DayOfWeek == DayOfWeek.Monday)
                {
                    listKWStartDate.Add(date);
                }
            }

            DateTime lastKWStart = listKWStartDate[listKWStartDate.Count - 1];

            if ((lastDayOfYear - lastKWStart).Days < 1)
            {
                listKWStartDate.Add(lastDayOfYear);
            }

            listKW.Clear();

            for (int i = 0; i < listKWStartDate.Count; i++)
            {
                listKW.Add("KW" + (i + 1).ToString("00"));
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (formInit)
            {
                CalculateKW(this, e, listYears[comboBox1.SelectedIndex]);

                comboBox2.DataSource = listKW;
            }
        }

        private DateTime GetWeekEndDate(int weekIndex)
        {
            return weekIndex < listKWStartDate.Count - 1 ? listKWStartDate[weekIndex + 1].AddDays(-1) : new DateTime(int.Parse(comboBox1.Text), 12, 31);
        }

        private void InitializeWeekDates()
        {
            WeeksStartDate.Clear();
            WeeksEndDate.Clear();

            for (int i = 0; i < listKWStartDate.Count; i++)
            {
                WeeksStartDate.Add(listKWStartDate[i].ToString("yyyyMMdd"));
                WeeksEndDate.Add(GetWeekEndDate(i).ToString("yyyyMMdd"));
            }
        }

        private Dictionary<int, WeeklyHours> LoadAnnualHours()
        {
            Dictionary<int, WeeklyHours> result = new Dictionary<int, WeeklyHours>();
            List<string> weekQueries = new List<string>();

            using (OracleConnection con = CreateConnection())
            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;

                for (int i = 0; i < WeeksStartDate.Count; i++)
                {
                    string startParameter = "startDate" + i;
                    string endParameter = "endDate" + i;

                    weekQueries.Add("SELECT " + i + " AS WEEK_INDEX, :" + startParameter + " AS START_DATE, :" + endParameter + " AS END_DATE FROM DUAL");

                    AddParameter(command, startParameter, WeeksStartDate[i]);
                    AddParameter(command, endParameter, WeeksEndDate[i]);

                    result.Add(i, new WeeklyHours());
                }

                AddParameter(command, "indirectProject", indirectIneffProject);

                command.CommandText = "WITH WEEKS AS (" + string.Join(" UNION ALL ", weekQueries) + ") SELECT W.WEEK_INDEX, SUM(CASE WHEN B.PROJNUM <> 'Szabadság' AND B.PROJNUM <> 'Betegszabadság' THEN B.STUNDEN END) AS TOTAL_HOURS, SUM(CASE WHEN B.PROJNUM LIKE 'T/%%/0%' AND B.PROJNUM <> :indirectProject THEN B.STUNDEN END) AS INEFF_HOURS FROM WEEKS W LEFT JOIN WSTBUCHUNG B ON B.DATUM BETWEEN W.START_DATE AND W.END_DATE GROUP BY W.WEEK_INDEX ORDER BY W.WEEK_INDEX";

                con.Open();

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int weekIndex = Convert.ToInt32(reader.GetValue(0));

                        WeeklyHours hours = result[weekIndex];

                        if (!reader.IsDBNull(1))
                        {
                            hours.TotalHours = ParseHours(reader.GetString(1));
                        }

                        if (!reader.IsDBNull(2))
                        {
                            hours.IneffHours = ParseHours(reader.GetString(2));
                        }
                    }
                }
            }

            return result;
        }

        private string CalculatePercentage(float totalHours, float ineffHours)
        {
            if (totalHours > 0)
            {
                return ((ineffHours / totalHours) * 100).ToString("0.00") + "%";
            }

            if (totalHours == 0 && ineffHours == 0)
            {
                return "---";
            }

            return "0%";
        }

        private void ConfigureWeeklyGrid(DataGridView dgv, int weeksToProcess)
        {
            for (int i = 0; i < weeksToProcess; i++)
            {
                dgv.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgv.Columns[i].Width = 125;
                dgv.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            if (weeksToProcess > 0)
            {
                dgv.Columns[weeksToProcess - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            dgv.DefaultCellStyle.SelectionBackColor = Color.AntiqueWhite;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkRed;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.RowsDefaultCellStyle.Font = new Font("Arial", 12F, FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.GridColor = Color.Black;
            dgv.AllowUserToAddRows = false;
        }

        private void DGV_Data_Upload()
        {
            DataGridView[] dataGridViews = GetDataGridViews();

            int totalWeeks = listKW.Count;

            float cumulativeTotalHours = 0;
            float cumulativeIneffHours = 0;

            InitializeWeekDates();

            Dictionary<int, WeeklyHours> annualHours = LoadAnnualHours();

            for (int gridIndex = 0; gridIndex < dataGridViews.Length; gridIndex++)
            {
                DataGridView dgv = dataGridViews[gridIndex];

                DataTable dataTable = new DataTable();

                int weeksToProcess = Math.Max(0, Math.Min(weeksPerGrid, totalWeeks - gridIndex * weeksPerGrid));

                for (int i = 0; i < weeksToProcess; i++)
                {
                    dataTable.Columns.Add($"KW {gridIndex * weeksPerGrid + i + 1}", typeof(string));
                }

                DataRow dataRow = dataTable.NewRow();
                DataRow cumulativeRow = dataTable.NewRow();

                for (int i = 0; i < weeksToProcess; i++)
                {
                    int weekIndex = gridIndex * weeksPerGrid + i;

                    WeeklyHours hours = annualHours[weekIndex];

                    float weeklySum = hours.TotalHours;
                    float ineffSum = hours.IneffHours;

                    string percentage = CalculatePercentage(weeklySum, ineffSum);

                    dataRow[i] = percentage;

                    cumulativeTotalHours += weeklySum;
                    cumulativeIneffHours += ineffSum;

                    string cumulativePercentage = CalculatePercentage(cumulativeTotalHours, cumulativeIneffHours);

                    if (percentage == "---")
                    {
                        cumulativePercentage = "---";
                    }

                    cumulativeRow[i] = cumulativePercentage;
                }

                dataTable.Rows.Add(dataRow);
                dataTable.Rows.Add(cumulativeRow);

                dgv.DataSource = dataTable;

                ConfigureWeeklyGrid(dgv, weeksToProcess);
            }

            label11.Text = comboBox1.Text;
        }

        private void ResetWeeklyHours()
        {
            OsszesOrak = 0;
            OsszesIneffOrak = 0;
            OsszesIndIneffOrak = 0;

            OsszesOrakWS = 0;
            OsszesIneffOrakWS = 0;
            OsszesIndIneffOrakWS = 0;

            OsszesOrakMB = 0;
            OsszesIneffOrakMB = 0;
            OsszesIndIneffOrakMB = 0;

            OsszesOrakFZG = 0;
            OsszesIneffOrakFZG = 0;
            OsszesIndIneffOrakFZG = 0;

            lWSTusernames.Clear();
            lMBusernames.Clear();
            lFZGusernames.Clear();
        }

        private void LoadDepartmentUsers(OracleConnection con)
        {
            using (OracleCommand command = con.CreateCommand())
            {
                command.CommandText = "SELECT USERNAME, POSITION FROM USERSEC WHERE CUSSEC02 = '1' OR CUSSEC02 = '2'";

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string position = reader.GetString(1);

                        switch (position)
                        {
                            case "WST":
                                lWSTusernames.Add(reader.GetString(0));
                                break;

                            case "MB":
                                lMBusernames.Add(reader.GetString(0));
                                break;

                            case "FZG":
                                lFZGusernames.Add(reader.GetString(0));
                                break;
                        }
                    }
                }
            }
        }

        private List<BookingHours> LoadWeeklyBookings(OracleConnection con, string startDate, string endDate)
        {
            List<BookingHours> bookings = new List<BookingHours>();

            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;

                command.CommandText = "SELECT USERNAME, STUNDEN, PROJNUM, CASE WHEN PROJNUM LIKE 'T/%%/0%' AND PROJNUM <> :indirectProject THEN 1 ELSE 0 END AS IS_INEFF, CASE WHEN PROJNUM = :indirectProject THEN 1 ELSE 0 END AS IS_INDIRECT_INEFF FROM WSTBUCHUNG WHERE PROJNUM <> 'Szabadság' AND PROJNUM <> 'Betegszabadság' AND DATUM BETWEEN :startDate AND :endDate";

                AddParameter(command, "indirectProject", indirectIneffProject);
                AddParameter(command, "startDate", startDate);
                AddParameter(command, "endDate", endDate);

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BookingHours booking = new BookingHours
                        {
                            Username = reader["USERNAME"].ToString(),
                            ProjectNumber = reader.GetString(2),
                            Hours = ParseHours(reader.GetString(1)),
                            IsIneff = Convert.ToInt32(reader.GetValue(3)) == 1,
                            IsIndirectIneff = Convert.ToInt32(reader.GetValue(4)) == 1
                        };

                        bookings.Add(booking);
                    }
                }
            }

            return bookings;
        }

        private void CalculateTotalWeeklyHours(List<BookingHours> bookings)
        {
            foreach (BookingHours booking in bookings)
            {
                OsszesOrak += booking.Hours;

                string text = booking.ProjectNumber;

                if (Regex.IsMatch(text, @"^T/.*?.*?/0.*$") && text != indirectIneffProject)
                {
                    OsszesIneffOrak += booking.Hours;
                }
                else if (text == indirectIneffProject)
                {
                    OsszesIndIneffOrak += booking.Hours;
                }
            }

            label7.Text = OsszesOrak.ToString();
            label8.Text = OsszesIneffOrak.ToString();
            label32.Text = OsszesIndIneffOrak.ToString();

            if (OsszesOrak > 0)
            {
                double atlag = (OsszesIneffOrak / OsszesOrak) * 100;
                double atlag2 = (OsszesIndIneffOrak / OsszesIneffOrak) * 100;

                label10.Text = atlag.ToString("0.00") + " %";
                label34.Text = atlag2.ToString("0.00") + " %";
            }
            else
            {
                label10.Text = "0%";
            }
        }

        private Dictionary<string, List<BookingHours>> GroupBookingsByUsername(List<BookingHours> bookings)
        {
            Dictionary<string, List<BookingHours>> result = new Dictionary<string, List<BookingHours>>();

            foreach (BookingHours booking in bookings)
            {
                if (!result.TryGetValue(booking.Username, out List<BookingHours> userBookings))
                {
                    userBookings = new List<BookingHours>();

                    result.Add(booking.Username, userBookings);
                }

                userBookings.Add(booking);
            }

            return result;
        }

        private DepartmentHours CalculateDepartmentHours(List<string> usernames, Dictionary<string, List<BookingHours>> bookingsByUsername, bool showProgress)
        {
            DepartmentHours result = new DepartmentHours();

            if (showProgress)
            {
                progressBar1.Visible = true;
                progressBar1.Value = 0;
                progressBar1.Step = 1;
                progressBar1.Maximum = usernames.Count;
            }

            foreach (string username in usernames)
            {
                Debug.WriteLine(username);

                if (bookingsByUsername.TryGetValue(username, out List<BookingHours> bookings))
                {
                    foreach (BookingHours booking in bookings)
                    {
                        result.TotalHours += booking.Hours;
                    }
                }

                if (showProgress)
                {
                    progressBar1.PerformStep();
                }
            }

            if (showProgress)
            {
                progressBar1.Visible = false;
            }

            foreach (string username in usernames)
            {
                Debug.WriteLine(username);

                if (bookingsByUsername.TryGetValue(username, out List<BookingHours> bookings))
                {
                    foreach (BookingHours booking in bookings)
                    {
                        if (booking.IsIneff)
                        {
                            result.IneffHours += booking.Hours;
                        }
                    }
                }
            }

            foreach (string username in usernames)
            {
                Debug.WriteLine(username);

                if (bookingsByUsername.TryGetValue(username, out List<BookingHours> bookings))
                {
                    foreach (BookingHours booking in bookings)
                    {
                        if (booking.IsIndirectIneff)
                        {
                            result.IndirectIneffHours += booking.Hours;
                        }
                    }
                }
            }

            return result;
        }

        private void CalculateAllDepartmentHours(List<BookingHours> bookings)
        {
            Dictionary<string, List<BookingHours>> bookingsByUsername = GroupBookingsByUsername(bookings);

            DepartmentHours workshop = CalculateDepartmentHours(lWSTusernames, bookingsByUsername, true);

            OsszesOrakWS = workshop.TotalHours;
            OsszesIneffOrakWS = workshop.IneffHours;
            OsszesIndIneffOrakWS = workshop.IndirectIneffHours;

            label16.Text = OsszesOrakWS.ToString();
            label12.Text = OsszesIneffOrakWS.ToString();
            label26.Text = OsszesIndIneffOrakWS.ToString();

            DepartmentHours motor = CalculateDepartmentHours(lMBusernames, bookingsByUsername, false);

            OsszesOrakMB = motor.TotalHours;
            OsszesIneffOrakMB = motor.IneffHours;
            OsszesIndIneffOrakMB = motor.IndirectIneffHours;

            label14.Text = OsszesOrakMB.ToString();
            label18.Text = OsszesIneffOrakMB.ToString();
            label28.Text = OsszesIndIneffOrakMB.ToString();

            DepartmentHours vehicle = CalculateDepartmentHours(lFZGusernames, bookingsByUsername, false);

            OsszesOrakFZG = vehicle.TotalHours;
            OsszesIneffOrakFZG = vehicle.IneffHours;
            OsszesIndIneffOrakFZG = vehicle.IndirectIneffHours;

            label22.Text = OsszesOrakFZG.ToString();
            label24.Text = OsszesIneffOrakFZG.ToString();
            label30.Text = OsszesIndIneffOrakFZG.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ResetWeeklyHours();

            DateTime selectedWeekStart;
            DateTime selectedWeekEnd;

            List<BookingHours> bookings;

            using (OracleConnection con = CreateConnection())
            {
                con.Open();

                LoadDepartmentUsers(con);

                selectedWeekStart = listKWStartDate[comboBox2.SelectedIndex];
                selectedWeekEnd = GetWeekEndDate(comboBox2.SelectedIndex);

                string selectedWeekStartDate = selectedWeekStart.ToString("yyyyMMdd");
                string selectedWeekEndDate = selectedWeekEnd.ToString("yyyyMMdd");

                bookings = LoadWeeklyBookings(con, selectedWeekStartDate, selectedWeekEndDate);
            }

            CalculateTotalWeeklyHours(bookings);
            CalculateAllDepartmentHours(bookings);

            string startLabel = selectedWeekStart.ToString("yyyy. MM. dd");
            string endLabel = selectedWeekEnd.ToString("yyyy. MM. dd");

            label2.Text = startLabel + " - " + endLabel;

            DGV_Data_Upload();
            BindDataToChart();
        }

        private void pdTbutt3_Click(object sender, EventArgs e)
        {
            Form2_PersonView View = new Form2_PersonView();

            View.ShowDialog(this);
        }

        private void pdTbutt4_Click(object sender, EventArgs e)
        {
            Form2_MonthlyView View = new Form2_MonthlyView();

            View.ShowDialog(this);
        }
    }
}