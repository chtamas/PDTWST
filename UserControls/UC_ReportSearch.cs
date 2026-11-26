using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PDTWST
{
    public partial class UC_ReportSearch : UserControl
    {
        List<string> checkedListBoxItems = new List<string>();

        public UC_ReportSearch(List<string> input)
        {
            checkedListBoxItems = input;
            InitializeComponent();
        }

        private void UC_ReportSearch_Load(object sender, EventArgs e)
        {
            if (this.Name == "Filter1")
            {
                if (Global.filter1.Count == 0 || checkedListBoxItems.Count == Global.filter1.Count)
                {
                    foreach (string data in checkedListBoxItems)
                    {
                        checkedListBox1.Items.Add(data, true);
                    }
                }
                if (Global.filter1.Count > 0 && checkedListBoxItems.Count != Global.filter1.Count)
                {
                    foreach (string data in checkedListBoxItems)
                    {
                        if (Global.filter1.IndexOf(data) != -1)
                        {
                            checkedListBox1.Items.Add(data, true);
                        }
                        else
                        {
                            checkedListBox1.Items.Add(data, false);
                        }
                    }
                }
            }
            if (this.Name == "Filter2")
            {
                if (Global.filter2.Count == 0 || checkedListBoxItems.Count == Global.filter2.Count)
                {
                    foreach (string data in checkedListBoxItems)
                    {
                        checkedListBox1.Items.Add(data, true);
                    }
                }
                if (Global.filter2.Count > 0 && checkedListBoxItems.Count != Global.filter2.Count)
                {
                    foreach (string data in checkedListBoxItems)
                    {
                        if (Global.filter2.IndexOf(data) != -1)
                        {
                            checkedListBox1.Items.Add(data, true);
                        }
                        else
                        {
                            checkedListBox1.Items.Add(data, false);
                        }
                    }
                }
            }
            if (this.Name == "Filter3")
            {
                if (Global.filter3.Count == 0 || checkedListBoxItems.Count == Global.filter3.Count)
                {
                    foreach (string data in checkedListBoxItems)
                    {
                        checkedListBox1.Items.Add(data, true);
                    }
                }
                if (Global.filter3.Count > 0 && checkedListBoxItems.Count != Global.filter3.Count)
                {
                    foreach (string data in checkedListBoxItems)
                    {
                        if (Global.filter3.IndexOf(data) != -1)
                        {
                            checkedListBox1.Items.Add(data, true);
                        }
                        else
                        {
                            checkedListBox1.Items.Add(data, false);
                        }
                    }
                }
            }
            if (this.Name == "Filter4")
            {
                if (Global.filter4.Count == 0 || checkedListBoxItems.Count == Global.filter4.Count)
                {
                    foreach (string data in checkedListBoxItems)
                    {
                        checkedListBox1.Items.Add(data, true);
                    }
                }
                if (Global.filter4.Count > 0 && checkedListBoxItems.Count != Global.filter4.Count)
                {
                    foreach (string data in checkedListBoxItems)
                    {
                        if (Global.filter4.IndexOf(data) != -1)
                        {
                            checkedListBox1.Items.Add(data, true);
                        }
                        else
                        {
                            checkedListBox1.Items.Add(data, false);
                        }
                    }
                }
            }
            checkedListBox1.Sorted = true;
        }

        private void label1_MouseHover(object sender, EventArgs e)
        {
            label1.BackColor = Color.Gray;
        }

        private void label1_MouseLeave(object sender, EventArgs e)
        {
            label1.BackColor = Color.Transparent;
        }

        private void label2_MouseHover(object sender, EventArgs e)
        {
            label2.BackColor = Color.Gray;
        }

        private void label2_MouseLeave(object sender, EventArgs e)
        {
            label2.BackColor = Color.Transparent;
        }

        private void label3_MouseHover(object sender, EventArgs e)
        {
            label3.BackColor = Color.Gray;
        }

        private void label3_MouseLeave(object sender, EventArgs e)
        {
            label3.BackColor = Color.Transparent;
        }

        private void label4_MouseHover(object sender, EventArgs e)
        {
            label4.BackColor = Color.Gray;
        }

        private void label4_MouseLeave(object sender, EventArgs e)
        {
            label4.BackColor = Color.Transparent;
        }

        private void label5_MouseHover(object sender, EventArgs e)
        {
            label5.BackColor = Color.Gray;
        }

        private void label5_MouseLeave(object sender, EventArgs e)
        {
            label5.BackColor = Color.Transparent;
        }

        private void label4_Click(object sender, EventArgs e)
        {
            CheckedListBox clb = checkedListBox1 as CheckedListBox;
            for (int i = 0; i < clb.Items.Count; i++)
            {
                clb.SetItemChecked(i, false);
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            CheckedListBox clb = checkedListBox1 as CheckedListBox;
            for (int i = 0; i < clb.Items.Count; i++)
            {
                if (clb.GetItemChecked(i) is true)
                {
                    clb.SetItemCheckState(i, CheckState.Unchecked);
                }
                else
                {
                    clb.SetItemCheckState(i, CheckState.Checked);
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            CheckedListBox clb = checkedListBox1 as CheckedListBox;
            for (int i = 0; i < clb.Items.Count; i++)
            {
                clb.SetItemChecked(i, true);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.Name == "Filter1")
            {
                Global.filter1.Clear();
            }
            if (this.Name == "Filter2")
            {
                Global.filter2.Clear();
            }
            if (this.Name == "Filter3")
            {
                Global.filter3.Clear();
            }
            if (this.Name == "Filter4")
            {
                Global.filter4.Clear();
            }

            foreach (string item in checkedListBox1.Items)
            {
                if (checkedListBox1.GetItemChecked(checkedListBox1.FindStringExact(item)))
                {
                    if (this.Name == "Filter1")
                    {
                        Global.filter1.Add(item);
                    }
                    if (this.Name == "Filter2")
                    {
                        Global.filter2.Add(item);
                    }
                    if (this.Name == "Filter3")
                    {
                        Global.filter3.Add(item);
                    }
                    if (this.Name == "Filter4")
                    {
                        Global.filter4.Add(item);
                    }
                }
                
                if (checkedListBox1.CheckedItems.Count == checkedListBox1.Items.Count)
                {
                    if (Global.filter.IndexOf(item) != -1 && checkedListBox1.GetItemChecked(checkedListBox1.FindStringExact(item)) is true)
                    {
                        Global.filter.RemoveAt(Global.filter.IndexOf(item));
                    }
                }
                else if(checkedListBox1.CheckedItems.Count != checkedListBox1.Items.Count)
                {
                    if (Global.filter.IndexOf(item) == -1 && checkedListBox1.GetItemChecked(checkedListBox1.FindStringExact(item)) is true)
                    {
                        Global.filter.Add(item);
                    }
                    else if (Global.filter.IndexOf(item) != -1 && checkedListBox1.GetItemChecked(checkedListBox1.FindStringExact(item)) is false)
                    {
                        Global.filter.RemoveAt(Global.filter.IndexOf(item));
                    }
                }
            }
            Global.gridFilter = true;            
        }
    }
}
