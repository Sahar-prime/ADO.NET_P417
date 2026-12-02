using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Oledb_Project
{
    public partial class Form1 : Form
    {
        DbConnection conn = null;
        DbProviderFactory fact = null;
        string providerName = "";
        public Form1()
        {
            InitializeComponent();
            //string conn_string = ConfigurationManager.ConnectionStrings["MyConnString"].ConnectionString;
            button1.Enabled = false;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataTable t = DbProviderFactories.GetFactoryClasses();
            dataGridView1.DataSource = t;
            comboBox1.Items.Clear();
            foreach (DataRow dr in t.Rows)
            {
                comboBox1.Items.Add(dr["InvariantName"]);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            fact = DbProviderFactories.GetFactory(comboBox1.SelectedItem.ToString());
            conn = fact.CreateConnection();
            providerName = getConnectionStringByProvider(comboBox1.SelectedItem.ToString());
            textBox2.Text = providerName;
        }
        private string getConnectionStringByProvider(string providerName)
        {
            string returnValue = null;
            ConnectionStringSettingsCollection settings = ConfigurationManager.ConnectionStrings;
            if (settings != null)
            {
                foreach (ConnectionStringSettings cs in settings)
                {
                    if (cs.ProviderName == providerName)
                    {
                        returnValue = cs.ConnectionString;
                        break;
                    }
                }
            }
            return returnValue;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            conn.ConnectionString = textBox2.Text.ToString();
            DbDataAdapter adapter = fact.CreateDataAdapter();
            adapter.SelectCommand = conn.CreateCommand();
            adapter.SelectCommand.CommandText = textBox1.Text.ToString();
            //DataTable table = new DataTable();
            DataSet table = new DataSet(); // Временно
            adapter.Fill(table);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = table.Tables[0];
            DataViewManager dvm = new DataViewManager(table);
            dvm.DataViewSettings[0].RowFilter = "Id < 100";
            dvm.DataViewSettings[0].Sort = "LastName desc";//ASC

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = dvm.CreateDataView(table.Tables[0]);
            //SELECT * FROM Authors

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length >= 5)
                button1.Enabled = true;
            else
                button1.Enabled = false;
        }
    }
}
