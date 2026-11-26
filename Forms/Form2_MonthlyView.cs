using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Oracle.ManagedDataAccess.Client;

namespace PDTWST
{
    public partial class Form2_MonthlyView : Form
    {
        private const int startYear = 2025;

        // Az eredeti vállalati környezetben több különböző projektszám azonosítja az indirekt ineffektív tevékenységeket. Ezek adatvédelmi okokból egységes demonstrációs projektszámra lettek cserélve.
        private const string indirectIneffProject = "T/12/345-67-89-10-11-12";

        private readonly List<string> listYears = new List<string>();
        private readonly List<string> listMonth = new List<string>();

        private readonly List<string> lWSTusernames = new List<string>();
        private readonly List<string> lMBusernames = new List<string>();
        private readonly List<string> lFZGusernames = new List<string>();

        private bool init = false;

        private string separatorGood = string.Empty;
        private string separatorBad = string.Empty;

        private sealed class BookingHours
        {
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

        public Form2_MonthlyView()
        {
            InitializeComponent();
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

        private float ParseHours(string value)
        {
            return float.Parse(value.Replace(separatorBad, separatorGood));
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

        private void Form2_MonthlyView_Load(object sender, EventArgs e)
        {
            InitializeDecimalSeparators();

            Text = "Havi kimutatás";

            LoadComboBoxSource(this, e);

            comboBox1.DataSource = listYears;
            comboBox1.SelectedIndex = comboBox1.FindStringExact(DateTime.Now.Year.ToString());

            comboBox2.DataSource = listMonth;
            comboBox2.SelectedIndex = DateTime.Now.Month - 1;

            init = true;

            LoadData(this, e);
        }

        private void LoadComboBoxSource(object sender, EventArgs e)
        {
            int currentYear = DateTime.Now.Year;

            listYears.Clear();

            for (int year = startYear; year <= currentYear; year++)
            {
                listYears.Add(year.ToString());
            }

            listMonth.AddRange(new string[] { "Január", "Február", "Március", "Április", "Május", "Június", "Július", "Augusztus", "Szeptember", "Október", "November", "December" });
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (init)
            {
                LoadData(this, e);
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (init)
            {
                LoadData(this, e);
            }
        }

        private void LoadDepartmentUsers(OracleConnection con)
        {
            lWSTusernames.Clear();
            lMBusernames.Clear();
            lFZGusernames.Clear();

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

        private Dictionary<string, List<BookingHours>> LoadMonthlyBookings(OracleConnection con, string startDate, string endDate)
        {
            Dictionary<string, List<BookingHours>> bookingsByUsername = new Dictionary<string, List<BookingHours>>();

            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;

                command.CommandText = "SELECT B.USERNAME, B.STUNDEN, CASE WHEN B.PROJNUM LIKE 'T/%%/0%' AND B.PROJNUM <> :indirectProject THEN 1 ELSE 0 END AS IS_INEFF, CASE WHEN B.PROJNUM = :indirectProject THEN 1 ELSE 0 END AS IS_INDIRECT_INEFF FROM WSTBUCHUNG B WHERE B.PROJNUM <> 'Szabadság' AND B.PROJNUM <> 'Betegszabadság' AND B.DATUM BETWEEN :startDate AND :endDate AND EXISTS (SELECT 1 FROM USERSEC U WHERE U.USERNAME = B.USERNAME AND U.CUSSEC02 IN ('1', '2') AND U.POSITION IN ('WST', 'MB', 'FZG'))";

                AddParameter(command, "indirectProject", indirectIneffProject);
                AddParameter(command, "startDate", startDate);
                AddParameter(command, "endDate", endDate);

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string username = reader.GetString(0);

                        BookingHours booking = new BookingHours
                        {
                            Hours = ParseHours(reader.GetString(1)),
                            IsIneff = Convert.ToInt32(reader.GetValue(2)) == 1,
                            IsIndirectIneff = Convert.ToInt32(reader.GetValue(3)) == 1
                        };

                        if (!bookingsByUsername.TryGetValue(username, out List<BookingHours> bookings))
                        {
                            bookings = new List<BookingHours>();
                            bookingsByUsername.Add(username, bookings);
                        }

                        bookings.Add(booking);
                    }
                }
            }

            return bookingsByUsername;
        }

        private DepartmentHours CalculateDepartmentHours(List<string> usernames, Dictionary<string, List<BookingHours>> bookingsByUsername)
        {
            DepartmentHours result = new DepartmentHours();

            foreach (string username in usernames)
            {
                Debug.WriteLine(username);

                if (!bookingsByUsername.TryGetValue(username, out List<BookingHours> bookings))
                {
                    continue;
                }

                foreach (BookingHours booking in bookings)
                {
                    result.TotalHours += booking.Hours;

                    if (booking.IsIneff)
                    {
                        result.IneffHours += booking.Hours;
                    }

                    if (booking.IsIndirectIneff)
                    {
                        result.IndirectIneffHours += booking.Hours;
                    }
                }
            }

            return result;
        }

        private void UpdateDepartmentLabels(DepartmentHours workshop, DepartmentHours motor, DepartmentHours vehicle)
        {
            label3.Text = workshop.TotalHours.ToString();
            label4.Text = workshop.IneffHours.ToString();
            label21.Text = workshop.IndirectIneffHours.ToString();

            label5.Text = motor.TotalHours.ToString();
            label6.Text = motor.IneffHours.ToString();
            label23.Text = motor.IndirectIneffHours.ToString();

            label7.Text = vehicle.TotalHours.ToString();
            label8.Text = vehicle.IneffHours.ToString();
            label25.Text = vehicle.IndirectIneffHours.ToString();
        }

        private void UpdateChart(DepartmentHours workshop, DepartmentHours motor, DepartmentHours vehicle)
        {
            float wstIneff = workshop.IneffHours / workshop.TotalHours;
            float mbIneff = motor.IneffHours / motor.TotalHours;
            float fzgIneff = vehicle.IneffHours / vehicle.TotalHours;

            float[] ineffValues = { wstIneff * 100, mbIneff * 100, fzgIneff * 100 };

            string[] departmentNames = { "WST", "MB", "FZG" };

            chart1.Series.Clear();

            Series series = chart1.Series.Add("");

            series.Points.Clear();
            series.ChartType = SeriesChartType.Column;

            for (int i = 0; i < ineffValues.Length; i++)
            {
                series.Points.AddXY(i, ineffValues[i]);

                series.Points[i].Color = Color.Blue;
                series.Points[i].Label = string.Format("{0:N1} %", ineffValues[i]);
                series.Points[i].LegendText = departmentNames[i];
            }

            chart1.Legends.Clear();

            series.LabelForeColor = Color.White;
            series.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold);

            label16.Text = "\u2211";

            float szam = (workshop.IneffHours + motor.IneffHours + vehicle.IneffHours) / (workshop.TotalHours + motor.TotalHours + vehicle.TotalHours);

            label17.Text = string.Format("{0:N2}", szam * 100);
        }

        private void LoadData(object sender, EventArgs e)
        {
            int selectedYear = int.Parse(comboBox1.Text);
            int selectedMonth = comboBox2.SelectedIndex + 1;

            string startDate = new DateTime(selectedYear, selectedMonth, 1).ToString("yyyyMMdd");
            string endDate = new DateTime(selectedYear, selectedMonth, DateTime.DaysInMonth(selectedYear, selectedMonth)).ToString("yyyyMMdd");

            Dictionary<string, List<BookingHours>> bookingsByUsername;

            using (OracleConnection con = CreateConnection())
            {
                con.Open();

                LoadDepartmentUsers(con);

                bookingsByUsername = LoadMonthlyBookings(con, startDate, endDate);
            }

            DepartmentHours workshop = CalculateDepartmentHours(lWSTusernames, bookingsByUsername);
            DepartmentHours motor = CalculateDepartmentHours(lMBusernames, bookingsByUsername);
            DepartmentHours vehicle = CalculateDepartmentHours(lFZGusernames, bookingsByUsername);

            UpdateDepartmentLabels(workshop, motor, vehicle);
            UpdateChart(workshop, motor, vehicle);
        }
    }
}