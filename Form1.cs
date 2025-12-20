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
            string connectionString = "Driver={FairCom 32bit ODBC Driver};Host=localhost;Port=6597;Database=ECLIPSE;UID=system;PWD=manager;";
            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                try
                {
                    connection.Open();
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