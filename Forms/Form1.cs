using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace PDTWST
{
    public partial class Form1 : Form
    {
        private readonly List<UserControl> openUserControls = new List<UserControl>();
        private readonly List<Button> buttons = new List<Button>();

        private bool messageExit = false;
        private int exitCounter = 0;
        private string dbTyp = "";

        public string machineID = "";
        public string displRes = "";
        public string IP = "";

        public Form1()
        {
            InitializeComponent();

            label3.Visible = false;
            pdTbutt6.Visible = false;
            pdTbutt6.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeForm();

            //if (Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location).Contains(Global.userName)) - AUDI hálózati kapcsolathoz.
            if (true)
            {
                ConnectionString dbConn = new ConnectionString();

                dbTyp = dbConn.DB;
                label1.Text = Environment.UserName;

                OracleConnectionStringBuilder connectionBuilder = new OracleConnectionStringBuilder
                {
                    Password = dbConn.Password,
                    UserID = dbConn.UserID,
                    DataSource = Environment.GetEnvironmentVariable("ADMIN") != null ? dbConn.DataSourceOracleClient : dbConn.DataSource
                };

                // Tesztfelhasználók és jogosultsági szintjeik:
                // demo01–12: 1, demo13–15: 2, demo16: 3, demo17: 8,
                // demo18: 9, demo19: 10, demo20: 11.
                // A jogosultságok a felhasználónév átírásával tesztelhetõk.
                Global.userName = "demo01";

                using (OracleConnection con = new OracleConnection(connectionBuilder.ConnectionString))
                {
                    con.Open();

                    LoadUserData(con);
                    LoadMachineData();
                    WriteLog(con);
                }

                ApplyPermissions(e);

                // A demonstrációs változatban az SAP és Report modulok nem érhetõk el, mivel nem képezik a saját fejlesztés részét.
                pdTbutt3.Enabled = false;
                pdTbutt7.Enabled = false;

                buttons.AddRange(new Button[] { pdTbutt1, pdTbutt2, pdTbutt4, pdTbutt5, pdTbutt3, pdTbutt7, pdTbutt8 });
            }
            else
            {
                SetButtonState(pdTbutt5, false);
                SetButtonState(pdTbutt1, false);
                SetButtonState(pdTbutt2, false);
                SetButtonState(pdTbutt3, false);
                SetButtonState(pdTbutt4, false);
                SetButtonState(pdTbutt7, false);
                SetButtonState(pdTbutt8, false);

                label3.Text = "Az alkalmazás futtatása csak hálózatról lehetséges.\nKérlek futtasd az alkalmazást a megfelelõ helyrõl.";
                label3.ForeColor = Color.White;
                label3.Visible = true;

                pdTbutt6.Visible = true;
                pdTbutt6.Enabled = true;
            }
        }

        private void InitializeForm()
        {
            pictureBox3.Visible = true;

            label4.Text = "";
            label4.Visible = false;

            label6.Text = "";
            label6.Visible = false;

            label7.Text = "";
            label7.Visible = false;

            Text = "Prüffeld Digitalisierung Tool - Werkstatt Buchung";
        }

        private void LoadUserData(OracleConnection con)
        {
            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;
                command.CommandText = "SELECT CUSSEC02, FIRSTNAME, LASTNAME, OU, EMPLOYEID, POSITION FROM USERSEC WHERE USERNAME = :username";
                command.Parameters.Add("username", OracleDbType.Varchar2).Value = Global.userName;

                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                            Global.userSec = reader.GetString(0);

                        if (!reader.IsDBNull(1))
                            Global.firstName = reader.GetString(1);

                        if (!reader.IsDBNull(2))
                            Global.lastName = reader.GetString(2);

                        if (!reader.IsDBNull(3))
                            Global.ou = reader.GetString(3);

                        if (!reader.IsDBNull(4))
                            Global.employeID = reader.GetString(4);

                        if (!reader.IsDBNull(5))
                            Global.Position = reader.GetString(5);
                    }
                }
            }
        }

        private void LoadMachineData()
        {
            machineID = Environment.MachineName;

            Rectangle bounds = Screen.PrimaryScreen.Bounds;
            displRes = $"{bounds.Width} x {bounds.Height}";

            IP = "";

            foreach (NetworkInterface adapter in NetworkInterface.GetAllNetworkInterfaces())
            {
                IPInterfaceProperties properties = adapter.GetIPProperties();

                if (!properties.DnsSuffix.Contains("xy.xy"))
                    continue;

                foreach (UnicastIPAddressInformation address in properties.UnicastAddresses)
                {
                    if (address.Address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        IP = address.Address.ToString();
                    }
                }
            }
        }

        private void WriteLog(OracleConnection con)
        {
            using (OracleCommand command = con.CreateCommand())
            {
                command.BindByName = true;
                command.CommandText = "INSERT INTO LOG VALUES ('WST', :username, :deviceid, :ip, :dispres, :timestamp, 'execute PDT-WST')";

                command.Parameters.Add("username", OracleDbType.Varchar2).Value = Environment.UserName;
                command.Parameters.Add("deviceid", OracleDbType.Varchar2).Value = Environment.MachineName;
                command.Parameters.Add("ip", OracleDbType.Varchar2).Value = IP;
                command.Parameters.Add("dispres", OracleDbType.Varchar2).Value = displRes;
                command.Parameters.Add("timestamp", OracleDbType.Varchar2).Value = DateTime.Now.ToString();

                command.ExecuteNonQuery();
            }
        }

        private void SetButtonState(Button button, bool enabled)
        {
            button.Enabled = enabled;
            button.Visible = enabled;
        }

        private void SetMenuPermissions(bool button1, bool button2, bool button3, bool button4, bool button5, bool button7, bool button8)
        {
            SetButtonState(pdTbutt5, button5);
            SetButtonState(pdTbutt1, button1);
            SetButtonState(pdTbutt2, button2);
            SetButtonState(pdTbutt4, button4);
            SetButtonState(pdTbutt3, button3);
            SetButtonState(pdTbutt7, button7);
            SetButtonState(pdTbutt8, button8);
        }

        private void ApplyPermissions(EventArgs e)
        {
            switch (Global.userSec)
            {
                case "1":
                    SetMenuPermissions(true, false, false, false, true, false, false);

                    pdTbutt5_Click(this, e);
                    break;

                case "2":
                    SetMenuPermissions(true, false, false, true, true, false, true);

                    pdTbutt4.Location = new Point(379, 4);
                    pdTbutt8.Location = new Point(565, 4);

                    pdTbutt5_Click(this, e);
                    break;

                case "3":
                    SetMenuPermissions(true, true, false, true, false, false, true);

                    pdTbutt1.Location = new Point(7, 4);
                    pdTbutt2.Location = new Point(193, 4);
                    pdTbutt4.Location = new Point(379, 4);
                    pdTbutt8.Location = new Point(565, 4);

                    pdTbutt4_Click(this, e);
                    break;

                case "7":
                    SetMenuPermissions(false, false, true, true, false, false, false);

                    pdTbutt4.Location = new Point(193, 4);
                    pdTbutt3.Location = new Point(7, 4);

                    pdTbutt4_Click(this, e);
                    break;

                case "8":
                    SetMenuPermissions(true, true, true, true, true, true, true);

                    pdTbutt5_Click(this, e);
                    break;

                case "9":
                    SetMenuPermissions(false, false, false, true, false, false, false);

                    pdTbutt4.Location = new Point(7, 4);

                    pdTbutt4_Click(this, e);
                    break;

                case "10":
                    SetMenuPermissions(false, false, false, false, false, false, true);

                    pdTbutt8.Location = new Point(7, 4);

                    pdTbutt8_Click(this, e);
                    break;

                case "11":
                    SetMenuPermissions(true, false, false, false, true, false, true);

                    pdTbutt5.Location = new Point(7, 4);
                    pdTbutt1.Location = new Point(193, 4);
                    pdTbutt8.Location = new Point(379, 4);

                    pdTbutt5_Click(this, e);
                    break;

                default:
                    ShowNoPermission();
                    break;
            }
        }

        private void ShowNoPermission()
        {
            SetButtonState(pdTbutt5, false);
            SetButtonState(pdTbutt1, false);
            SetButtonState(pdTbutt2, false);
            SetButtonState(pdTbutt3, false);
            SetButtonState(pdTbutt4, false);
            SetButtonState(pdTbutt7, false);

            label3.Text = "Az adott felhasználónak nincs megfelelõ jogosultága a program használatához.";
            label3.ForeColor = Color.White;
            label3.Visible = true;

            pdTbutt6.Visible = true;
            pdTbutt6.Enabled = true;
        }

        private void LoadUserControl(UserControl userControl, Button button, bool updateUserName = false)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(userControl);

            if (updateUserName)
                label1.Text = Environment.UserName;

            ChangeButtonColor(button, userControl);
        }

        private void ChangeButtonColor(Button button, UserControl userControl)
        {
            foreach (Button menuButton in buttons)
                menuButton.BackColor = Color.DimGray;

            button.BackColor = Color.DarkRed;

            openUserControls.Add(userControl);

            userControl.Disposed += (sender, args) =>
            {
                openUserControls.Remove(userControl);

                if (openUserControls.Count == 0)
                    button.BackColor = SystemColors.Control;
            };
        }

        private void pdTbutt1_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_BookingSearch(), pdTbutt1);
        }

        private void pdTbutt2_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_SollIst(), pdTbutt2);
        }

        private void pdTbutt3_Click(object sender, EventArgs e)
        {
            // A demonstrációs változatban az SAP modul le van tiltva.
            //LoadUserControl(new UCSAP(), pdTbutt3);
        }

        private void pdTbutt4_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Calculations(), pdTbutt4);
        }

        private void pdTbutt5_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Booking(), pdTbutt5, true);
        }

        private void pdTbutt6_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void pdTbutt7_Click(object sender, EventArgs e)
        {
            // A demonstrációs változatban a Report modul le van tiltva.
            //LoadUserControl(new UC_Report(), pdTbutt7);
        }

        private void pdTbutt8_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Emotor(), pdTbutt8);
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            string closeFilePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "close.txt");

            messageExit = File.Exists(closeFilePath);

            if (!messageExit)
            {
                label4.Visible = false;
                label6.Visible = false;
                label7.Visible = false;

                exitCounter = 0;
            }

            label2.Text = DateTime.Now.ToString();

            label5.Visible = dbTyp == "Test" && !label5.Visible;

            if (messageExit)
            {
                label4.Visible = true;
                label6.Visible = !label6.Visible;
                label7.Visible = !label7.Visible;

                label4.Text = "Az alkalmazás frissítés végett ütemezetten ennyi idõ után bezár: " + (30 - exitCounter);

                exitCounter++;
            }

            if (exitCounter == 30)
                Close();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            switch (Global.userSec)
            {
                case "1":
                case "2":
                case "3":
                case "8":
                case "9":
                case "10":
                case "11":
                    break;

                default:
                    MessageBox.Show("Ehhez a jogosultsági szinthez nem tartozik súgódokumentum.");
                    return;
            }

            string pdfPath = Path.Combine(AppContext.BaseDirectory, "DOKU", $"HelpEdit{Global.userSec}.pdf");

            if (!File.Exists(pdfPath))
            {
                MessageBox.Show("A súgódokumentum nem található.");
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(pdfPath)
                {
                    UseShellExecute = true
                });
            }
            catch (Exception)
            {
                MessageBox.Show("A súgódokumentum megnyitása sikertelen.");
            }
        }

        private void Form1_LocationChanged(object sender, EventArgs e)
        {
            Global.PosX = Location.X;
            Global.PosY = Location.Y;
        }
    }
}