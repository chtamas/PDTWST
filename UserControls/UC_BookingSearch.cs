using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace PDTWST
{
    public partial class UC_BookingSearch : UserControl
    {
        private int wichOneToRefresh = 0;

        private readonly List<string> uniqueuserIDSet = new List<string>();
        private readonly ToolTip toolTip = new ToolTip();

        public UC_BookingSearch()
        {
            InitializeComponent();
            InitializeCustomComponents();

            label13.Visible = false;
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

        private bool HasExtendedPermissions()
        {
            return Global.userSec == "2" || Global.userSec == "3" || Global.userSec == "7" || Global.userSec == "8";
        }

        private bool OwnBookingsOnly()
        {
            return Global.userSec == "1" || Global.userSec == "11";
        }

        private bool HasWorkshopPosition()
        {
            return Global.Position == "WST" || Global.Position == "MB" || Global.Position == "FZG";
        }

        private bool CanSearch()
        {
            return OwnBookingsOnly() || (HasExtendedPermissions() && (HasWorkshopPosition() || Global.Position == "ING"));
        }

        private void UCSetAndChange_Load(object sender, EventArgs e)
        {
            dateTimePicker1.MinDate = new DateTime(2025, 1, 1);
            dateTimePicker2.MinDate = new DateTime(2025, 1, 1);

            List<string> projectList = new List<string>();
            List<string> activityList = new List<string>();
            List<string> fullNameList = new List<string>();

            uniqueuserIDSet.Clear();

            if (HasExtendedPermissions())
            {
                if (HasWorkshopPosition() || Global.Position == "ING")
                {
                    using (OracleConnection con = CreateConnection())
                    {
                        con.Open();

                        LoadEmployees(con, fullNameList);

                        comboBox1.DataSource = fullNameList;
                        label8.Visible = false;

                        LoadProjectAndActivityLists(con, projectList, activityList, false);
                    }

                    BindSearchLists(projectList, activityList);

                    comboBox1.SelectedIndex = -1;
                    comboBox2.SelectedIndex = -1;
                    comboBox3.SelectedIndex = -1;
                }
            }
            else if (OwnBookingsOnly())
            {
                pdTbutt1.Visible = false;

                string fullName = Global.lastName + " " + Global.firstName + " (" + Global.ou + ") - " + Global.employeID;

                comboBox1.Items.Add(fullName);
                comboBox1.SelectedIndex = 0;
                comboBox1.Enabled = false;

                label8.Visible = true;
                label8.Text = fullName;

                using (OracleConnection con = CreateConnection())
                {
                    con.Open();

                    LoadProjectAndActivityLists(con, projectList, activityList, true);
                }

                BindSearchLists(projectList, activityList);

                comboBox2.SelectedIndex = -1;
                comboBox3.SelectedIndex = -1;
            }

            InitializePositionLabel();
            InitializeToolTips();

            InitializeAutoComplete(comboBox1, fullNameList);
            InitializeAutoComplete(comboBox2, projectList);
            InitializeAutoComplete(comboBox3, activityList);
        }

        private void LoadEmployees(OracleConnection con, List<string> fullNameList)
        {
            using (OracleCommand command = con.CreateCommand())
            {
                if (HasWorkshopPosition())
                {
                    command.CommandText = "SELECT LASTNAME, FIRSTNAME, OU, EMPLOYEID, USERNAME FROM USERSEC WHERE POSITION IN ('MB', 'WST', 'FZG') AND CUSSEC02 = '1' ORDER BY LASTNAME, FIRSTNAME, EMPLOYEID";
                }
                else
                {
                    command.CommandText = "SELECT LASTNAME, FIRSTNAME, OU, EMPLOYEID, USERNAME FROM USERSEC WHERE CUSSEC02 = '1' ORDER BY LASTNAME, FIRSTNAME, EMPLOYEID";
                }

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string lastName = reader.GetString(0);
                        string firstName = reader.GetString(1);
                        string ou = reader.GetString(2);
                        string employeeID = reader.GetString(3).TrimStart('0');
                        string username = reader.GetString(4);

                        uniqueuserIDSet.Add(username);

                        fullNameList.Add(lastName + " " + firstName + " (" + ou + ") - " + employeeID);
                    }
                }
            }
        }

        private void AddParameter(OracleCommand command, string name, string value)
        {
            command.Parameters.Add(name, OracleDbType.Varchar2).Value = value;
        }

        private string CreateUserFilter(OracleCommand command, string columnName)
        {
            if (uniqueuserIDSet.Count == 0)
            {
                return "1 = 0";
            }

            List<string> groups = new List<string>();

            for (int startIndex = 0; startIndex < uniqueuserIDSet.Count; startIndex += 900)
            {
                List<string> parameterNames = new List<string>();

                int endIndex = Math.Min(startIndex + 900, uniqueuserIDSet.Count);

                for (int i = startIndex; i < endIndex; i++)
                {
                    string parameterName = "user" + i;

                    parameterNames.Add(":" + parameterName);
                    AddParameter(command, parameterName, uniqueuserIDSet[i]);
                }

                groups.Add(columnName + " IN (" + string.Join(", ", parameterNames) + ")");
            }

            return "(" + string.Join(" OR ", groups) + ")";
        }

        private void LoadProjectAndActivityLists(OracleConnection con, List<string> projectList, List<string> activityList, bool ownBookingsOnly)
        {
            HashSet<string> uniqueProjects = new HashSet<string>();
            HashSet<string> uniqueActivities = new HashSet<string>();

            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;

                if (ownBookingsOnly)
                {
                    command.CommandText = "SELECT DISTINCT PROJNUM, AKTIVITAET FROM WSTBUCHUNG WHERE USERNAME = :username";

                    AddParameter(command, "username", Global.userName);
                }
                else if (HasWorkshopPosition())
                {
                    string year2Search = "T/" + DateTime.Now.Year.ToString().Substring(2, 2) + "/";

                    Debug.WriteLine("év: " + year2Search);

                    string userFilter = CreateUserFilter(command, "USERNAME");

                    command.CommandText = "SELECT DISTINCT PROJNUM, AKTIVITAET FROM WSTBUCHUNG WHERE " + userFilter + " AND (PROJNUM LIKE :yearPattern OR PROJNUM = 'Szabadság' OR PROJNUM = 'Betegszabadság')";

                    AddParameter(command, "yearPattern", "%" + year2Search + "%");
                }
                else
                {
                    command.CommandText = "SELECT DISTINCT PROJNUM, AKTIVITAET FROM WSTBUCHUNG";
                }

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                        {
                            uniqueProjects.Add(reader.GetString(0));
                        }

                        if (!reader.IsDBNull(1))
                        {
                            uniqueActivities.Add(reader.GetString(1));
                        }
                    }
                }
            }

            projectList.AddRange(uniqueProjects);
            activityList.AddRange(uniqueActivities);

            projectList.Sort();
            activityList.Sort();
        }

        private void BindSearchLists(List<string> projectList, List<string> activityList)
        {
            comboBox2.DataSource = projectList;
            comboBox3.DataSource = activityList;
        }

        private void InitializePositionLabel()
        {
            switch (Global.Position)
            {
                case "WST":
                    label12.Text = "Werkstatt";
                    break;

                case "MB":
                    label12.Text = "Motorbau";
                    break;

                case "FZG":
                    label12.Text = "Fahrzeug";
                    break;

                case "ING":
                    label12.Text = "Werkstatt / Motorbau";
                    break;
            }
        }

        private void InitializeToolTips()
        {
            toolTip.AutoPopDelay = 10000;
            toolTip.InitialDelay = 100;
            toolTip.ReshowDelay = 5000;
            toolTip.ShowAlways = true;

            toolTip.SetToolTip(dateTimePicker1, "Válaszd ki, hogy melyik dátumtól kezdődően szeretnél keresni.");
            toolTip.SetToolTip(dateTimePicker2, "Válaszd ki, hogy melyik dátumig bezárólag szeretnél keresni.");
            toolTip.SetToolTip(pdTbutt5, "Ezzel a kereséssel a megadott dátumok közti összes könyvelést tudod lekérdezni");
            toolTip.SetToolTip(pdTbutt1, "Ezzel a kereséssel a megadott dátumok között a kiválasztott kolléga könyveléseit tudod lekérdezni");
            toolTip.SetToolTip(pdTbutt3, "Ezzel a kereséssel a megadott dátumok között a kiválasztott projektszám könyveléseit tudod lekérdezni");
            toolTip.SetToolTip(pdTbutt4, "Ezzel a kereséssel a megadott dátumok között a kiválasztott tevékenység könyveléseit tudod lekérdezni");
            toolTip.SetToolTip(pdTbutt2, "A korábbi keresési feltételek szerinti lekérdezést tudod újra lefuttatni.");
            toolTip.SetToolTip(comboBox1, "Válaszd ki, hogy melyik kollégára szeretnél keresni.");
            toolTip.SetToolTip(comboBox2, "Válaszd ki, hogy melyik projektszámra szeretnél keresni.");
            toolTip.SetToolTip(comboBox3, "Válaszd ki, hogy melyik tevékenységre szeretnél keresni.");
        }

        private void InitializeAutoComplete(ComboBox comboBox, List<string> items)
        {
            AutoCompleteStringCollection collection = new AutoCompleteStringCollection();

            collection.AddRange(items.ToArray());

            comboBox.AutoCompleteCustomSource = collection;
            comboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

        private DataTable CreateBookingTable()
        {
            DataTable table = new DataTable();

            table.Columns.Add("Név", typeof(string));
            table.Columns.Add("Projektszám", typeof(string));
            table.Columns.Add("Dátum", typeof(DateTime));
            table.Columns.Add("Óra", typeof(string));
            table.Columns.Add("Tevékenység", typeof(string));
            table.Columns.Add("Megjegyzés", typeof(string));

            return table;
        }

        private DataTable CreateProjectSummaryTable()
        {
            DataTable table = new DataTable();

            table.Columns.Add("Projektszám", typeof(string));
            table.Columns.Add("Óra", typeof(float));

            return table;
        }

        private void ConfigureGridStyle(DataGridView grid)
        {
            grid.ReadOnly = true;

            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkRed;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 13F, FontStyle.Bold);
            grid.RowsDefaultCellStyle.Font = new Font("Arial", 11F, FontStyle.Regular);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.RowsDefaultCellStyle.BackColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            grid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.GridColor = Color.Black;

            grid.DefaultCellStyle.SelectionBackColor = Color.AntiqueWhite;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AllowUserToAddRows = false;
        }

        private void ConfigureSummaryGrid(DataGridView grid, int firstColumnWidth)
        {
            grid.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            grid.Columns[0].Width = firstColumnWidth;
            grid.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            ConfigureGridStyle(grid);
        }

        private void ConfigureBookingGrid(bool hideName, int nameWidth)
        {
            dataGridView2.Columns[0].Visible = !hideName;

            if (!hideName)
            {
                dataGridView2.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            }

            dataGridView2.Columns[0].Width = nameWidth;

            dataGridView2.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView2.Columns[2].Width = 100;

            dataGridView2.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView2.Columns[1].Width = 250;

            dataGridView2.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView2.Columns[3].Width = 60;

            dataGridView2.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView2.Columns[4].Width = 300;

            dataGridView2.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            ConfigureGridStyle(dataGridView2);
        }

        private void InitializeCustomComponents()
        {
            dataGridView3.Columns.Add("Name", "Név");
            dataGridView3.Columns.Add("TotalHours", "Óra");

            ConfigureSummaryGrid(dataGridView3, 250);

            dataGridView1.DataSource = CreateProjectSummaryTable();

            ConfigureSummaryGrid(dataGridView1, 250);

            dataGridView2.DataSource = CreateBookingTable();

            ConfigureBookingGrid(!HasExtendedPermissions(), 300);

            dataGridView2.Sort(dataGridView2.Columns[2], ListSortDirection.Ascending);

            label11.Text = "0";
        }

        private void InitializeCustomComponent2()
        {
            Dictionary<string, float> projectHours = new Dictionary<string, float>();

            double totalHours = 0;

            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.IsNewRow)
                    continue;

                object projectValue = row.Cells["Projektszám"].Value;
                object hoursValue = row.Cells["Óra"].Value;

                if (projectValue != null && projectValue != DBNull.Value && hoursValue != null && hoursValue != DBNull.Value)
                {
                    string projectNumber = projectValue.ToString();

                    if (float.TryParse(hoursValue.ToString(), out float hours))
                    {
                        if (projectHours.TryGetValue(projectNumber, out float currentHours))
                        {
                            projectHours[projectNumber] = currentHours + hours;
                        }
                        else
                        {
                            projectHours[projectNumber] = hours;
                        }

                        totalHours += hours;
                    }
                }
            }

            DataTable resultTable = CreateProjectSummaryTable();

            dataGridView2.AllowUserToAddRows = false;

            foreach (KeyValuePair<string, float> entry in projectHours)
            {
                resultTable.Rows.Add(entry.Key, entry.Value);
            }

            dataGridView1.DataSource = resultTable;

            dataGridView1.Sort(dataGridView1.Columns[0], ListSortDirection.Ascending);

            ConfigureSummaryGrid(dataGridView1, 250);

            label11.Text = totalHours.ToString();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker2.MinDate = dateTimePicker1.Value.Date;

            if (dateTimePicker1.Value.Date > dateTimePicker2.Value.Date)
            {
                dateTimePicker2.Value = dateTimePicker1.Value.Date;
            }
        }

        private string GetBookingSelect(bool includeEmployeeData)
        {
            if (includeEmployeeData)
            {
                return "SELECT B.USERNAME, B.PROJNUM, B.DATUM, B.STUNDEN, B.AKTIVITAET, B.BEMERKUNG, U.FIRSTNAME, U.LASTNAME, U.OU, U.EMPLOYEID FROM WSTBUCHUNG B INNER JOIN USERSEC U ON B.USERNAME = U.USERNAME";
            }

            return "SELECT B.USERNAME, B.PROJNUM, B.DATUM, B.STUNDEN, B.AKTIVITAET, B.BEMERKUNG FROM WSTBUCHUNG B";
        }

        private void AddDateParameters(OracleCommand command, DateTime startDate, DateTime endDate)
        {
            AddParameter(command, "startDate", startDate.ToString("yyyyMMdd"));
            AddParameter(command, "endDate", endDate.ToString("yyyyMMdd"));
        }

        private DataTable ReadBookings(OracleCommand command, bool includeEmployeeData, bool showProgress)
        {
            DataTable table = CreateBookingTable();

            table.BeginLoadData();

            try
            {
                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (showProgress)
                        {
                            label13.Visible = true;
                        }

                        DataRow row = table.NewRow();

                        if (includeEmployeeData)
                        {
                            row["Név"] = $"{reader["LASTNAME"]} {reader["FIRSTNAME"]} ({reader["OU"]}) - {reader["EMPLOYEID"].ToString().TrimStart('0')}";
                        }
                        else
                        {
                            row["Név"] = reader["USERNAME"];
                        }

                        row["Projektszám"] = reader["PROJNUM"];
                        row["Dátum"] = DateTime.ParseExact(reader["DATUM"].ToString(), "yyyyMMdd", null);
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

            return table;
        }

        private void DisplayBookingResults(DataTable table, bool hideName, string errorMessage)
        {
            dataGridView2.DataSource = table;

            ConfigureBookingGrid(hideName, hideName ? 220 : 300);

            dataGridView2.Sort(dataGridView2.Columns[2], ListSortDirection.Ascending);

            InitializeCustomComponent2();
            SumHoursByName();

            if (table.Rows.Count == 0)
            {
                MessageBox.Show(errorMessage, "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private bool ValidateSearch(int queryNum)
        {
            if (!CanSearch())
            {
                MessageBox.Show("Nincs megfelelő jogosultságod a könyvelések lekérdezéséhez!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (dateTimePicker1.Value.Date > dateTimePicker2.Value.Date)
            {
                MessageBox.Show("A kezdő dátum nem lehet későbbi a záró dátumnál!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (queryNum == 1 && !OwnBookingsOnly() && (comboBox1.SelectedIndex < 0 || comboBox1.SelectedIndex >= uniqueuserIDSet.Count))
            {
                MessageBox.Show("Válaszd ki a keresni kívánt dolgozót!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (queryNum == 2 && string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                MessageBox.Show("Add meg a keresni kívánt projektszámot!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (queryNum == 3 && string.IsNullOrWhiteSpace(comboBox3.Text))
            {
                MessageBox.Show("Add meg a keresni kívánt tevékenységet!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private bool fillDataGridView(object sender, EventArgs e, int queryNum)
        {
            if (!ValidateSearch(queryNum))
            {
                label13.Visible = false;
                return false;
            }

            DateTime startDate = dateTimePicker1.Value.Date;
            DateTime endDate = dateTimePicker2.Value.Date;

            string projectNum = comboBox2.Text;
            string activity = comboBox3.Text;

            bool ownBookingsOnly = OwnBookingsOnly();

            label13.Visible = true;

            try
            {
                using (OracleConnection con = CreateConnection())
                using (OracleCommand command = con.CreateCommand())
                {
                    command.BindByName = true;

                    string query = GetBookingSelect(!ownBookingsOnly);
                    string dateFilter = "B.DATUM BETWEEN :startDate AND :endDate";

                    if (ownBookingsOnly)
                    {
                        AddParameter(command, "username", Global.userName);

                        switch (queryNum)
                        {
                            case 1:
                                query += " WHERE B.USERNAME = :username AND " + dateFilter + " ORDER BY B.DATUM, B.PROJNUM";
                                break;

                            case 2:
                                query += " WHERE B.USERNAME = :username AND B.PROJNUM LIKE :projectNum AND " + dateFilter + " ORDER BY B.DATUM";

                                AddParameter(command, "projectNum", projectNum);
                                break;

                            case 3:
                                query += " WHERE B.USERNAME = :username AND B.AKTIVITAET LIKE :activity AND " + dateFilter + " ORDER BY B.DATUM";

                                AddParameter(command, "activity", activity);
                                break;
                        }
                    }
                    else
                    {
                        string permissionFilter = HasWorkshopPosition() ? CreateUserFilter(command, "B.USERNAME") + " AND " : "";

                        switch (queryNum)
                        {
                            case 1:
                                query += " WHERE B.USERNAME = :username AND " + permissionFilter + dateFilter + " ORDER BY B.DATUM, B.PROJNUM";

                                AddParameter(command, "username", uniqueuserIDSet[comboBox1.SelectedIndex]);
                                break;

                            case 2:
                                query += " WHERE B.PROJNUM = :projectNum AND " + permissionFilter + dateFilter + " ORDER BY B.DATUM, B.PROJNUM";

                                AddParameter(command, "projectNum", projectNum);
                                break;

                            case 3:
                                query += " WHERE B.AKTIVITAET LIKE :activity AND " + permissionFilter + dateFilter + " ORDER BY B.DATUM, B.PROJNUM";

                                AddParameter(command, "activity", activity);
                                break;
                        }
                    }

                    command.CommandText = query;

                    AddDateParameters(command, startDate, endDate);

                    con.Open();

                    DataTable table = ReadBookings(command, !ownBookingsOnly, true);

                    DisplayBookingResults(table, ownBookingsOnly, "A megadott időszakban nem szerepel ilyen könyvelés!");
                }

                return true;
            }
            catch (OracleException ex)
            {
                Debug.WriteLine(ex.Message);

                MessageBox.Show("A könyvelések lekérdezése sikertelen. Ellenőrizd az adatbázis-kapcsolatot, majd próbáld újra!", "Adatbázishiba", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }
            finally
            {
                label13.Visible = false;
            }
        }

        private void pdTbutt1_Click(object sender, EventArgs e)
        {
            if (fillDataGridView(this, e, 1))
            {
                wichOneToRefresh = 1;

                comboBox2.SelectedIndex = -1;
                comboBox3.SelectedIndex = -1;
            }
        }

        private void pdTbutt2_Click(object sender, EventArgs e)
        {
            switch (wichOneToRefresh)
            {
                case 1:
                    pdTbutt1_Click(sender, e);
                    break;

                case 3:
                    pdTbutt3_Click(sender, e);
                    break;

                case 4:
                    pdTbutt4_Click(sender, e);
                    break;

                case 5:
                    pdTbutt5_Click(sender, e);
                    break;

                default:
                    MessageBox.Show("Először indíts el egy keresést!", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }

        private void pdTbutt3_Click(object sender, EventArgs e)
        {
            if (fillDataGridView(this, e, 2))
            {
                wichOneToRefresh = 3;

                if (!OwnBookingsOnly())
                {
                    comboBox1.SelectedIndex = -1;
                }

                comboBox3.SelectedIndex = -1;
            }
        }

        private void pdTbutt4_Click(object sender, EventArgs e)
        {
            if (fillDataGridView(this, e, 3))
            {
                wichOneToRefresh = 4;

                if (!OwnBookingsOnly())
                {
                    comboBox1.SelectedIndex = -1;
                }

                comboBox2.SelectedIndex = -1;
            }
        }

        private void pdTbutt5_Click(object sender, EventArgs e)
        {
            if (!ValidateSearch(0))
            {
                label13.Visible = false;
                return;
            }

            label13.Visible = true;

            DateTime startDate = dateTimePicker1.Value.Date;
            DateTime endDate = dateTimePicker2.Value.Date;

            bool ownBookingsOnly = OwnBookingsOnly();

            try
            {
                DataTable table;

                using (OracleConnection con = CreateConnection())
                using (OracleCommand command = con.CreateCommand())
                {
                    command.BindByName = true;

                    string query = GetBookingSelect(!ownBookingsOnly);
                    string dateFilter = "B.DATUM BETWEEN :startDate AND :endDate";

                    if (ownBookingsOnly)
                    {
                        query += " WHERE B.USERNAME = :username AND " + dateFilter + " ORDER BY B.DATUM";

                        AddParameter(command, "username", Global.userName);
                    }
                    else if (HasWorkshopPosition())
                    {
                        string userFilter = CreateUserFilter(command, "B.USERNAME");

                        query += " WHERE " + userFilter + " AND " + dateFilter + " ORDER BY B.DATUM, B.PROJNUM";
                    }
                    else
                    {
                        query += " WHERE " + dateFilter + " ORDER BY B.DATUM, B.PROJNUM";
                    }

                    command.CommandText = query;

                    AddDateParameters(command, startDate, endDate);

                    con.Open();

                    table = ReadBookings(command, !ownBookingsOnly, false);
                }

                if (!ownBookingsOnly)
                {
                    comboBox1.SelectedIndex = -1;
                }

                comboBox2.SelectedIndex = -1;
                comboBox3.SelectedIndex = -1;

                DisplayBookingResults(table, ownBookingsOnly, "A megadott időszakban nem szerepel könyvelés!");

                wichOneToRefresh = 5;
            }
            catch (OracleException ex)
            {
                Debug.WriteLine(ex.Message);

                MessageBox.Show("A könyvelések lekérdezése sikertelen. Ellenőrizd az adatbázis-kapcsolatot, majd próbáld újra!", "Adatbázishiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                label13.Visible = false;
            }
        }

        private void SumHoursByName()
        {
            dataGridView3.Columns.Clear();
            dataGridView3.Columns.Add("Name", "Név");
            dataGridView3.Columns.Add("TotalHours", "Óra");

            dataGridView3.Rows.Clear();

            if (OwnBookingsOnly())
            {
                float totalHours = 0;
                string name = label8.Text;

                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    object hoursValue = row.Cells[3].Value;

                    if (hoursValue != null && hoursValue != DBNull.Value && float.TryParse(hoursValue.ToString(), out float hours))
                    {
                        totalHours += hours;
                    }
                }

                if (dataGridView2.Rows.Count > 0)
                {
                    dataGridView3.Rows.Add(name, totalHours);
                }

                dataGridView3.Refresh();
            }
            else
            {
                Dictionary<string, float> nameHoursDict = new Dictionary<string, float>();

                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    object nameValue = row.Cells[0].Value;
                    object hoursValue = row.Cells[3].Value;

                    if (nameValue != null && nameValue != DBNull.Value && hoursValue != null && hoursValue != DBNull.Value && float.TryParse(hoursValue.ToString(), out float hours))
                    {
                        string name = nameValue.ToString();

                        if (nameHoursDict.TryGetValue(name, out float currentHours))
                        {
                            nameHoursDict[name] = currentHours + hours;
                        }
                        else
                        {
                            nameHoursDict[name] = hours;
                        }
                    }
                }

                foreach (KeyValuePair<string, float> entry in nameHoursDict)
                {
                    dataGridView3.Rows.Add(entry.Key, entry.Value);
                }
            }

            ConfigureSummaryGrid(dataGridView3, 280);

            dataGridView3.Sort(dataGridView3.Columns[0], ListSortDirection.Ascending);
        }
    }
}