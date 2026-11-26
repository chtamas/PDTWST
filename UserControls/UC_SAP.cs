using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Oracle.ManagedDataAccess.Client;

namespace PDTWST
{
    public partial class UC_SAP : UserControl
    {
        public UC_SAP()
        {
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ",";
            InitializeComponent();
        }

        List<string> uniqueLastNameSet = new List<string>();
        List<string> uniqueFirstNameSet = new List<string>();
        List<string> uniqueOUSet = new List<string>();
        List<string> uniqueEmployeIDSet = new List<string>();
        List<string> uniqueuserIDSet = new List<string>();
        List<string> fullNameList = new List<string>();

        List<string> projNumList = new List<string>();

        List<string> lName = new List<string>();
        List<string> lProjNum = new List<string>();
        List<string> lDatum = new List<string>();
        List<string> lZeit = new List<string>();
        List<string> lTaetigkeit = new List<string>();
        List<string> lBemerkung = new List<string>();
        List<string> lZeitStmp = new List<string>();
        List<bool> lSAP = new List<bool>();
        List<bool> lSAP2 = new List<bool>();

        List<string> lDBUserName = new List<string>();
        List<string> lDBFirstName = new List<string>();
        List<string> lDBLastName = new List<string>();
        List<string> lDBOu = new List<string>();
        List<string> lDBEmployeID = new List<string>();

        List<string> lDisplName = new List<string>();
        String DisplName = "";

        List<ClassSAPStat1> lSAPStat1 = new List<ClassSAPStat1>();
        List<ClassSAPStat2> lSAPStat2 = new List<ClassSAPStat2>();

        List<string> lProjNum2 = new List<string>();
        List<string> lName2 = new List<string>();
        List<string> lDatum2 = new List<string>();
        List<string> lZeit2 = new List<string>();
        List<string> lTaetigkeit2 = new List<string>();
        List<string> lBemerkung2 = new List<string>();
        List<string> lSAP_2 = new List<string>();

        List<string> lDisplName2 = new List<string>();

        int functionID = 0;

        int dbRows = 0;

        int listCounter = 0;

        NumberFormatInfo nfi = new NumberFormatInfo();

        System.Windows.Forms.ToolTip toolTip = new System.Windows.Forms.ToolTip();

        private void UCSAP_Load(object sender, EventArgs e)
        {

            /*pdTbutt2.Visible = false;
            pdTbutt2.Enabled = false;
            pdTbutt3.Visible = false;
            pdTbutt3.Enabled = false;*/

            dataGridView5.Visible = false;


            if (functionID == 0)
            {
                pdTbutt4.Enabled = false;
            }
            dateTimePicker1.MinDate = DateTime.Parse("2025.04.01");
            dateTimePicker2.MinDate = DateTime.Parse("2025.04.01");
            nfi.NumberDecimalSeparator = ",";
            label7.Text = "Projektre fordított munkaórák";
            label8.Text = "Személyekre lebontott órák (betegség, szabadság nélkül!)";
            label11.Text = "Személyek projektszámokra összesítve";
            label12.Text = "Projektszámok egy szeméyre összesítve";

            ConnectionString dBConn = new ConnectionString();
            OracleConnection con = new OracleConnection();
            OracleConnectionStringBuilder ocsb = new OracleConnectionStringBuilder();

            ocsb.Password = dBConn.Password;
            ocsb.UserID = dBConn.UserID;

            string envVar = string.Empty;
            envVar = System.Environment.GetEnvironmentVariable("ADMIN");
            if (envVar != null)
            {
                ocsb.DataSource = dBConn.DataSourceOracleClient;
            }
            else
            {
                ocsb.DataSource = dBConn.DataSource;
            }

            OracleCommand oc = con.CreateCommand();

            oc.Connection = con;
            con.ConnectionString = ocsb.ConnectionString;
            con.Open();

            oc.CommandText = $"SELECT LASTNAME, FIRSTNAME, OU, EMPLOYEID, USERNAME, POSITION FROM USERSEC where (POSITION = 'MB' or POSITION = 'WST' or POSITION = 'FZG') AND (cussec02 = '1' or cussec02 = '2') order by lastname, firstname, employeid";

            OracleDataReader dr = oc.ExecuteReader();

            while (dr.Read())
            {
                uniqueLastNameSet.Add(dr.GetString(0));
                uniqueFirstNameSet.Add(dr.GetString(1));
                uniqueOUSet.Add(dr.GetString(2));
                uniqueEmployeIDSet.Add(dr.GetString(3).TrimStart('0'));
                uniqueuserIDSet.Add(dr.GetString(4));
            }

            dr.Dispose();

            oc.CommandText = "select projnum from wstbuchung group by projnum order by projnum";

            OracleDataReader dr2 = oc.ExecuteReader();

            while (dr2.Read())
            {
                projNumList.Add(dr2.GetString(0));
            }

            dr2.Dispose();
            con.Close();

            for (int j = 0; j < uniqueLastNameSet.Count; j++)
            {
                fullNameList.Add(uniqueLastNameSet.ElementAt(j) + " " + uniqueFirstNameSet.ElementAt(j) + " (" + uniqueOUSet.ElementAt(j) + ") - " + uniqueEmployeIDSet.ElementAt(j));
            }
            comboBox1.DataSource = fullNameList;

            comboBox2.DataSource = projNumList;

            List<string> columnNames = new List<string>();
            columnNames.Add("Név");
            columnNames.Add("Projektszám");
            columnNames.Add("Dátum");
            columnNames.Add("Óra");
            columnNames.Add("Tevékenység");
            columnNames.Add("Megjegyzés");

            DataGridViewCheckBoxColumn dgvChB1 = new DataGridViewCheckBoxColumn();
            dgvChB1.HeaderText = "Projektterv tábla";
            dataGridView1.Columns.Add(dgvChB1);

            DataGridViewCheckBoxColumn dgvChB2 = new DataGridViewCheckBoxColumn();
            dgvChB2.HeaderText = "Órelszámolás";
            dataGridView1.Columns.Add(dgvChB2);

            foreach (string columnName in columnNames)
            {
                DataGridViewTextBoxColumn dgvCN = new DataGridViewTextBoxColumn();
                dgvCN.HeaderText = columnName;

                dataGridView1.Columns.Add(dgvCN);
            }

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkRed;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11F, FontStyle.Bold);
            dataGridView1.RowsDefaultCellStyle.Font = new System.Drawing.Font("Arial", 9F, FontStyle.Regular);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView1.GridColor = Color.Black;

            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.AntiqueWhite;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;
            dataGridView1.AllowUserToAddRows = false;

            dataGridView1.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns[0].Width = 95;
            dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns[1].Width = 110;
            dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns[2].Width = 230;
            dataGridView1.Columns[2].ReadOnly = true;
            dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns[3].Width = 150;
            dataGridView1.Columns[3].ReadOnly = true;
            dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns[4].Width = 85;
            dataGridView1.Columns[4].ReadOnly = true;
            dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns[5].Width = 60;
            dataGridView1.Columns[5].ReadOnly = true;
            dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns[6].Width = 280;
            dataGridView1.Columns[6].ReadOnly = true;
            dataGridView1.Columns[6].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Columns[7].Width = 250;
            dataGridView1.Columns[7].ReadOnly = true;
            dataGridView1.Columns[7].SortMode = DataGridViewColumnSortMode.NotSortable;

            DataGridViewTextBoxColumn dgvCN2 = new DataGridViewTextBoxColumn();
            dgvCN2.HeaderText = "Projektszám";
            DataGridViewTextBoxColumn dgvCN3 = new DataGridViewTextBoxColumn();
            dgvCN3.HeaderText = "Órák";
            dataGridView2.Columns.Add(dgvCN2);
            dataGridView2.Columns.Add(dgvCN3);

            dataGridView2.EnableHeadersVisualStyles = false;
            dataGridView2.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkRed;
            dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11F, FontStyle.Bold);
            dataGridView2.RowsDefaultCellStyle.Font = new System.Drawing.Font("Arial", 9F, FontStyle.Regular);
            dataGridView2.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView2.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dataGridView2.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView2.GridColor = Color.Black;

            dataGridView2.DefaultCellStyle.SelectionBackColor = Color.AntiqueWhite;
            dataGridView2.DefaultCellStyle.SelectionForeColor = Color.Black;
            dataGridView2.AllowUserToAddRows = false;

            dataGridView2.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView2.Columns[0].Width = 250;
            dataGridView2.Columns[0].ReadOnly = true;
            dataGridView2.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView2.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView2.Columns[1].Width = 100;
            dataGridView2.Columns[1].ReadOnly = true;
            dataGridView2.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;

            DataGridViewTextBoxColumn dgvCN4 = new DataGridViewTextBoxColumn();
            dgvCN4.HeaderText = "Név";
            DataGridViewTextBoxColumn dgvCN5 = new DataGridViewTextBoxColumn();
            dgvCN5.HeaderText = "Órák";
            dataGridView3.Columns.Add(dgvCN4);
            dataGridView3.Columns.Add(dgvCN5);

            dataGridView3.EnableHeadersVisualStyles = false;
            dataGridView3.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkRed;
            dataGridView3.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11F, FontStyle.Bold);
            dataGridView3.RowsDefaultCellStyle.Font = new System.Drawing.Font("Arial", 9F, FontStyle.Regular);
            dataGridView3.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView3.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridView3.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dataGridView3.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView3.GridColor = Color.Black;

            dataGridView3.DefaultCellStyle.SelectionBackColor = Color.AntiqueWhite;
            dataGridView3.DefaultCellStyle.SelectionForeColor = Color.Black;
            dataGridView3.AllowUserToAddRows = false;

            dataGridView3.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView3.Columns[0].Width = 250;
            dataGridView3.Columns[0].ReadOnly = true;
            dataGridView3.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView3.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView3.Columns[1].Width = 100;
            dataGridView3.Columns[1].ReadOnly = true;
            dataGridView3.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;


            List<string> columnNames2 = new List<string>();
            columnNames2.Add("Projektszám");
            columnNames2.Add("Név");
            columnNames2.Add("Óra");

            DataGridViewCheckBoxColumn dgvChB3 = new DataGridViewCheckBoxColumn();
            dgvChB3.HeaderText = "Rögzítve";
            dataGridView4.Columns.Add(dgvChB3);

            foreach (string columnName in columnNames2)
            {
                DataGridViewTextBoxColumn dgvCN = new DataGridViewTextBoxColumn();
                dgvCN.HeaderText = columnName;

                dataGridView4.Columns.Add(dgvCN);
            }

            dataGridView4.EnableHeadersVisualStyles = false;
            dataGridView4.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkRed;
            dataGridView4.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11F, FontStyle.Bold);
            dataGridView4.RowsDefaultCellStyle.Font = new System.Drawing.Font("Arial", 9F, FontStyle.Regular);
            dataGridView4.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView4.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridView4.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dataGridView4.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView4.GridColor = Color.Black;

            dataGridView4.DefaultCellStyle.SelectionBackColor = Color.AntiqueWhite;
            dataGridView4.DefaultCellStyle.SelectionForeColor = Color.Black;
            dataGridView4.AllowUserToAddRows = false;

            dataGridView4.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView4.Columns[0].Width = 75;
            dataGridView4.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView4.Columns[0].ReadOnly = false;
            dataGridView4.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView4.Columns[1].Width = 170;
            dataGridView4.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView4.Columns[1].ReadOnly = true;
            dataGridView4.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView4.Columns[2].Width = 300;
            dataGridView4.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView4.Columns[3].ReadOnly = true;
            dataGridView4.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //dataGridView4.Columns[3].Width = 70;
            dataGridView4.Columns[3].ReadOnly = true;
            dataGridView4.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView4.Columns[3].ReadOnly = true;


            List<string> columnNames3 = new List<string>();
            columnNames3.Add("Név");
            columnNames3.Add("Projektszám");
            columnNames3.Add("Óra");

            foreach (string columnName in columnNames3)
            {
                DataGridViewTextBoxColumn dgvCN = new DataGridViewTextBoxColumn();
                dgvCN.HeaderText = columnName;

                dataGridView5.Columns.Add(dgvCN);
            }


            dataGridView5.EnableHeadersVisualStyles = false;
            dataGridView5.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkRed;
            dataGridView5.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11F, FontStyle.Bold);
            dataGridView5.RowsDefaultCellStyle.Font = new System.Drawing.Font("Arial", 9F, FontStyle.Regular);
            dataGridView5.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView5.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridView5.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dataGridView5.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView5.GridColor = Color.Black;

            dataGridView5.DefaultCellStyle.SelectionBackColor = Color.AntiqueWhite;
            dataGridView5.DefaultCellStyle.SelectionForeColor = Color.Black;
            dataGridView5.AllowUserToAddRows = false;

            dataGridView5.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView5.Columns[0].Width = 230;
            dataGridView5.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView5.Columns[0].ReadOnly = true;
            dataGridView5.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView5.Columns[1].Width = 270;
            dataGridView5.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView5.Columns[1].ReadOnly = true;
            dataGridView5.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //dataGridView5.Columns[2].Width = 70;
            dataGridView5.Columns[2].ReadOnly = true;
            dataGridView5.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView5.Columns[2].ReadOnly = true;




            toolTip.AutoPopDelay = 10000;
            toolTip.InitialDelay = 100;
            toolTip.ReshowDelay = 5000;
            toolTip.ShowAlways = true;
            toolTip.SetToolTip(this.dateTimePicker1, "Válaszd ki, hogy melyik dátumtól kezdődően szeretnél keresni");
            toolTip.SetToolTip(this.dateTimePicker2, "Válaszd ki, hogy melyik dátumig bezárólag szeretnél keresni");
            toolTip.SetToolTip(this.pdTbutt1, "Ezzel a kereséssel a megadott dátumok közötti könyveléseket tudod lekérdezni");
            toolTip.SetToolTip(this.comboBox1, "Válaszd ki, hogy melyik kollégára szeretnél keresni");
            toolTip.SetToolTip(this.pdTbutt2, "Ezzel a kereséssel a megadott dátumok között a kiválasztott kolléga könyveléseit tudod lekérdezni");
            toolTip.SetToolTip(this.comboBox2, "Válaszd ki, hogy melyik projektszámra szeretnél keresni");
            toolTip.SetToolTip(this.pdTbutt3, "Ezzel a kereséssel a megadott dátumok között a kiválasztott projektszám könyveléseit tudod lekérdezni");
            toolTip.SetToolTip(this.pdTbutt4, "A bal felső táblázat módosításait tudod menteni a gomb segítségével");
            toolTip.SetToolTip(this.pdTbutt5, "A bal alsó táblázat módosításait tudod menteni a gomb segítségével");

            AutoCompleteStringCollection collectionFullName = new AutoCompleteStringCollection();
            foreach (string item in fullNameList)
            {
                collectionFullName.Add(item);
            }

            comboBox1.AutoCompleteCustomSource = collectionFullName;
            comboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;

            AutoCompleteStringCollection collectionProjNum = new AutoCompleteStringCollection();
            foreach (string item in projNumList)
            {
                collectionProjNum.Add(item);
            }

            comboBox2.AutoCompleteCustomSource = collectionProjNum;
            comboBox2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox2.AutoCompleteSource = AutoCompleteSource.CustomSource;



        }

        private void GetStatistic(object sender, EventArgs e)
        {
            lSAPStat1.Clear();
            lSAPStat2.Clear();



            int index = 0;


            for (int i = 0; i < lProjNum.Count; i++)
            {
                index = lSAPStat1.FindIndex(x => x.projNum == lProjNum[i]);
                if (index != -1)
                {
                    lSAPStat1[index].zeit += Double.Parse(lZeit[i], nfi);
                }
                else
                {
                    lSAPStat1.Add(new ClassSAPStat1() { projNum = lProjNum[i], zeit = Double.Parse(lZeit[i], nfi) });
                }

            }

            dataGridView2.Rows.Clear();

            for (int i = 0; i < lSAPStat1.Count; i++)
            {
                dataGridView2.Rows.Add(lSAPStat1[i].projNum, lSAPStat1[i].zeit);
            }



            //for (int i = 0; i < lDisplName.Count; i++)
            for (int i = 0; i < lName.Count; i++)
            {

                listCounter = 0;
                foreach (String data2 in lDBUserName)
                {
                    if (data2 == lName[i])
                    {
                        DisplName = lDBLastName[listCounter] + " " + lDBFirstName[listCounter] + " (" + lDBOu[listCounter] + ") - " + lDBEmployeID[listCounter];
                    }
                    listCounter++;
                }

                index = lSAPStat2.FindIndex(x => x.name == DisplName);

                if (index != -1)
                {
                    if (lTaetigkeit[i] != "Betegszabadság" && lTaetigkeit[i] != "Szabadság")
                    {
                        lSAPStat2[index].zeit += Double.Parse(lZeit[i], nfi);
                    }
                }
                else
                {
                    if (lTaetigkeit[i] != "Betegszabadság" && lTaetigkeit[i] != "Szabadság")
                    {
                        lSAPStat2.Add(new ClassSAPStat2() { name = DisplName, zeit = Double.Parse(lZeit[i], nfi) });
                    }
                    else
                    {
                        lSAPStat2.Add(new ClassSAPStat2() { name = DisplName, zeit = 0 });
                    }

                }


            }

            dataGridView3.Rows.Clear();

            for (int i = 0; i < lSAPStat2.Count; i++)
            {
                dataGridView3.Rows.Add(lSAPStat2[i].name, lSAPStat2[i].zeit);
            }
        }
        private void RowsColor(Object sender, EventArgs e)
        {
            var i = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value is true && row.Cells[1].Value is false)
                {
                    row.Cells[0].ReadOnly = true;
                    var style = dataGridView1.Rows[i].DefaultCellStyle;
                    style.BackColor = Color.Cyan;
                    style.ForeColor = Color.Black;
                }
                else if (row.Cells[0].Value is false && row.Cells[1].Value is true)
                {
                    row.Cells[1].ReadOnly = true;
                    var style = dataGridView1.Rows[i].DefaultCellStyle;
                    style.BackColor = Color.Cyan;
                    style.ForeColor = Color.Black;
                }
                else if (row.Cells[0].Value is true && row.Cells[1].Value is true)
                {
                    row.Cells[0].ReadOnly = true;
                    row.Cells[1].ReadOnly = true;
                    var style = dataGridView1.Rows[i].DefaultCellStyle;
                    style.BackColor = Color.LightGreen;
                    style.ForeColor = Color.Black;
                }
                i++;
            }
        }

        private void search(int searchNum, object sender, EventArgs e)
        {
            //dataGridView5.Visible = false;
            dataGridView5.Rows.Clear();

            double sum = 0;

            lSAP.Clear();
            lSAP2.Clear();
            lName.Clear();
            lProjNum.Clear();
            lDatum.Clear();
            lZeit.Clear();
            lTaetigkeit.Clear();
            lBemerkung.Clear();
            lZeitStmp.Clear();

            lDBUserName.Clear();
            lDBFirstName.Clear();
            lDBLastName.Clear();
            lDBOu.Clear();
            lDBEmployeID.Clear();

            lDisplName.Clear();

            ConnectionString dBConn = new ConnectionString();
            OracleConnection con = new OracleConnection();
            OracleConnectionStringBuilder ocsb = new OracleConnectionStringBuilder();

            ocsb.Password = dBConn.Password;
            ocsb.UserID = dBConn.UserID;

            string envVar = string.Empty;
            envVar = System.Environment.GetEnvironmentVariable("ADMIN");
            if (envVar != null)
            {
                ocsb.DataSource = dBConn.DataSourceOracleClient;
            }
            else
            {
                ocsb.DataSource = dBConn.DataSource;
            }

            OracleCommand oc = con.CreateCommand();

            oc.Connection = con;
            con.ConnectionString = ocsb.ConnectionString;

            DateTime startDate = dateTimePicker1.Value.Date;
            DateTime endDate = dateTimePicker2.Value.Date;

            if(searchNum == 1)
            {
                oc.CommandText = $"SELECT * FROM WSTBUCHUNG WHERE DATUM BETWEEN '{startDate:yyyyMMdd}' AND '{endDate:yyyyMMdd}' order by datum";
            }
            else if (searchNum == 2)
            {
                oc.CommandText = $"SELECT * FROM WSTBUCHUNG WHERE DATUM BETWEEN '{startDate:yyyyMMdd}' AND '{endDate:yyyyMMdd}' AND USERNAME = '{uniqueuserIDSet[comboBox1.SelectedIndex]}' order by datum";
            }
            else if (searchNum == 3)
            {
                oc.CommandText = $"SELECT * FROM WSTBUCHUNG WHERE DATUM BETWEEN '{startDate:yyyyMMdd}' AND '{endDate:yyyyMMdd}' AND PROJNUM = '{comboBox2.Text}'order by datum";
            }

            OracleCommand oc2 = new OracleCommand("WSTBUCH_SETSAPFLAG", con);
            oc2.Connection = con;
            oc2.CommandType = System.Data.CommandType.StoredProcedure;

            con.Open();

            oc2.ExecuteNonQuery();

            OracleDataReader dr = oc.ExecuteReader();

            dbRows = 0;
            while (dr.Read())
            {
                if (dr.IsDBNull(0))
                {

                }
                else
                {
                    lName.Add(dr.GetString(0));
                }
                if (dr.IsDBNull(1))
                {

                }
                else
                {
                    lProjNum.Add(dr.GetString(1));
                }
                if (dr.IsDBNull(2))
                {

                }
                else
                {
                    lDatum.Add(dr.GetString(2));
                }
                if (dr.IsDBNull(3))
                {

                }
                else
                {
                    lZeit.Add(dr.GetString(3));
                    sum += Double.Parse(dr.GetString(3), nfi);
                }
                if (dr.IsDBNull(4))
                {

                }
                else
                {
                    lTaetigkeit.Add(dr.GetString(4));
                }
                if (dr.IsDBNull(5))
                {

                }
                else
                {
                    lBemerkung.Add(dr.GetString(5));
                }
                if (dr.IsDBNull(6))
                {

                }
                else
                {
                    lZeitStmp.Add(dr.GetString(6));
                }
                if (dr.IsDBNull(7))
                {

                }
                else
                {
                    if (dr.GetString(7) == "0")
                    {
                        lSAP.Add(false);
                    }
                    else if (dr.GetString(7) == "1")
                    {
                        lSAP.Add(true);
                    }
                }
                if (dr.IsDBNull(8))
                {

                }
                else
                {
                    if (dr.GetString(8) == "0")
                    {
                        lSAP2.Add(false);
                    }
                    else if (dr.GetString(8) == "1")
                    {
                        lSAP2.Add(true);
                    }
                }
                dbRows++;
            }
            dr.Dispose();
            label10.Text = sum.ToString();

            oc.CommandText = "SELECT USERNAME, FIRSTNAME, LASTNAME, OU, EMPLOYEID from USERSEC where CUSSEC02 != '0'";

            OracleDataReader dr2 = oc.ExecuteReader();

            while (dr2.Read())
            {
                if (!dr2.IsDBNull(0))
                {
                    lDBUserName.Add(dr2.GetString(0));
                }
                if (!dr2.IsDBNull(1))
                {
                    lDBFirstName.Add(dr2.GetString(1));
                }
                if (!dr2.IsDBNull(2))
                {
                    lDBLastName.Add(dr2.GetString(2));
                }
                if (!dr2.IsDBNull(3))
                {
                    lDBOu.Add(dr2.GetString(3));
                }
                if (!dr2.IsDBNull(4))
                {
                    lDBEmployeID.Add(dr2.GetString(4));
                }
            }
            dr2.Dispose();

            dataGridView1.Rows.Clear();

            for (int i = 0; i <= (dbRows - 1); i++)
            {

                listCounter = 0;
                foreach (String data2 in lDBUserName)
                {
                    if (data2 == lName[i])
                    {
                        DisplName = lDBLastName[listCounter] + " " + lDBFirstName[listCounter] + " (" + lDBOu[listCounter] + ") - " + lDBEmployeID[listCounter];
                    }
                    listCounter++;
                }



                dataGridView1.Rows.Add(lSAP[i], lSAP2[i], DisplName, lProjNum[i], lDatum[i], lZeit[i], lTaetigkeit[i], lBemerkung[i]);
            }

            lName2.Clear();
            lProjNum2.Clear();
            lDatum2.Clear();
            lZeit2.Clear();
            lTaetigkeit2.Clear();
            lBemerkung2.Clear();
            lSAP_2.Clear();

            if (searchNum == 1)
            {
                oc.CommandText = $"SELECT * FROM WSTBUCHUNG WHERE DATUM BETWEEN '{startDate:yyyyMMdd}' AND '{endDate:yyyyMMdd}' order by projnum, username, datum";
            }
            else if (searchNum == 2)
            {
                oc.CommandText = $"SELECT * FROM WSTBUCHUNG WHERE DATUM BETWEEN '{startDate:yyyyMMdd}' AND '{endDate:yyyyMMdd}' AND USERNAME = '{uniqueuserIDSet[comboBox1.SelectedIndex]}' order by projnum, username, datum";
            }
            else if (searchNum == 3)
            {
                oc.CommandText = $"SELECT * FROM WSTBUCHUNG WHERE DATUM BETWEEN '{startDate:yyyyMMdd}' AND '{endDate:yyyyMMdd}' AND PROJNUM = '{comboBox2.Text}' order by projnum, username, datum";
            }

            OracleDataReader dr3 = oc.ExecuteReader();

            while (dr3.Read())
            {
                if (dr3.IsDBNull(0))
                {
                    lName2.Add("-");
                }
                else
                {
                    lName2.Add(dr3.GetString(0));
                }

                if (dr3.IsDBNull(1))
                {
                    lProjNum2.Add("-");
                }
                else
                {
                    lProjNum2.Add(dr3.GetString(1));
                }

                if (dr3.IsDBNull(2))
                {
                    lDatum2.Add("20250132");
                }
                else
                {
                    lDatum2.Add(dr3.GetString(2));
                }

                if (dr3.IsDBNull(3))
                {
                    lZeit2.Add("0");
                }
                else
                {
                    lZeit2.Add(dr3.GetString(3));
                }

                if (dr3.IsDBNull(4))
                {
                    lTaetigkeit2.Add("-");
                }
                else
                {
                    lTaetigkeit2.Add(dr3.GetString(4));
                }

                if (dr3.IsDBNull(5))
                {
                    lBemerkung2.Add("-");
                }
                else
                {
                    lBemerkung2.Add(dr3.GetString(5));
                }

                if (dr3.IsDBNull(7))
                {
                    lSAP_2.Add("0");
                }
                else
                {
                    lSAP_2.Add(dr3.GetString(7));
                }
            }

            dr3.Dispose();
            con.Close();

            dataGridView4.Rows.Clear();

            bool newProjNum = false;
            bool newName = false;
            double dZeitProj = 0;
            double dZeitUser = 0;
            int addedRowCounter = 0;
            List<string> lUserName = new List<string>();
            List<double> dUserZeit = new List<double>();
            List<string> ldgv4SAP = new List<string>();
            bool bChangeRowColor = false;
            List<bool> lChangeRowColor = new List<bool>();
            List<int> lChangeRowColorInDGV = new List<int>();

            for (int i = 0; i < lName2.Count; i++)
            {
                lDisplName2.Clear();
                if (i > 0 && lName2[i] != lName2[i - 1]) //figyeli változik-e a usernév
                {
                    newName = true;
                }
                if ((i > 0 && lProjNum2[i] != lProjNum2[i - 1])) //figyeli változik-e a projektszám
                {
                    newProjNum = true;
                }


                if (newProjNum is false && newName is false) //ha sem a projektszám, sem a usernév nem változik
                {

                    Debug.WriteLine("bejöttem A");

                    dZeitProj += double.Parse(lZeit2[i], nfi);
                    dZeitUser += double.Parse(lZeit2[i], nfi);
                    if (lSAP_2[i] == "1")
                    {
                        bChangeRowColor = true;
                    }
                }
                else if (newProjNum is false && newName is true) //ha a usernév változik és a projektszám változatlan
                {

                    Debug.WriteLine("bejöttem B");

                    lUserName.Add(lName2[i - 1]);
                    dUserZeit.Add(dZeitUser);

                    if (bChangeRowColor is true)
                    {
                        lChangeRowColor.Add(true);
                        bChangeRowColor = false;
                    }
                    else
                    {
                        lChangeRowColor.Add(false);
                    }

                    dZeitUser = 0;
                    dZeitUser += double.Parse(lZeit2[i], nfi);

                    dZeitProj += double.Parse(lZeit2[i], nfi);

                    newName = false;

                    if (lSAP_2[i] == "1")
                    {
                        bChangeRowColor = true;
                    }
                }
                else if (newProjNum is true && i != (lName2.Count - 1)) //ha a projektszám változik és nem értünk a DB lekérdezés utolsó sorához
                {
                    lUserName.Add(lName2[i - 1]);
                    dUserZeit.Add(dZeitUser);

                    Debug.WriteLine("bejöttem C");

                    if (bChangeRowColor is true)
                    {
                        lChangeRowColor.Add(true);
                        bChangeRowColor = false;
                    }
                    else
                    {
                        lChangeRowColor.Add(false);
                    }

                    dataGridView4.Rows.Add(false, lProjNum2[i - 1], "", dZeitProj);
                    addedRowCounter++;

                    for (int j = 0; j < lUserName.Count; j++)
                    {
                        listCounter = 0;
                        foreach (String data2 in lDBUserName)
                        {
                            if (data2 == lUserName[j])
                            {
                                DisplName = lDBLastName[listCounter] + " " + lDBFirstName[listCounter] + " (" + lDBOu[listCounter] + ") - " + lDBEmployeID[listCounter];
                            }
                            listCounter++;
                        }

                        dataGridView4.Rows.Add(false, "", DisplName, dUserZeit[j]);
                        if (lChangeRowColor[j] is true)
                        {
                            lChangeRowColorInDGV.Add(addedRowCounter);
                        }
                        addedRowCounter++;
                    }

                    lChangeRowColor.Clear();
                    lUserName.Clear();
                    dUserZeit.Clear();
                    dZeitProj = 0;
                    dZeitUser = 0;
                    newProjNum = false;
                    newName = false;

                    dZeitProj += double.Parse(lZeit2[i], nfi);
                    dZeitUser += double.Parse(lZeit2[i], nfi);

                    if (lSAP_2[i] == "1")
                    {
                        bChangeRowColor = true;
                    }
                }
                else if (newProjNum is false && i == (lName2.Count - 1)) //a db lekérdezés utolsó sorában, ha a projektszám egyezik az előző sorban lévővel
                {
                    dZeitProj += double.Parse(lZeit2[i], nfi);
                    dZeitUser += double.Parse(lZeit2[i], nfi);

                    lUserName.Add(lName2[i]);
                    dUserZeit.Add(dZeitUser);

                    Debug.WriteLine("bejöttem D");

                    if (bChangeRowColor is true)
                    {
                        lChangeRowColor.Add(true);
                        bChangeRowColor = false;
                    }
                    else
                    {
                        lChangeRowColor.Add(false);
                    }

                    dataGridView4.Rows.Add(false, lProjNum2[i - 1], "", dZeitProj);
                    addedRowCounter++;

                    for (int j = 0; j < lUserName.Count; j++)
                    {
                        listCounter = 0;
                        foreach (String data2 in lDBUserName)
                        {
                            if (data2 == lUserName[j])
                            {
                                DisplName = (lDBLastName[listCounter] + " " + lDBFirstName[listCounter] + " (" + lDBOu[listCounter] + ") - " + lDBEmployeID[listCounter]);
                            }
                            listCounter++;
                        }
                        dataGridView4.Rows.Add(false, "", DisplName, dUserZeit[j]);
                        if (lChangeRowColor[j] is true)
                        {
                            lChangeRowColorInDGV.Add(addedRowCounter);
                        }
                        addedRowCounter++;
                    }

                    if (lSAP_2[i] == "1")
                    {
                        bChangeRowColor = true;
                    }

                }
                else if (newProjNum is true && i == (lName2.Count - 1)) //a db lekérdezés utolsó sorában, ha a projektszám nem egyezik az előző sorban lévővel
                {
                    Debug.WriteLine("bejöttem E"); 
                    if (i > 0)
                    {
                        lUserName.Add(lName2[i - 1]);
                    }
                    else
                    {
                        lUserName.Add(lName2[i]);
                    }
                    dUserZeit.Add(dZeitUser);


                    if (bChangeRowColor is true)
                    {
                        lChangeRowColor.Add(true);
                        bChangeRowColor = false;
                    }
                    else
                    {
                        lChangeRowColor.Add(false);
                    }

                    dataGridView4.Rows.Add(false, lProjNum2[i - 1], "", dZeitProj);
                    addedRowCounter++;

                    for (int j = 0; j < lUserName.Count; j++)
                    {
                        listCounter = 0;
                        foreach (String data2 in lDBUserName)
                        {
                            if (data2 == lUserName[j])
                            {
                                DisplName = lDBLastName[listCounter] + " " + lDBFirstName[listCounter] + " (" + lDBOu[listCounter] + ") - " + lDBEmployeID[listCounter];
                            }
                            listCounter++;
                        }
                        dataGridView4.Rows.Add(false, "", DisplName, dUserZeit[j]);
                        if (lChangeRowColor[j] is true)
                        {
                            lChangeRowColorInDGV.Add(addedRowCounter);
                        }
                        addedRowCounter++;
                    }

                    dataGridView4.Rows.Add(false, lProjNum2[i], "", lZeit2[i]);
                    addedRowCounter++;

                    dataGridView4.Rows.Add(false, "", DisplName, lZeit2[i]);


                    for (int j = 0; j < lUserName.Count; j++)
                    {
                        if (lChangeRowColor[j] is true)
                        {
                            lChangeRowColorInDGV.Add(addedRowCounter);
                        }
                    }

                    addedRowCounter++;

                    lChangeRowColor.Clear();
                    lUserName.Clear();
                    dUserZeit.Clear();
                    dZeitProj = 0;
                    dZeitUser = 0;
                    //newProjNum = false;
                    //newName = false;

                    lDisplName2.Clear();
                    listCounter = 0;
                    foreach (String data2 in lDBUserName)
                    {
                        if (data2 == lName2[i])
                        {
                            DisplName = lDBLastName[listCounter] + " " + lDBFirstName[listCounter] + " (" + lDBOu[listCounter] + ") - " + lDBEmployeID[listCounter];
                        }
                        listCounter++;
                    }

                }
                if (newProjNum is false && newName is false && i == (lName2.Count - 1)) //a db lekérdezés utolsó sorában, ha a projektszám és felhasználó név is egyezik az előző sorban lévővel
                {
                    Debug.WriteLine("bejöttem F");

                    lUserName.Add(lName2[i]);
                    dUserZeit.Add(dZeitUser);



                    if (bChangeRowColor is true)
                    {
                        lChangeRowColor.Add(true);
                        bChangeRowColor = false;
                    }
                    else
                    {
                        lChangeRowColor.Add(false);
                    }

                    if (lName2.Count > 1)
                    {
                        dataGridView4.Rows.Add(false, lProjNum2[i - 1], "", dZeitProj);
                        addedRowCounter++;

                        for (int j = 0; j < lUserName.Count; j++)
                        {
                            listCounter = 0;
                            foreach (String data2 in lDBUserName)
                            {
                                if (data2 == lUserName[j])
                                {
                                    DisplName = (lDBLastName[listCounter] + " " + lDBFirstName[listCounter] + " (" + lDBOu[listCounter] + ") - " + lDBEmployeID[listCounter]);
                                }
                                listCounter++;
                            }
                            dataGridView4.Rows.Add(false, "", DisplName, dUserZeit[j]);

                            if (lChangeRowColor[j] is true)
                            {
                                lChangeRowColorInDGV.Add(addedRowCounter);
                            }
                            addedRowCounter++;
                        }
                    }
                    else
                    {
                        dataGridView4.Rows.Add(false, lProjNum2[i], "", dZeitProj);
                        addedRowCounter++;

                        for (int j = 0; j < lUserName.Count; j++)
                        {
                            listCounter = 0;
                            foreach (String data2 in lDBUserName)
                            {
                                if (data2 == lUserName[j])
                                {
                                    DisplName = (lDBLastName[listCounter] + " " + lDBFirstName[listCounter] + " (" + lDBOu[listCounter] + ") - " + lDBEmployeID[listCounter]);
                                }
                                listCounter++;
                            }
                            dataGridView4.Rows.Add(false, "", DisplName, dUserZeit[j]);

                            if (lChangeRowColor[j] is true)
                            {
                                lChangeRowColorInDGV.Add(addedRowCounter);
                            }
                            addedRowCounter++;
                        }
                    }



                }
            }
            string dgvProjNum = "";
            bool newDgvProjNum = true;

            foreach (DataGridViewRow row in dataGridView4.Rows)
            {
                if (newDgvProjNum is false && row.Cells[1].Value != "" && row.Cells[1].Value != dgvProjNum)
                {
                    newDgvProjNum = true;
                }

                if (newDgvProjNum is true && row.Cells[1].Value != "")
                {
                    dgvProjNum = row.Cells[1].Value.ToString();
                    newDgvProjNum = false;
                }

                if (row.Cells[1].Value is "" && dgvProjNum != "Betegszabadság" && dgvProjNum != "Szabadság")
                {
                    row.Cells[0].ReadOnly = false;
                }
                else
                {
                    row.Cells[0].ReadOnly = true;
                }
            }

            foreach (int i in lChangeRowColorInDGV)
            {
                int rowcounter = 0;
                foreach (DataGridViewRow row in dataGridView4.Rows)
                {
                    if (rowcounter == i)
                    {
                        var style = dataGridView4.Rows[i].DefaultCellStyle;
                        style.BackColor = Color.Cyan;
                        style.ForeColor = Color.Black;
                        row.Cells[0].ReadOnly = true;
                    }
                    rowcounter++;
                }

            }
            lChangeRowColorInDGV.Clear();

            RowsColor(this, e);
            GetStatistic(this, e);

            //functionID = 1;
            pdTbutt4.Enabled = true;
        }

        private void pdTbutt1_Click(object sender, EventArgs e)
        {
            functionID = 1;
            search(1, this, e);
        }


        private void pdTbutt4_Click(object sender, EventArgs e)
        {
            ConnectionString dBConn = new ConnectionString();
            OracleConnection con = new OracleConnection();
            OracleConnectionStringBuilder ocsb = new OracleConnectionStringBuilder();

            ocsb.Password = dBConn.Password;
            ocsb.UserID = dBConn.UserID;

            string envVar = string.Empty;
            envVar = System.Environment.GetEnvironmentVariable("ADMIN");
            if (envVar != null)
            {
                ocsb.DataSource = dBConn.DataSourceOracleClient;
            }
            else
            {
                ocsb.DataSource = dBConn.DataSource;
            }

            OracleCommand oc = con.CreateCommand();

            oc.Connection = con;
            con.ConnectionString = ocsb.ConnectionString;

            int counter = 0;
            bool a = false;
            bool a2 = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool b = lSAP[counter];
                bool b2 = lSAP2[counter];
                if (row.Cells[0].Value.ToString() == "True")
                {
                    a = true;
                }
                else if (row.Cells[0].Value.ToString() == "False")
                {
                    a = false;
                }
                if (row.Cells[1].Value.ToString() == "True")
                {
                    a2 = true;
                }
                else if (row.Cells[1].Value.ToString() == "False")
                {
                    a2 = false;
                }

                if (a != b && a2 == b2)
                {
                    con.Open();
                    oc.CommandText = $"UPDATE WSTBUCHUNG SET SAP = '1' WHERE PROJNUM = '{row.Cells[3].Value}' AND USERNAME = '{lName[counter]}'";
                    oc.ExecuteNonQuery();
                    con.Close();
                }
                else if (a != b && a2 != b2)
                {
                    con.Open();
                    oc.CommandText = $"UPDATE WSTBUCHUNG SET SAP = '1', SAP2 = '1' WHERE PROJNUM = '{row.Cells[3].Value}' AND DATUM = '{row.Cells[4].Value}' AND STUNDEN = '{row.Cells[5].Value}' AND USERNAME = '{lName[counter]}' AND ZEITSTMP = '{lZeitStmp[counter]}'";
                    oc.ExecuteNonQuery();
                    con.Close();
                }
                else if (a == b && a2 != b2)
                {
                    con.Open();
                    oc.CommandText = $"UPDATE WSTBUCHUNG SET SAP2 = '1' WHERE PROJNUM = '{row.Cells[3].Value}' AND DATUM = '{row.Cells[4].Value}' AND STUNDEN = '{row.Cells[5].Value}' AND USERNAME = '{lName[counter]}' AND ZEITSTMP = '{lZeitStmp[counter]}'";
                    oc.ExecuteNonQuery();
                    con.Close();
                }
                counter++;
            }
            if (functionID == 1)
            {
                pdTbutt1_Click(this, e);
            }
            else if (functionID == 2)
            {
                pdTbutt2_Click(this, e);
            }
            else if (functionID == 3)
            {
                pdTbutt3_Click(this, e);
            }
        }

        private void pdTbutt2_Click(object sender, EventArgs e)
        {
            pdTbutt4.Enabled = true;
            functionID = 2;
            search(2, this, e);
        }

        private void pdTbutt3_Click(object sender, EventArgs e)
        {
            pdTbutt4.Enabled = true;
            functionID = 3;
            search(3, this, e);
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView5.Visible = true;

            List<string> lwstProjNum = new List<string>();
            List<string> lwstStunden = new List<string>();

            DateTime startDate = dateTimePicker1.Value.Date;
            DateTime endDate = dateTimePicker2.Value.Date;

            string dbUsername = "";

            DataGridView dgv = dataGridView3 as DataGridView;
            string name = dgv.Rows[dgv.CurrentRow.Index].Cells[0].Value.ToString();

            ConnectionString dBConn = new ConnectionString();
            OracleConnection con = new OracleConnection();
            OracleConnectionStringBuilder ocsb = new OracleConnectionStringBuilder();

            ocsb.Password = dBConn.Password;
            ocsb.UserID = dBConn.UserID;

            string envVar = string.Empty;
            envVar = System.Environment.GetEnvironmentVariable("ADMIN");
            if (envVar != null)
            {
                ocsb.DataSource = dBConn.DataSourceOracleClient;
            }
            else
            {
                ocsb.DataSource = dBConn.DataSource;
            }

            OracleCommand oc = con.CreateCommand();

            oc.Connection = con;
            con.ConnectionString = ocsb.ConnectionString;
            con.Open();

            oc.CommandText = $"select username from usersec where employeid = '{name.Substring((name.Length - 8), 8)}'";

            OracleDataReader dr = oc.ExecuteReader();

            while (dr.Read())
            {
                dbUsername = dr.GetString(0);
            }

            dr.Dispose();

            oc.CommandText = $"select projnum, stunden from wstbuchung where datum between '{startDate:yyyyMMdd}' AND '{endDate:yyyyMMdd}' and username = '{dbUsername}' order by projnum, username, datum";

            OracleDataReader dr2 = oc.ExecuteReader();

            while (dr2.Read())
            {
                lwstProjNum.Add(dr2.GetString(0));
                lwstStunden.Add(dr2.GetString(1));
            }

            dr2.Dispose();

            dataGridView5.Rows.Clear();

            dataGridView5.Rows.Add(name, "", "");

            bool newProjNum = false;
            double dstundenSum = 0;

            for (int i = 0; i < lwstProjNum.Count; i++)
            {
                if (i > 0 && lwstProjNum[i] != lwstProjNum[i - 1]) //ha az aktuális sorban lévő projektszám különbözik az előző sorban lévőtől
                {
                    newProjNum = true;
                }
                if (newProjNum is false)
                {
                    dstundenSum += double.Parse(lwstStunden[i]);
                }
                if (newProjNum is true && i != lwstProjNum.Count - 1) //ha a projektszám különbözik az előző sorban lévőtől és nem a lekérdezés utolsó sorában vagyunk 
                {
                    dataGridView5.Rows.Add("", lwstProjNum[i - 1], dstundenSum);
                    dstundenSum = 0;
                    dstundenSum += double.Parse(lwstStunden[i]);
                    newProjNum = false;
                }
                else if (newProjNum is true && i == lwstProjNum.Count - 1) //ha a projektszám különbözik az előző sorban lévőtől és az utolsó sorban vagyunk
                {
                    dataGridView5.Rows.Add("", lwstProjNum[i - 1], dstundenSum);
                    dataGridView5.Rows.Add("", lwstProjNum[i], lwstStunden[i]);
                }
                else if (i > 0 && newProjNum is false && i == lwstProjNum.Count - 1)
                {
                    dataGridView5.Rows.Add("", lwstProjNum[i - 1], dstundenSum);
                }
                else if (i == 0 && newProjNum is false && i == lwstProjNum.Count - 1)
                {
                    dataGridView5.Rows.Add("", lwstProjNum[i], dstundenSum);
                }
            }

            con.Close();

        }

        private void pdTbutt5_Click(object sender, EventArgs e)
        {
            string projNum = "";
            bool newProjNum = true;

            foreach (DataGridViewRow row in dataGridView4.Rows)
            {
                if (newProjNum is false && projNum != row.Cells[1].Value)
                {
                    newProjNum = true;
                }
                if (row.Cells[1].Value != "" && newProjNum is true)
                {
                    projNum = row.Cells[1].Value.ToString();
                    newProjNum = false;
                }
                if (row.Cells[0].Value is true)
                {
                    string empID = row.Cells[2].Value.ToString();
                    string dbUsername = "";

                    ConnectionString dBConn = new ConnectionString();
                    OracleConnection con = new OracleConnection();
                    OracleConnectionStringBuilder ocsb = new OracleConnectionStringBuilder();

                    ocsb.Password = dBConn.Password;
                    ocsb.UserID = dBConn.UserID;

                    string envVar = string.Empty;
                    envVar = System.Environment.GetEnvironmentVariable("ADMIN");
                    if (envVar != null)
                    {
                        ocsb.DataSource = dBConn.DataSourceOracleClient;
                    }
                    else
                    {
                        ocsb.DataSource = dBConn.DataSource;
                    }

                    OracleCommand oc = con.CreateCommand();

                    oc.Connection = con;
                    con.ConnectionString = ocsb.ConnectionString;
                    con.Open();
                    oc.CommandText = $"select username from usersec where employeid = '{empID.Substring(empID.Length - 8, 8)}'";
                    OracleDataReader dr = oc.ExecuteReader();

                    while (dr.Read())
                    {
                        dbUsername = dr.GetString(0);
                    }

                    dr.Dispose();
                    

                    Debug.WriteLine("projektszám: " + projNum + " Név: " + empID + " törzsszám: " + empID.Substring(empID.Length - 8, 8) + " usernév: " + dbUsername);

                    oc.CommandText = $"update wstbuchung set SAP = '1' where username = '{dbUsername}' and projnum = '{projNum}'";
                    oc.ExecuteNonQuery();

                    con.Close();
                }
            }
            pdTbutt1_Click(this, e);
        }
    }
}
