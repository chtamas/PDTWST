using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace PDTWST
{
    public partial class UC_Booking : UserControl
    {
        private float max8ora = 0;
        private float Hnum = 0;
        private string tempString = "";

        private readonly List<string> luserID = new List<string>();
        private readonly List<string> luserID2 = new List<string>();
        private readonly List<string> lfirstName2 = new List<string>();
        private readonly List<string> llastName2 = new List<string>();
        private readonly List<string> lou2 = new List<string>();
        private readonly List<string> lfirstName = new List<string>();
        private readonly List<string> llastName = new List<string>();
        private readonly List<string> lou = new List<string>();
        private readonly List<string> lepmloyeID = new List<string>();
        private readonly List<string> lfullName = new List<string>();
        private readonly List<string> stunden = new List<string>();

        private readonly ToolTip toolTip = new ToolTip();

        private readonly List<string> lprojectNums = new List<string>();
        private readonly List<string> lmotNums = new List<string>();
        private readonly List<string> laktivitaet = new List<string>();
        private readonly List<string> lprojectWSTSoll = new List<string>();
        private readonly List<string> leaNum = new List<string>();
        private readonly List<string> lmotTyp = new List<string>();
        private readonly List<string> ldispData = new List<string>();

        private readonly List<string> lAufgabe = new List<string>();
        private readonly List<string> lZeit = new List<string>();
        private readonly List<string> lMottyp = new List<string>();
        private readonly List<string> lBemerkung = new List<string>();

        private string separatorGood = string.Empty;
        private string separatorBad = string.Empty;

        private bool listInit = false;
        private float projekreKonyveltOrak = 0;
        private bool comboBox3toDel = false;

        private readonly NumberFormatInfo nfi = new NumberFormatInfo();

        public UC_Booking()
        {
            InitializeComponent();
            nfi.NumberDecimalSeparator = ",";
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

        private string GetSelectedUserName()
        {
            return Global.userSec == "1" || Global.userSec == "11" ? Global.userName : luserID[comboBox1.SelectedIndex];
        }

        private string GetStringOrDefault(OracleDataReader reader, int index, string defaultValue)
        {
            return reader.IsDBNull(index) ? defaultValue : reader.GetString(index);
        }

        private void UC_Label1_Load(object sender, EventArgs e)
        {
            Debug.WriteLine("usersec: " + Global.userSec);

            InitializeDecimalSeparators();
            InitializeSeasonalImage();

            textBox1.MaxLength = 255;
            label13.Text = textBox1.MaxLength + " / " + textBox1.MaxLength;

            using (OracleConnection con = CreateConnection())
            {
                con.Open();

                label14.Text = "";
                label14.ForeColor = Color.SandyBrown;
                label12.Text = "";
                label15.Text = "";
                label16.Text = "";

                LoadActivities(con);
            }

            InitializeToolTips();

            using (OracleConnection con = CreateConnection())
            {
                con.Open();

                luserID.Clear();

                LoadProjects(con);
                InitializeUsers(con);
            }

            InitializeBookingDateLimits();
            InitializeCustomComponents(dateTimePicker1.Value);
        }

        private void InitializeBookingDateLimits()
        {
            DateTime today = DateTime.Today;

            dateTimePicker1.MaxDate = today;

            if (Global.userSec == "1" || Global.userSec == "11")
            {
                dateTimePicker1.MinDate = today.AddDays(-2);
            }
        }

        private void InitializeDecimalSeparators()
        {
            try
            {
                float.Parse("3,5");
                separatorGood = ",";
                separatorBad = ".";
            }
            catch
            {
                separatorGood = ".";
                separatorBad = ",";
            }
        }

        private void InitializeSeasonalImage()
        {
            if (DateTime.Now > DateTime.Parse("2025.11.24") && DateTime.Now < DateTime.Parse("2025.12.06"))
            {
                SetSeasonalImage(Resource1.Designer1);
            }
            else if (DateTime.Now > DateTime.Parse("2025.12.07") && DateTime.Now < DateTime.Parse("2025.12.31"))
            {
                SetSeasonalImage(Resource1.Designer);
            }
            else if (DateTime.Now > DateTime.Parse("2026.01.01") && DateTime.Now < DateTime.Parse("2026.01.18"))
            {
                SetSeasonalImage(Resource1.Designer2);
            }
            else
            {
                pictureBox1.Visible = false;
            }
        }

        private void SetSeasonalImage(Image image)
        {
            pictureBox1.Image = image;
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Visible = true;
        }

        private void InitializeToolTips()
        {
            toolTip.AutoPopDelay = 10000;
            toolTip.InitialDelay = 100;
            toolTip.ReshowDelay = 5000;
            toolTip.ShowAlways = true;

            toolTip.SetToolTip(numericUpDown1, "Minimum 0,5, \nmaximum 12 órát könyvelhetsz");
            toolTip.SetToolTip(dateTimePicker1, "Válaszd ki a napot, ahova könyvelni szeretnél");
            toolTip.SetToolTip(comboBox2, "Válaszd ki a projektszámot a legördülő listából.\nHa elkezded beírni automatikusan kiegészíti a találatokkal.");
            toolTip.SetToolTip(comboBox3, "Válaszd ki a tevékenység típust a legördülő listából.\nHa elkezded beírni automatikusan kiegészíti a találatokkal.");
            toolTip.SetToolTip(textBox1, "Megjegyzés megadása minden könyvelés esetében kötelező.\nKérlek szövegesen is írd le, hogy a lekönyvelt időben milyen tevékenységet végeztél.");
        }

        private void InitializeComboBox(ComboBox comboBox, List<string> items)
        {
            comboBox.DataSource = items;
            comboBox.SelectedIndex = -1;

            AutoCompleteStringCollection collection = new AutoCompleteStringCollection();
            collection.AddRange(items.ToArray());

            comboBox.AutoCompleteCustomSource = collection;
            comboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

        private void LoadActivities(OracleConnection con)
        {
            using (OracleCommand command = con.CreateCommand())
            {
                switch (Global.Position)
                {
                    case "WST":
                        label11.Text = "Werkstatt";
                        command.CommandText = "SELECT AUFGABE, ZEIT, MOTTYP, BEMERKUNG FROM WSTBUCH_AUFG WHERE TEAM = 'WST' ORDER BY MOTTYP, AUFGABE";
                        break;

                    case "MB":
                        label11.Text = "Motorbau";
                        command.CommandText = "SELECT AUFGABE, ZEIT, MOTTYP, BEMERKUNG FROM WSTBUCH_AUFG WHERE TEAM = 'MB' ORDER BY MOTTYP, AUFGABE";
                        break;

                    case "FZG":
                        label11.Text = "Fahrzeug";
                        command.CommandText = "SELECT AUFGABE, ZEIT, MOTTYP, BEMERKUNG FROM WSTBUCH_AUFG WHERE TEAM = 'FZG' ORDER BY MOTTYP, AUFGABE";
                        break;

                    default:
                        command.CommandText = "SELECT DISTINCT AUFGABE, ZEIT, MOTTYP, BEMERKUNG FROM WSTBUCH_AUFG ORDER BY MOTTYP, AUFGABE";
                        label11.Text = "Werkstatt / Motorbau";
                        break;
                }

                comboBox3.DropDownStyle = ComboBoxStyle.DropDown;

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lAufgabe.Add(reader.GetString(0));
                        lZeit.Add(reader.GetString(1));

                        string motTyp = reader.GetString(2);
                        string bemerkung = reader.GetString(3);

                        lMottyp.Add(motTyp == "-" ? "" : motTyp);
                        lBemerkung.Add(bemerkung == "-" ? "" : " - " + bemerkung);
                    }
                }
            }

            for (int i = 0; i < lMottyp.Count; i++)
            {
                string activity = lMottyp[i] == "" ? lAufgabe[i] + lBemerkung[i] : lMottyp[i] + " - " + lAufgabe[i] + lBemerkung[i];

                laktivitaet.Add(activity);
            }

            InitializeComboBox(comboBox3, laktivitaet);

            listInit = true;
        }

        private void LoadProjects(OracleConnection con)
        {
            lprojectNums.Clear();
            lprojectNums.AddRange(new string[] { "Betegszabadság", "Szabadság" });

            lprojectWSTSoll.Clear();
            lprojectWSTSoll.AddRange(new string[] { "-", "-" });

            lmotNums.Clear();
            lmotNums.AddRange(new string[] { "-", "-" });

            leaNum.Clear();
            leaNum.AddRange(new string[] { "-", "-" });

            lmotTyp.Clear();
            lmotTyp.AddRange(new string[] { "-", "-" });

            using (OracleCommand command = con.CreateCommand())
            {
                command.CommandText = "SELECT * FROM PLANUNGSTABELLE WHERE ACTIVE = '1' ORDER BY PROJNR";

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lprojectNums.Add(reader.GetString(0));
                        lmotNums.Add(GetStringOrDefault(reader, 1, "-"));
                        lprojectWSTSoll.Add(GetStringOrDefault(reader, 2, "0"));

                        string eaNum = GetStringOrDefault(reader, 4, "-");
                        string motTyp = GetStringOrDefault(reader, 5, "-");

                        leaNum.Add(eaNum == "NaN" ? "-" : eaNum);
                        lmotTyp.Add(motTyp == "NaN" ? "-" : motTyp);
                    }
                }
            }

            for (int i = 0; i < lprojectNums.Count; i++)
            {
                ldispData.Add(lmotNums[i] != "-" ? lprojectNums[i] + " - " + lmotNums[i] : lprojectNums[i]);
            }

            Debug.WriteLine("listaelemek lmotNums: " + lmotNums.Count + " lprojectWSTSoll : " + lprojectWSTSoll.Count + " leaNum: " + leaNum.Count + " ldispData: " + ldispData.Count + " lprojectNums: " + lprojectNums.Count);

            InitializeComboBox(comboBox2, ldispData);

            listInit = true;
        }

        private void InitializeUsers(OracleConnection con)
        {
            if (int.Parse(Global.userSec) > 1 && Global.userSec != "11")
            {
                if (Global.userSec == "3" || Global.userSec == "8")
                {
                    toolTip.SetToolTip(comboBox1, "Válaszd ki a személyt, akinek könyvelni szeretnél");

                    LoadEmployees(con, false);
                    comboBox1.DataSource = lfullName;
                    LoadAdditionalUsers(con, luserID);
                }
                else if (Global.userSec == "2")
                {
                    toolTip.SetToolTip(comboBox1, "Válaszd ki a személyt, akinek könyvelni szeretnél.");

                    LoadEmployees(con, true);
                    comboBox1.DataSource = lfullName;
                    LoadAdditionalUsers(con, luserID2);
                }
            }
            else
            {
                tempString = Global.lastName + " " + Global.firstName + " (" + Global.ou + ") - " + Global.employeID;

                comboBox1.Items.Add(tempString);
                comboBox1.SelectedIndex = 0;
                comboBox1.Enabled = false;
            }
        }

        private void LoadEmployees(OracleConnection con, bool filterByPosition)
        {
            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;

                if (!filterByPosition)
                {
                    command.CommandText = "SELECT FIRSTNAME, LASTNAME, OU, EMPLOYEID, USERNAME FROM USERSEC WHERE CUSSEC02 = '1' ORDER BY LASTNAME, FIRSTNAME, EMPLOYEID";
                }
                else
                {
                    if (Global.Position == "WST")
                    {
                        command.CommandText = "SELECT FIRSTNAME, LASTNAME, OU, EMPLOYEID, USERNAME FROM USERSEC WHERE (POSITION = :position OR POSITION = 'FZG') AND CUSSEC02 = '1' ORDER BY LASTNAME, FIRSTNAME, EMPLOYEID";
                    }
                    else
                    {
                        command.CommandText = "SELECT FIRSTNAME, LASTNAME, OU, EMPLOYEID, USERNAME FROM USERSEC WHERE POSITION = :position AND CUSSEC02 = '1' ORDER BY LASTNAME, FIRSTNAME, EMPLOYEID";
                    }

                    command.Parameters.Add("position", OracleDbType.Varchar2).Value = Global.Position;
                }

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                            lfirstName.Add(reader.GetString(0));

                        if (!reader.IsDBNull(1))
                            llastName.Add(reader.GetString(1));

                        if (!reader.IsDBNull(2))
                            lou.Add(reader.GetString(2));

                        if (!reader.IsDBNull(3))
                        {
                            string trimmedEmployeeID = reader.GetString(3).TrimStart('0');

                            lepmloyeID.Add(trimmedEmployeeID);

                            string fullName = reader.GetString(1) + " " + reader.GetString(0) + " (" + reader.GetString(2) + ") - " + trimmedEmployeeID;

                            lfullName.Add(fullName);
                        }

                        if (!reader.IsDBNull(4))
                            luserID.Add(reader.GetString(4));
                    }
                }
            }
        }

        private void LoadAdditionalUsers(OracleConnection con, List<string> targetUserList)
        {
            using (OracleCommand command = con.CreateCommand())
            {
                command.CommandText = "SELECT USERNAME, FIRSTNAME, LASTNAME, OU FROM USERSEC WHERE CUSSEC02 <> '0' ORDER BY USERNAME";

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                            targetUserList.Add(reader.GetString(0));

                        if (!reader.IsDBNull(1))
                            lfirstName2.Add(reader.GetString(1));

                        if (!reader.IsDBNull(2))
                            llastName2.Add(reader.GetString(2));

                        if (!reader.IsDBNull(3))
                            lou2.Add(reader.GetString(3));
                    }
                }
            }
        }

        private void InitializeCustomComponents(DateTime inputDate)
        {
            string inputMonth = inputDate.Month.ToString().PadLeft(2, '0');
            string inputDay = inputDate.Day.ToString().PadLeft(2, '0');

            stunden.Clear();
            Hnum = 0;

            List<string> projNum = new List<string>();
            List<string> datum = new List<string>();
            List<string> aktivitaeten = new List<string>();
            List<string> bemerkung = new List<string>();

            DataTable dataTable = new DataTable();

            using (OracleConnection con = CreateConnection())
            using (OracleCommand command = con.CreateCommand())
            {
                con.Open();

                dataTable.Columns.Add("Név", typeof(string));
                dataTable.Columns.Add("Projektszám", typeof(string));
                dataTable.Columns.Add("Dátum", typeof(string));
                dataTable.Columns.Add("Óra", typeof(string));
                dataTable.Columns.Add("Tevékenység", typeof(string));
                dataTable.Columns.Add("Megjegyzés", typeof(string));

                command.BindByName = true;
                command.CommandType = CommandType.Text;
                command.CommandText = "SELECT * FROM WSTBUCHUNG WHERE USERNAME = :username AND DATUM = :datum ORDER BY DATUM, PROJNUM";

                command.Parameters.Add("username", OracleDbType.Varchar2).Value = GetSelectedUserName();
                command.Parameters.Add("datum", OracleDbType.Varchar2).Value = inputDate.Year.ToString() + inputMonth + inputDay;

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        projNum.Add(GetStringOrDefault(reader, 1, "-"));
                        datum.Add(GetStringOrDefault(reader, 2, "-"));

                        if (reader.IsDBNull(3))
                        {
                            stunden.Add("-");
                        }
                        else
                        {
                            string stundenValue = reader.GetString(3).Replace(separatorBad, separatorGood);

                            stunden.Add(stundenValue);
                            Hnum += float.Parse(stundenValue);
                        }

                        aktivitaeten.Add(GetStringOrDefault(reader, 4, "-"));
                        bemerkung.Add(GetStringOrDefault(reader, 5, "-"));
                    }
                }

                for (int i = 0; i < projNum.Count; i++)
                {
                    string name = comboBox1.Text;
                    string date = datum[i].Substring(0, 4) + "." + datum[i].Substring(4, 2) + "." + datum[i].Substring(6, 2);

                    dataTable.Rows.Add(name, projNum[i], date, stunden[i].Replace(",", "."), aktivitaeten[i], bemerkung[i]);
                }

                label10.Text = Hnum.ToString();
                dataGridView1.DataSource = dataTable;

                ConfigureDataGridView();
            }

            ApplyRowColors();

            label10.Text = Hnum.ToString();
        }

        private void ConfigureDataGridView()
        {
            DataGridView dgv = dataGridView1;

            int[] columnWidths = { 270, 190, 120, 70, 200 };

            for (int i = 0; i < columnWidths.Length; i++)
            {
                dgv.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgv.Columns[i].Width = columnWidths[i];
            }

            dgv.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgv.ReadOnly = true;
            dgv.DefaultCellStyle.SelectionBackColor = Color.AntiqueWhite;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkRed;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 13F, FontStyle.Bold);
            dgv.RowsDefaultCellStyle.Font = new Font("Arial", 11F, FontStyle.Regular);

            dgv.Columns[2].DefaultCellStyle.Format = "yyyy.MM.dd";

            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.GridColor = Color.Black;

            dgv.Sort(dgv.Columns[0], System.ComponentModel.ListSortDirection.Ascending);
        }

        private void ApplyRowColors()
        {
            Color[] colorPalette = { Color.White, Color.LightGray };
            Dictionary<string, Color> nameColorMap = new Dictionary<string, Color>();

            int colorIndex = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow || row.Cells[0].Value == null)
                    continue;

                string currentName = row.Cells[0].Value.ToString();

                if (!nameColorMap.TryGetValue(currentName, out Color rowColor))
                {
                    rowColor = colorPalette[colorIndex % colorPalette.Length];
                    nameColorMap[currentName] = rowColor;

                    colorIndex++;
                }

                row.DefaultCellStyle.BackColor = rowColor;
            }
        }

        private List<string> ValidateBooking()
        {
            max8ora = 0;

            List<string> errorText = new List<string>();

            DateTime bookingDate = dateTimePicker1.Value.Date;
            DateTime today = DateTime.Today;

            if (bookingDate > today)
            {
                errorText.Add("Jövőbeli dátumra nem könyvelhet!\n\n");
            }

            if ((Global.userSec == "1" || Global.userSec == "11") && bookingDate < today.AddDays(-2))
            {
                errorText.Add("Maximum két napra visszamenőleg könyvelhet!\n\n");
            }

            foreach (string hour in stunden)
            {
                max8ora += float.Parse(hour);
            }

            if (string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                errorText.Add("Töltse ki a Projektszám mezőt!\n\n");
            }

            if (string.IsNullOrWhiteSpace(comboBox3.Text) && (comboBox2.Text != "Szabadság" || comboBox2.Text != "Betegszabadság"))
            {
                errorText.Add("Töltse ki a tevékenység mezőt!\n\n");
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                errorText.Add("Töltse ki a Tevékenység megjegyzés mezőt!\n\n");
            }

            float numericValue = float.Parse(numericUpDown1.Value.ToString().Replace(separatorBad, separatorGood));

            if (numericValue + max8ora > 12)
            {
                errorText.Add("Egy személynek, egy napra maximum 12 órát könyvelhet!\n\n");
            }

            string text = textBox1.Text;

            if (text.Length < 10 && text.Length >= 1 && label14.Text == "" && text != "Szabadság" && text != "Betegszabadság")
            {
                errorText.Add("A megjegyzés túl rövid, kérem adjon meg egy hosszabbat!\n\n");
            }

            if (label14.Text != "" && numericValue > Convert.ToInt32(lZeit[comboBox3.SelectedIndex]) && text.Length < 50 && text.Length >= 1 && comboBox3.SelectedIndex >= 0)
            {
                errorText.Add("A lekönyvelni kívánt munkaóra meghaladja a tevékenység becsült óraszámát, kérem írjon hosszabb megjegyzést (minimum 50 karakter)!\n\n");
            }

            if (!IsValidSelection(comboBox2, lprojectNums))
            {
                errorText.Add("A megadott projektszám nem szerepel az adatbázisban, kérlek ellenőrizd!\n\n");
            }

            if (!string.IsNullOrWhiteSpace(comboBox3.Text) && comboBox3.Enabled)
            {
                if (!IsValidSelection(comboBox3, laktivitaet))
                {
                    errorText.Add("A megadott tevékenység nem szerepel az adatbázisban, kérlek ellenőrizd!\n\n");
                }
            }

            return errorText;
        }

        private bool IsValidSelection(ComboBox comboBox, List<string> items)
        {
            return comboBox.Text != "" && comboBox.SelectedIndex >= 0 && comboBox.SelectedIndex < items.Count;
        }

        private bool IsAbsence(string text)
        {
            return text == "Betegszabadság" || text == "Szabadság";
        }

        private void pdTbutt1_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = CreateConnection())
            {
                con.Open();

                List<string> errorText = ValidateBooking();

                if (errorText.Count != 0)
                {
                    string errorMessage = string.Join("", errorText);

                    MessageBox.Show(errorMessage, "Hibák", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    string uzenet = $"Biztosan fel akarod tölteni ezeket az adatokat?\n\n\nNév: {comboBox1.SelectedItem.ToString()}\n\nDátum: {dateTimePicker1.Value.ToString("yyyy.MM.dd")}\n\nÓra: {numericUpDown1.Value.ToString()}\n\nProjektszám: {lprojectNums[comboBox2.SelectedIndex]}\n\nTevékenység: {comboBox3.Text}\n\nMegjegyzés: {textBox1.Text}";

                    DialogResult eredmeny = MessageBox.Show(uzenet, "Megerősítés", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (eredmeny == DialogResult.Yes)
                    {
                        Debug.WriteLine("usersec: " + Global.userSec);

                        InsertBooking(con);

                        textBox1.Text = "";
                        comboBox3.Text = "";

                        MessageBox.Show("Az adatok sikeresen feltöltve!", "Siker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }

            InitializeCustomComponents(dateTimePicker1.Value);
        }

        private void InsertBooking(OracleConnection con)
        {
            string username = GetSelectedUserName();
            string projectNumber = lprojectNums[comboBox2.SelectedIndex];
            string activity = IsAbsence(comboBox2.Text) ? comboBox2.Text : comboBox3.Text;

            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;
                command.CommandText = "INSERT INTO WSTBUCHUNG (USERNAME, PROJNUM, DATUM, STUNDEN, AKTIVITAET, BEMERKUNG, ZEITSTMP, SAP, SAP2) VALUES (:username, :projnum, :datum, :stunden, :aktivitaet, :bemerkung, :zeitstmp, '0', '0')";

                command.Parameters.Add("username", OracleDbType.Varchar2).Value = username;
                command.Parameters.Add("projnum", OracleDbType.Varchar2).Value = projectNumber;
                command.Parameters.Add("datum", OracleDbType.Varchar2).Value = dateTimePicker1.Value.ToString("yyyyMMdd");
                command.Parameters.Add("stunden", OracleDbType.Varchar2).Value = numericUpDown1.Value.ToString().Replace(".", ",");
                command.Parameters.Add("aktivitaet", OracleDbType.Varchar2).Value = activity;
                command.Parameters.Add("bemerkung", OracleDbType.Varchar2).Value = textBox1.Text;
                command.Parameters.Add("zeitstmp", OracleDbType.Varchar2).Value = DateTime.Now.ToString("yyyyMMddHHmmss");

                command.ExecuteNonQuery();
            }
        }

        private void pdTbutt2_Click(object sender, EventArgs e)
        {
            Hnum = 0;
            InitializeCustomComponents(dateTimePicker1.Value);
        }

        private void ResetAbsenceValues()
        {
            if (IsAbsence(textBox1.Text))
            {
                textBox1.Text = "";
                numericUpDown1.Value = 1;
            }
        }

        private void UpdateProjectControls()
        {
            if (IsAbsence(comboBox2.Text))
            {
                comboBox3.Enabled = false;

                numericUpDown1.Value = 8;
                numericUpDown1.Enabled = false;

                textBox1.Enabled = false;
                textBox1.Text = comboBox2.Text;

                comboBox3.Text = comboBox2.Text;
            }
            else if (comboBox2.SelectedIndex != -1)
            {
                if (lprojectWSTSoll[comboBox2.SelectedIndex] == "-1")
                {
                    comboBox3.Text = lmotNums[comboBox2.SelectedIndex];
                    comboBox3.Enabled = false;
                    comboBox3toDel = true;

                    numericUpDown1.Enabled = true;
                    textBox1.Enabled = true;

                    ResetAbsenceValues();
                }
                else
                {
                    comboBox3.Enabled = true;

                    if (comboBox3toDel)
                    {
                        comboBox3toDel = false;
                        comboBox3.Text = "";
                    }

                    numericUpDown1.Enabled = true;
                    textBox1.Enabled = true;

                    ResetAbsenceValues();

                    comboBox3.Text = "";
                }
            }
            else
            {
                comboBox3.Text = "";
                comboBox3.Enabled = true;
                comboBox3.SelectedIndex = -1;

                numericUpDown1.Enabled = true;
                textBox1.Enabled = true;

                ResetAbsenceValues();
            }
        }

        private void LoadProjectBookedHours()
        {
            if (comboBox2.SelectedIndex < 0 || comboBox2.SelectedIndex >= lprojectWSTSoll.Count)
                return;

            using (OracleConnection con = CreateConnection())
            using (OracleCommand command = con.CreateCommand())
            {
                con.Open();

                command.BindByName = true;
                command.CommandText = "SELECT STUNDEN FROM WSTBUCHUNG WHERE PROJNUM LIKE :projnum";
                command.Parameters.Add("projnum", OracleDbType.Varchar2).Value = lprojectNums[comboBox2.SelectedIndex];

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                        {
                            projekreKonyveltOrak += float.Parse(reader.GetString(0).Replace(separatorBad, separatorGood));
                        }
                    }
                }
            }
        }

        private void UpdateProjectLabels()
        {
            if (!listInit)
                return;

            if (IsAbsence(comboBox2.Text) || comboBox2.Text == "Külső projekt" || comboBox2.Text.Contains("002"))
            {
                label12.Text = "";
                label15.Text = "";
                label16.Text = "";
                return;
            }

            if (comboBox2.SelectedIndex == -1)
                return;

            int selectedIndex = comboBox2.SelectedIndex;

            label12.ForeColor = Color.DarkOrange;
            label16.ForeColor = Color.Green;

            label15.Text = "Projektre könyvelt órák:         " + projekreKonyveltOrak;

            if (lprojectWSTSoll[selectedIndex] == "-1")
            {
                label12.Text = "Projektre könyvelhető órák:   nincs meghatározva";
            }
            else
            {
                label12.Text = "Projektre könyvelhető órák:   " + lprojectWSTSoll[selectedIndex];

                if (leaNum[selectedIndex] != "-")
                {
                    label16.Text = lmotTyp[selectedIndex] != "-" ? leaNum[selectedIndex] + " - " + lmotTyp[selectedIndex] : leaNum[selectedIndex];
                }
                else
                {
                    label16.Text = "";
                }
            }

            if (lprojectWSTSoll[selectedIndex] != "-")
            {
                label15.ForeColor = projekreKonyveltOrak > float.Parse(lprojectWSTSoll[selectedIndex], nfi) ? Color.Red : Color.Green;
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            projekreKonyveltOrak = 0;

            UpdateProjectControls();
            LoadProjectBookedHours();
            UpdateProjectLabels();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            InitializeCustomComponents(dateTimePicker1.Value);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            InitializeCustomComponents(dateTimePicker1.Value);
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox3.SelectedIndex == -1)
            {
                label14.Text = "";
            }
            else
            {
                int estimatedHours = Convert.ToInt32(lZeit[comboBox3.SelectedIndex]);

                label14.Text = estimatedHours <= 8 && estimatedHours > 0 ? "A kiválasztott tevékenységre becsült munkaóra: " + lZeit[comboBox3.SelectedIndex] : "";
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            int remaining = textBox1.MaxLength - textBox1.Text.Length;

            label13.Text = $"255 / {remaining}";
        }

        private void comboBox3_TextChanged(object sender, EventArgs e)
        {
            label14.Text = "";
        }
    }
}