using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PDTWST
{
    public partial class UC_Report : UserControl
    {
        List<string> projnum = new List<string>();
        int checkdRadio = 0;
        string comboBox1SelectedText = string.Empty;

        List<string> username = new List<string>();
        List<string> projectnum = new List<string>();
        List<string> datum = new List<string>();
        List<string> stunden = new List<string>();
        List<string> aktivitaet = new List<string>();
        List<string> bemerkung = new List<string>();

        List<string> username2Dspl = new List<string>();

        List<string> ucListOrig = new List<string>();
        List<string> ucList2Orig = new List<string>();
        List<string> ucList3Orig = new List<string>();
        List<string> ucList4Orig = new List<string>();
        List<string> ucListFiltered = new List<string>();
        List<string> ucList2Filtered = new List<string>();
        List<string> ucList3Filtered = new List<string>();
        List<string> ucList4Filtered = new List<string>();
        List<string> ucListtoDisp = new List<string>();
        List<string> ucList2toDisp = new List<string>();
        List<string> ucList3toDisp = new List<string>();
        List<string> ucList4toDisp = new List<string>();

        NumberFormatInfo nfi = new NumberFormatInfo();

        string sqlOrig = string.Empty;

        public UC_Report()
        {
            nfi.NumberDecimalSeparator = ",";
            InitializeComponent();
        }

        private void UC_Report_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            projnum.Clear();
            dataGridView1.Columns.Clear();

            button2.Visible = false;
            button2.Enabled = false;
            button3.Visible = false;
            button3.Enabled = false;
            button4.Visible = false;
            button4.Enabled = false;
            button5.Visible = false;
            button5.Enabled = false;

            label3.Text = "";
            label4.Text = "";
            label5.Text = "";
            label6.Text = "";
            label7.Text = "";
            label8.Text = "";
            label12.Text = "";
            label13.Text = "";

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

            con.ConnectionString = ocsb.ConnectionString;
            con.Open();
            OracleCommand oc = con.CreateCommand();
            oc.Connection = con;
            oc.CommandText = "select projnum from wstbuchung group by projnum order by projnum";
            OracleDataReader dr = oc.ExecuteReader();

            while (dr.Read())
            {
                projnum.Add(dr.GetString(0));
            }

            oc.Dispose();
            con.Close();

            comboBox1.DataSource = projnum;

            AutoCompleteStringCollection collectionTaetigkeit = new AutoCompleteStringCollection();
            foreach (string item in projnum)
            {
                collectionTaetigkeit.Add(item);
            }

            comboBox1.AutoCompleteCustomSource = collectionTaetigkeit;
            comboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;

            DataTable dt = new DataTable();
            dt.Columns.Add("Projektszám");
            dt.Columns.Add("Név");
            dt.Columns.Add("Dátum");
            dt.Columns.Add("Órák");
            dt.Columns.Add("Tevékenység");
            dt.Columns.Add("Megjegyzés");



            dataGridView1.DataSource = dt;

            dataGridView1.Columns[0].Width = 200;
            dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns[1].Width = 200;
            dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns[2].Width = 100;
            dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns[3].Width = 100;
            dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns[4].Width = 300;
            dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.BackgroundColor = Color.FromArgb(64,64,64);

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkRed;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 13F, FontStyle.Bold);
            dataGridView1.RowsDefaultCellStyle.Font = new System.Drawing.Font("Arial", 11F, FontStyle.Regular);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView1.GridColor = Color.Black;

            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.AntiqueWhite;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        private void pdTbutt1_Click(object sender, EventArgs e)
        {
            Global.filter1.Clear();
            Global.filter2.Clear();
            Global.filter3.Clear();
            Global.filter4.Clear();
            Global.filter.Clear();

            sqlOrig = "select username, projnum, datum, stunden, aktivitaet, bemerkung from wstbuchung where projnum like '%" + comboBox1.Text + "%' order by datum, projnum";
            sql_Query(this, e, sqlOrig);
        }

        private void sql_Query(object sender, EventArgs e, string query)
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

            con.ConnectionString = ocsb.ConnectionString;
            con.Open();
            OracleCommand oc = con.CreateCommand();
            oc.Connection = con;
            oc.CommandText = query;
            OracleDataReader dr = oc.ExecuteReader();

            username.Clear();
            projectnum.Clear();
            datum.Clear();
            stunden.Clear();
            aktivitaet.Clear();
            bemerkung.Clear();
            username2Dspl.Clear();

            while (dr.Read())
            {
                if (!dr.IsDBNull(0))
                {
                    username.Add(dr.GetString(0));
                }
                if (!dr.IsDBNull(1))
                {
                    projectnum.Add(dr.GetString(1));
                }
                if (!dr.IsDBNull(2))
                {
                    string input = dr.GetString(2);
                    string datumdb = input.Substring(0, 4) + "." + input.Substring(4, 2) + "." + input.Substring(6, 2);
                    datum.Add(datumdb);
                }
                if (!dr.IsDBNull(3))
                {
                    stunden.Add(dr.GetString(3));
                }
                if (!dr.IsDBNull(4))
                {
                    aktivitaet.Add(dr.GetString(4));
                }
                if (!dr.IsDBNull(5))
                {
                    bemerkung.Add(dr.GetString(5));
                }
            }

            oc.CommandText = "select username, firstname, lastname, ou from usersec order by username";

            OracleDataReader dr2 = oc.ExecuteReader();



            while (dr2.Read())
            {
                foreach (string data in username)
                {
                    if (dr2.GetString(0) == data)
                    {
                        username2Dspl.Add(dr2.GetString(2) + " " + dr2.GetString(1) + " " + dr2.GetString(3));
                    }
                }
            }

            oc.Dispose();
            con.Close();

            DataTable dt = new DataTable();
            dt.Columns.Add("Projektszám");
            dt.Columns.Add("Név");
            dt.Columns.Add("Dátum");
            dt.Columns.Add("Órák");
            dt.Columns.Add("Tevékenység");
            dt.Columns.Add("Megjegyzés");


            ucListOrig.Clear();
            ucList2Orig.Clear();
            ucList3Orig.Clear();
            ucList4Orig.Clear();




            for (int i = 0; i < username.Count; i++)
            {
                dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);

                if (ucListOrig.IndexOf(username2Dspl[i]) == -1)
                {
                    ucListOrig.Add(username2Dspl[i]);
                }

                if (ucList2Orig.IndexOf(datum[i]) == -1)
                {
                    ucList2Orig.Add(datum[i]);
                }

                if (ucList3Orig.IndexOf(aktivitaet[i]) == -1)
                {
                    ucList3Orig.Add(aktivitaet[i]);
                }

                if (ucList4Orig.IndexOf(projectnum[i]) == -1)
                {
                    ucList4Orig.Add(projectnum[i]);
                }
            }

            delControl(this, e);

            dataGridView1.DataSource = dt;

            addFilterControl(this, e, ucListOrig, ucList2Orig, ucList3Orig, ucList4Orig);

            button2.Visible = true;
            button2.Enabled = true;
            button3.Visible = true;
            button3.Enabled = true;
            button4.Visible = true;
            button4.Enabled = true;
            button5.Visible = true;
            button5.Enabled = true;

            calculateTime(this, e);
        }


        private void button2_Click(object sender, EventArgs e)
        {
            foreach (Control ctr in this.Controls)
            {
                if (ctr.Name == "Filter1" && ctr.Visible is false)
                {
                    ctr.Visible = true;
                }
                else if (ctr.Name == "Filter1" && ctr.Visible is true)
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter4")
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter2")
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter3")
                {
                    ctr.Visible = false;
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (Control ctr in this.Controls)
            {
                if (ctr.Name == "Filter4" && ctr.Visible is false)
                {
                    ctr.Visible = true;
                }
                else if (ctr.Name == "Filter4" && ctr.Visible is true)
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter2")
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter3")
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter1")
                {
                    ctr.Visible = false;
                }
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            foreach (Control ctr in this.Controls)
            {
                if (ctr.Name == "Filter2" && ctr.Visible is false)
                {
                    ctr.Visible = true;
                }
                else if (ctr.Name == "Filter2" && ctr.Visible is true)
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter1")
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter3")
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter4")
                {
                    ctr.Visible = false;
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            foreach (Control ctr in this.Controls)
            {
                if (ctr.Name == "Filter3" && ctr.Visible is false)
                {
                    ctr.Visible = true;
                }
                else if (ctr.Name == "Filter3" && ctr.Visible is true)
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter1")
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter2")
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter4")
                {
                    ctr.Visible = false;
                }
            }
        }

        private void radioButtons_CheckdChanged(object sender, EventArgs e)
        {
            if (comboBox1SelectedText != "Szabadság" && comboBox1SelectedText != "Betegszabadság" && comboBox1SelectedText != "Külső Projekt")
            {
                label12.Text = comboBox1SelectedText.Substring(0, 4);
                label3.Text = comboBox1SelectedText.Substring(4, 4);
                label4.Text = comboBox1SelectedText.Substring(8, 3);
                label5.Text = comboBox1SelectedText.Substring(11, 3);
                label6.Text = comboBox1SelectedText.Substring(14, 3);
                label7.Text = comboBox1SelectedText.Substring(17, 3);
                label8.Text = comboBox1SelectedText.Substring(20, 3);

                if (radioButton7.Checked && checkdRadio != 7)
                {
                    checkdRadio = 7;
                    comboBox1.Text = comboBox1SelectedText.Substring(0, 4);
                    label12.BackColor = Color.Green;
                    label3.BackColor = Color.Gray;
                    label4.BackColor = Color.Gray;
                    label5.BackColor = Color.Gray;
                    label6.BackColor = Color.Gray;
                    label7.BackColor = Color.Gray;
                    label8.BackColor = Color.Gray;
                }

                if (radioButton1.Checked && checkdRadio != 1)
                {
                    checkdRadio = 1;
                    comboBox1.Text = comboBox1SelectedText.Substring(0, 8);
                    label12.BackColor = Color.Green;
                    label3.BackColor = Color.Green;
                    label4.BackColor = Color.Gray;
                    label5.BackColor = Color.Gray;
                    label6.BackColor = Color.Gray;
                    label7.BackColor = Color.Gray;
                    label8.BackColor = Color.Gray;
                }
                if (radioButton2.Checked && checkdRadio != 2)
                {
                    checkdRadio = 2;
                    comboBox1.Text = comboBox1SelectedText.Substring(0, 11);
                    label12.BackColor = Color.Green;
                    label3.BackColor = Color.Green;
                    label4.BackColor = Color.Green;
                    label5.BackColor = Color.Gray;
                    label6.BackColor = Color.Gray;
                    label7.BackColor = Color.Gray;
                    label8.BackColor = Color.Gray;
                }
                if (radioButton3.Checked && checkdRadio != 3)
                {
                    checkdRadio = 3;
                    comboBox1.Text = comboBox1SelectedText.Substring(0, 14);
                    label12.BackColor = Color.Green;
                    label3.BackColor = Color.Green;
                    label4.BackColor = Color.Green;
                    label5.BackColor = Color.Green;
                    label6.BackColor = Color.Gray;
                    label7.BackColor = Color.Gray;
                    label8.BackColor = Color.Gray;
                }
                if (radioButton4.Checked && checkdRadio != 4)
                {
                    checkdRadio = 4;
                    comboBox1.Text = comboBox1SelectedText.Substring(0, 17);
                    label12.BackColor = Color.Green;
                    label3.BackColor = Color.Green;
                    label4.BackColor = Color.Green;
                    label5.BackColor = Color.Green;
                    label6.BackColor = Color.Green;
                    label7.BackColor = Color.Gray;
                    label8.BackColor = Color.Gray;
                }
                if (radioButton5.Checked && checkdRadio != 5)
                {
                    checkdRadio = 5;
                    comboBox1.Text = comboBox1SelectedText.Substring(0, 20);
                    label12.BackColor = Color.Green;
                    label3.BackColor = Color.Green;
                    label4.BackColor = Color.Green;
                    label5.BackColor = Color.Green;
                    label6.BackColor = Color.Green;
                    label7.BackColor = Color.Green;
                    label8.BackColor = Color.Gray;
                }
                if (radioButton6.Checked && checkdRadio != 6)
                {
                    checkdRadio = 6;
                    comboBox1.Text = comboBox1SelectedText.Substring(0, 23);
                    label12.BackColor = Color.Green;
                    label3.BackColor = Color.Green;
                    label4.BackColor = Color.Green;
                    label5.BackColor = Color.Green;
                    label6.BackColor = Color.Green;
                    label7.BackColor = Color.Green;
                    label8.BackColor = Color.Green;
                }
            }
            hideFilters(this, e);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1SelectedText = comboBox1.Text;
            radioButton6.Checked = true;
            radioButtons_CheckdChanged(this, e);
            hideFilters(this, e);
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            hideFilters(this, e);
        }

        private void UC_Report_Click(object sender, EventArgs e)
        {
            hideFilters(this, e);
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            hideFilters(this, e);
        }

        private void hideFilters(object sender, EventArgs e)
        {
            foreach (Control ctr in this.Controls)
            {
                if (ctr.Name == "Filter1")
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter2")
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter3")
                {
                    ctr.Visible = false;
                }
                if (ctr.Name == "Filter4")
                {
                    ctr.Visible = false;
                }
            }
        }

        private void fireFilter(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Projektszám");
            dt.Columns.Add("Név");
            dt.Columns.Add("Dátum");
            dt.Columns.Add("Órák");
            dt.Columns.Add("Tevékenység");
            dt.Columns.Add("Megjegyzés");

            List<string> lprojnum = new List<string>();
            List<string> ldatum = new List<string>();
            List<string> lname = new List<string>();
            List<string> laktivitaet = new List<string>();


            foreach (string data in Global.filter)
            {
                if (data.Contains("T/2") is true)
                {
                    lprojnum.Add(data);
                }
                else if (data.Contains("2025.") is true)
                {
                    ldatum.Add(data);

                }
                else if (data.Contains("G/GE") is true)
                {
                    lname.Add(data);
                }
                else
                {
                    laktivitaet.Add(data);
                }
            }

            for (int i = 0; i < projectnum.Count; i++)
            {
                if (Global.filter.Count == 0)
                {
                    dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                }
                else
                {
                    //csak projektszámra szűrünk
                    if (lprojnum.Count > 0 && ldatum.Count == 0 && lname.Count == 0 && laktivitaet.Count == 0)
                    {
                        foreach (string data in lprojnum)
                        {
                            if (data == projectnum[i])
                            {
                                dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                            }
                        }
                    }
                    //csak dátumra szűrünk
                    else if (lprojnum.Count == 0 && ldatum.Count > 0 && lname.Count == 0 && laktivitaet.Count == 0)
                    {
                        foreach (string data in ldatum)
                        {
                            if (data == datum[i])
                            {
                                dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                            }
                        }
                    }
                    //csak névre szűrünk
                    else if (lprojnum.Count == 0 && ldatum.Count == 0 && lname.Count > 0 && laktivitaet.Count == 0)
                    {
                        foreach (string data in lname)
                        {
                            if (data == username2Dspl[i])
                            {
                                dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                            }
                        }
                    }
                    //csak tevékenységre szűrünk
                    else if (lprojnum.Count == 0 && ldatum.Count == 0 && lname.Count == 0 && laktivitaet.Count > 0)
                    {
                        foreach (string data in laktivitaet)
                        {
                            if (data == aktivitaet[i])
                            {
                                dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                            }
                        }
                    }
                    //projektszámra és dátumra szűrünk
                    else if (lprojnum.Count > 0 && ldatum.Count > 0 && lname.Count == 0 && laktivitaet.Count == 0)
                    {
                        bool projOK = false;
                        bool datumOK = false;
                        foreach (string data in lprojnum)
                        {
                            if (data == projectnum[i])
                            {
                                projOK = true;
                            }
                        }
                        foreach (string data in ldatum)
                        {
                            if (data == datum[i])
                            {
                                datumOK = true;
                            }
                        }
                        if (projOK && datumOK)
                        {
                            dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                        }
                    }
                    //projektszámra és névre szűrünk
                    else if (lprojnum.Count > 0 && ldatum.Count == 0 && lname.Count > 0 && laktivitaet.Count == 0)
                    {
                        bool projOK = false;
                        bool nameOK = false;
                        foreach (string data in lprojnum)
                        {
                            if (data == projectnum[i])
                            {
                                projOK = true;
                            }
                        }
                        foreach (string data in lname)
                        {
                            if (data == username2Dspl[i])
                            {
                                nameOK = true;
                            }
                        }
                        if (projOK && nameOK)
                        {
                            dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                        }
                    }
                    //projektszámra és aktivitásra szűrünk
                    else if (lprojnum.Count > 0 && ldatum.Count == 0 && lname.Count == 0 && laktivitaet.Count > 0)
                    {
                        bool projOK = false;
                        bool aktivitaetOK = false;
                        foreach (string data in lprojnum)
                        {
                            if (data == projectnum[i])
                            {
                                projOK = true;
                            }
                        }
                        foreach (string data in laktivitaet)
                        {
                            if (data == aktivitaet[i])
                            {
                                aktivitaetOK = true;
                            }
                        }
                        if (projOK && aktivitaetOK)
                        {
                            dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                        }
                    }
                    //névre és dátumra szűrünk
                    else if (lprojnum.Count == 0 && ldatum.Count > 0 && lname.Count > 0 && laktivitaet.Count == 0)
                    {
                        bool nameOK = false;
                        bool datumOK = false;
                        foreach (string data in lname)
                        {
                            if (data == username2Dspl[i])
                            {
                                nameOK = true;
                            }
                        }
                        foreach (string data in ldatum)
                        {
                            if (data == datum[i])
                            {
                                datumOK = true;
                            }
                        }
                        if (nameOK && datumOK)
                        {
                            dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                        }
                    }
                    //névre és aktivitásra szűrünk
                    else if (lprojnum.Count == 0 && ldatum.Count == 0 && lname.Count > 0 && laktivitaet.Count > 0)
                    {
                        bool nameOK = false;
                        bool aktivitaetOK = false;
                        foreach (string data in lname)
                        {
                            if (data == username2Dspl[i])
                            {
                                nameOK = true;
                            }
                        }
                        foreach (string data in laktivitaet)
                        {
                            if (data == aktivitaet[i])
                            {
                                aktivitaetOK = true;
                            }
                        }
                        if (nameOK && aktivitaetOK)
                        {
                            dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                        }
                    }
                    //dátumra és aktivitásra szűrünk
                    else if (lprojnum.Count == 0 && ldatum.Count > 0 && lname.Count == 0 && laktivitaet.Count > 0)
                    {
                        bool datumOK = false;
                        bool aktivitaetOK = false;
                        foreach (string data in ldatum)
                        {
                            if (data == datum[i])
                            {
                                datumOK = true;
                            }
                        }
                        foreach (string data in laktivitaet)
                        {
                            if (data == aktivitaet[i])
                            {
                                aktivitaetOK = true;
                            }
                        }
                        if (datumOK && aktivitaetOK)
                        {
                            dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                        }
                    }
                    //projektszámra, névre és dátumra szűrünk
                    else if (lprojnum.Count > 0 && ldatum.Count > 0 && lname.Count > 0 && laktivitaet.Count == 0)
                    {
                        bool projOK = false;
                        bool datumOK = false;
                        bool nameOK = false;
                        foreach (string data in lprojnum)
                        {
                            if (data == projectnum[i])
                            {
                                projOK = true;
                            }
                        }
                        foreach (string data in ldatum)
                        {
                            if (data == datum[i])
                            {
                                datumOK = true;
                            }
                        }
                        foreach (string data in lname)
                        {
                            if (data == username2Dspl[i])
                            {
                                nameOK = true;
                            }
                        }
                        if (projOK && datumOK && nameOK)
                        {
                            dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                        }
                    }
                    //projektszámra, névre és aktivitásra szűrünk
                    else if (lprojnum.Count > 0 && ldatum.Count == 0 && lname.Count > 0 && laktivitaet.Count > 0)
                    {
                        bool projOK = false;
                        bool aktivitaetOK = false;
                        bool nameOK = false;
                        foreach (string data in lprojnum)
                        {
                            if (data == projectnum[i])
                            {
                                projOK = true;
                            }
                        }
                        foreach (string data in laktivitaet)
                        {
                            if (data == aktivitaet[i])
                            {
                                aktivitaetOK = true;
                            }
                        }
                        foreach (string data in lname)
                        {
                            if (data == username2Dspl[i])
                            {
                                nameOK = true;
                            }
                        }
                        if (projOK && aktivitaetOK && nameOK)
                        {
                            dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                        }
                    }
                    //névre, dátumra és aktivitásra szűrünk
                    else if (lprojnum.Count == 0 && ldatum.Count > 0 && lname.Count > 0 && laktivitaet.Count > 0)
                    {
                        bool datumOK = false;
                        bool aktivitaetOK = false;
                        bool nameOK = false;
                        foreach (string data in ldatum)
                        {
                            if (data == datum[i])
                            {
                                datumOK = true;
                            }
                        }
                        foreach (string data in laktivitaet)
                        {
                            if (data == aktivitaet[i])
                            {
                                aktivitaetOK = true;
                            }
                        }
                        foreach (string data in lname)
                        {
                            if (data == username2Dspl[i])
                            {
                                nameOK = true;
                            }
                        }
                        if (datumOK && aktivitaetOK && nameOK)
                        {
                            dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                        }
                    }
                    //projektszámra, dátumra és aktivitásra szűrünk
                    else if (lprojnum.Count > 0 && ldatum.Count > 0 && lname.Count == 0 && laktivitaet.Count > 0)
                    {
                        bool datumOK = false;
                        bool aktivitaetOK = false;
                        bool projOK = false;
                        foreach (string data in ldatum)
                        {
                            if (data == datum[i])
                            {
                                datumOK = true;
                            }
                        }
                        foreach (string data in laktivitaet)
                        {
                            if (data == aktivitaet[i])
                            {
                                aktivitaetOK = true;
                            }
                        }
                        foreach (string data in lprojnum)
                        {
                            if (data == projectnum[i])
                            {
                                projOK = true;
                            }
                        }
                        if (datumOK && aktivitaetOK && projOK)
                        {
                            dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                        }
                    }
                    //projektszámra, dátumra, névre és aktivitásra szűrünk
                    else if (lprojnum.Count > 0 && ldatum.Count > 0 && lname.Count > 0 && laktivitaet.Count > 0)
                    {
                        bool datumOK = false;
                        bool aktivitaetOK = false;
                        bool projOK = false;
                        bool nameOK = false;
                        foreach (string data in ldatum)
                        {
                            if (data == datum[i])
                            {
                                datumOK = true;
                            }
                        }
                        foreach (string data in laktivitaet)
                        {
                            if (data == aktivitaet[i])
                            {
                                aktivitaetOK = true;
                            }
                        }
                        foreach (string data in lprojnum)
                        {
                            if (data == projectnum[i])
                            {
                                projOK = true;
                            }
                        }
                        foreach (string data in lname)
                        {
                            if (data == username2Dspl[i])
                            {
                                nameOK = true;
                            }
                        }
                        if (datumOK && aktivitaetOK && projOK && nameOK)
                        {
                            dt.Rows.Add(projectnum[i], username2Dspl[i], datum[i], stunden[i], aktivitaet[i], bemerkung[i]);
                        }
                    }
                }
            }

            dataGridView1.DataSource = dt;
            delControl(this, e);

            addFilterControl(this, e, ucListOrig, ucList2Orig, ucList3Orig, ucList4Orig);
            calculateTime(this, e);
        }

        private void calculateTime(object sender, EventArgs e)
        {
            double hours = 0;
            DataGridView dgv = dataGridView1 as DataGridView;
            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                hours += double.Parse(dgv.Rows[i].Cells[3].Value.ToString(), nfi);
            }
            label13.Text = "Könyvelt órák összesen: " + hours.ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Global.gridFilter is true)
            {
                Global.gridFilter = false;
                fireFilter(this, e);
                hideFilters(this, e);
            }
        }

        private void delControl(object sender, EventArgs e)
        {
            for (int i = this.Controls.Count - 1; i >= 0; i--)
            {
                if (this.Controls[i].Name == "Filter1" ||
                        this.Controls[i].Name == "Filter2" ||
                        this.Controls[i].Name == "Filter3" ||
                        this.Controls[i].Name == "Filter4")
                {
                    this.Controls.RemoveAt(i);
                }
            }
        }

        private void addFilterControl(object sender, EventArgs e, List<string> list1, List<string> list2, List<string> list3, List<string> list4)
        {
            UC_ReportSearch uc_1 = new UC_ReportSearch(list1);
            Control uc1 = uc_1;
            uc1.Location = new Point(button2.Location.X, button2.Location.Y + 22);
            uc1.Name = "Filter1";
            uc1.Visible = false;
            this.Controls.Add(uc1);
            uc1.BringToFront();

            UC_ReportSearch uc_2 = new UC_ReportSearch(list2);
            Control uc2 = uc_2;
            uc2.Location = new Point(button4.Location.X, button4.Location.Y + 22);
            uc2.Name = "Filter2";
            uc2.Visible = false;
            this.Controls.Add(uc2);
            uc2.BringToFront();

            UC_ReportSearch uc_3 = new UC_ReportSearch(list3);
            Control uc3 = uc_3;
            uc3.Location = new Point(button5.Location.X, button5.Location.Y + 22);
            uc3.Name = "Filter3";
            uc3.Visible = false;
            this.Controls.Add(uc3);
            uc3.BringToFront();

            UC_ReportSearch uc_4 = new UC_ReportSearch(list4);
            Control uc4 = uc_4;
            uc4.Location = new Point(button3.Location.X, button3.Location.Y + 22);
            uc4.Name = "Filter4";
            uc4.Visible = false;
            this.Controls.Add(uc4);
            uc4.BringToFront();
        }
    }
}
