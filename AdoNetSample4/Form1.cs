using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Configuration.Provider;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdoNetSample4
{
    public partial class Form1 : Form
    {
        DbConnection conn = null;
        DbProviderFactory fact = null;
        string connectionString = "";
        public Form1()
        {
            InitializeComponent();
            button1.Enabled = false;
            //Select* From books; Select* From Authors;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            conn.ConnectionString = connectionString;
            await conn.OpenAsync();
            DbCommand comm = conn.CreateCommand();
            comm.CommandText = @"WAITFOR DELAY '00:00:05';";
            comm.CommandText += textBox1.Text.ToString();
            DataTable table = new DataTable();
            using (DbDataReader reader = await comm.ExecuteReaderAsync())
            {
                int line = 0;
                do
                {
                    while (await reader.ReadAsync())
                    {
                        if (line == 0)
                        {
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                table.Columns.Add(reader.GetName(i));
                            }
                            line++;
                        }
                        DataRow row = table.NewRow();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            row[i] = await reader.GetFieldValueAsync<Object>(i);
                        }
                        table.Rows.Add(row);
                    }
                } while (reader.NextResult());
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = table;
            }
        }

        ///<summary>
        ///При загрузке окна выбираем фабрику для
        ///поставщика System.Data.SqlClient вызываем
        ///метод для получения строки подключения
        ///из конфигурациооного файла
        ///</summary>
        ///<param name="sender"></param>
        ///<param name="e"></param>
        private void Form1_Load(object sender, EventArgs e)
        {
            fact = DbProviderFactories.GetFactory("System.Data.SqlClient");
            conn = fact.CreateConnection();
            connectionString = GetConnectionStringByProvider("System.Data.SqlClient");
            if (connectionString == null)
            {
                MessageBox.Show("В конфигурационном файле нет требуемой строки подключения");
            }
        }
        ///<summary>
        ///Этот метод по имени поставщика данных
        ///считывает из конфигурационного файла
        ///и возвращает строку подключения, если
        ///эта строка есть в конфигурационном файле :)
        ///</summary>
        ///<param name="providerName"></param>
        ///<returns></returns>

        static string GetConnectionStringByProvider(string providerName)
        {
            string returnValue = null;
            //читаем все строки подключения из App.config
            ConnectionStringSettingsCollection settings = ConfigurationManager.ConnectionStrings;
            //Ищем и возввращаем строку подключения для providerName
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 3)
                button1.Enabled = true;
            else
                button1.Enabled = false;
        }

        ///<summary>
        ///управление доступностью кнопки
        ///</summary>
        ///<param name="sender"></param>
        ///<param name="e"></param>
    }
}
