using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Odbc;
using System.IO;

namespace EclipseDataStatsV6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonRunStats_Click(object sender, EventArgs e)
        {
        }

        private void buttonLoadProcedures_Click(object sender, EventArgs e)
        {
        }

        private void buttonExportNovember_Click(object sender, EventArgs e)
        {
            string connectionString = "Driver={c-treeACE ODBC Driver};Host=localhost;Port=6597;Database=ctreeSQL;UID=ADMIN;PWD=ADMIN;";
            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // List all tables using SQL query for debugging
                    string queryTables = "SELECT TBL FROM SYSTABLES";
                    using (OdbcCommand cmd = new OdbcCommand(queryTables, connection))
                    using (OdbcDataReader reader = cmd.ExecuteReader())
                    using (StreamWriter writer = new StreamWriter("tables.txt"))
                    {
                        while (reader.Read())
                        {
                            writer.WriteLine(reader.GetString(0));
                        }
                    }
                    MessageBox.Show("Tables listed in tables.txt for verification.");

                    MessageBox.Show("Connection successful!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}