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
            string connectionString = "Driver={FairCom 32bit ODBC Driver};Host=localhost;Port=6597;Database=ECLIPSE;UID=system;PWD=manager;";
            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // List all tables for debugging
                    DataTable schema = connection.GetSchema("Tables");
                    using (StreamWriter writer = new StreamWriter("tables.txt"))
                    {
                        foreach (DataRow row in schema.Rows)
                        {
                            writer.WriteLine(row["TABLE_NAME"].ToString());
                        }
                    }
                    MessageBox.Show("Tables listed in tables.txt for verification.");

                    // Export account table for November 2025
                    string queryAccount = "SELECT * FROM ACCOUNT WHERE entrydate >= '2025-11-01' AND entrydate <= '2025-11-30'";
                    ExportToCsv(connection, queryAccount, "account_nov.csv");

                    // Export cpt table
                    string queryCpt = "SELECT * FROM CPT";
                    ExportToCsv(connection, queryCpt, "cpt.csv");

                    // Export patient table
                    string queryPatient = "SELECT * FROM PATIENT";
                    ExportToCsv(connection, queryPatient, "patient.csv");

                    // Export doctor table
                    string queryDoctor = "SELECT * FROM DOCTOR";
                    ExportToCsv(connection, queryDoctor, "doctor.csv");

                    // Export users table
                    string queryUsers = "SELECT * FROM USERS";
                    ExportToCsv(connection, queryUsers, "users.csv");

                    MessageBox.Show("Export successful! CSVs created in bin/Debug folder.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void ExportToCsv(OdbcConnection connection, string query, string fileName)
        {
            using (OdbcCommand command = new OdbcCommand(query, connection))
            using (OdbcDataReader reader = command.ExecuteReader())
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                // Write headers
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    writer.Write(reader.GetName(i));
                    if (i < reader.FieldCount - 1) writer.Write(",");
                }
                writer.WriteLine();

                // Write data rows
                while (reader.Read())
                {
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        string value = reader[i].ToString().Replace("\"", "\"\"");
                        writer.Write("\"" + value + "\"");
                        if (i < reader.FieldCount - 1) writer.Write(",");
                    }
                    writer.WriteLine();
                }
            }
        }
    }
}