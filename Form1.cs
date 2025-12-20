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
            string connectionString = "Driver={c-treeACE ODBC Driver};Host=localhost;Port=6597;Database=ctreeSQL;UID=ADMIN;PWD=ADMIN;";
            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // List of tables and filenames (uppercase)
                    var tables = new Dictionary<string, string>
                    {
                        { "ACCOUNT", "account.csv" },
                        { "ACCOUNTARCHIVE", "accountarchive.csv" },
                        { "APPOINTMENT", "appointment.csv" },
                        { "AUDIT", "audit.csv" },
                        { "AUTHORIZATIONS", "authorizations.csv" },
                        { "BILLARCHIVE", "billarchive.csv" },
                        { "BILLS", "bills.csv" },
                        { "CAS", "cas.csv" },
                        { "CONDITION", "condition.csv" },
                        { "DOCTOR", "doctor.csv" },
                        { "DOCTORID", "doctorid.csv" },
                        { "FACILITIES", "facilities.csv" },
                        { "GUARANTOR", "guarantor.csv" },
                        { "PATIENT", "patient.csv" },
                        { "PAYOR", "payor.csv" },
                        { "PERSONALINJURY", "personalinjury.csv" },
                        { "PROFILES", "profiles.csv" },
                        { "REFERRALS", "referrals.csv" },
                        { "USERS", "users.csv" }
                    };

                    foreach (var table in tables)
                    {
                        try
                        {
                            string query = $"SELECT * FROM {table.Key}";
                            ExportToCsv(connection, query, table.Value);
                        }
                        catch (Exception exportEx)
                        {
                            MessageBox.Show($"Error exporting {table.Key}: {exportEx.Message}");
                        }
                    }

                    MessageBox.Show("Export complete! Check bin/Debug for CSVs (skipped failing tables).");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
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