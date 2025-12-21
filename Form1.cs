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

                    // List of tables and filenames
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
            // Split large CSVs in bin/Debug
            string debugPath = Application.StartupPath;
            string[] csvFiles = Directory.GetFiles(debugPath, "*.csv");

            foreach (string csvFile in csvFiles)
            {
                FileInfo fileInfo = new FileInfo(csvFile);
                if (fileInfo.Length > 500000) // Split if >500KB
                {
                    SplitCsv(csvFile, 500); // Split into chunks of 500 rows
                }
            }

            MessageBox.Show("Large CSVs split complete! Check bin/Debug for part files.");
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

        private void buttonGenerateUpload_Click(object sender, EventArgs e)
        {
            string debugPath = Application.StartupPath;
            string[] csvFiles = Directory.GetFiles(debugPath, "*.csv").OrderBy(f => f).ToArray(); // Sort for consistent order

            int fileCount = 1;
            StreamWriter writer = null;
            int currentSize = 0;
            int maxSize = 300000; // 300KB limit per file to combine small ones

            for (int i = 0; i < csvFiles.Length; i++)
            {
                string fileName = Path.GetFileName(csvFiles[i]);
                string content = File.ReadAllText(csvFiles[i]);
                string partFlag = ""; // Default no part
                if (fileName.Contains("_part"))
                {
                    string baseName = fileName.Substring(0, fileName.IndexOf("_part"));
                    int totalParts = csvFiles.Count(f => Path.GetFileName(f).StartsWith(baseName + "_part"));
                    string partNum = fileName.Replace(baseName + "_part", "").Replace(".csv", "");
                    partFlag = $"\nPart {partNum} of {totalParts}";
                }
                string block = $"<DOCUMENT filename=\"{fileName}\">{partFlag}\n{content}\n</DOCUMENT>\n\n";
                int blockSize = Encoding.UTF8.GetByteCount(block);

                if (writer == null || currentSize + blockSize > maxSize)
                {
                    if (writer != null) writer.Close();
                    string partFileName = "upload_ready" + fileCount + ".txt";
                    writer = new StreamWriter(partFileName);
                    fileCount++;
                    currentSize = 0;
                }

                writer.Write(block);
                currentSize += blockSize;
            }

            if (writer != null) writer.Close();

            MessageBox.Show("Upload text generated! Check bin/Debug for upload_ready1.txt, upload_ready2.txt, etc.");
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

        private void SplitCsv(string filePath, int rowsPerFile)
        {
            string header = string.Empty;
            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length > 0)
            {
                header = lines[0];
                lines = lines.Skip(1).ToArray();
            }

            for (int i = 0; i < lines.Length; i += rowsPerFile)
            {
                string partFileName = Path.GetFileNameWithoutExtension(filePath) + "_part" + ((i / rowsPerFile) + 1) + ".csv";
                using (StreamWriter writer = new StreamWriter(partFileName))
                {
                    writer.WriteLine(header);
                    for (int j = i; j < i + rowsPerFile && j < lines.Length; j++)
                    {
                        writer.WriteLine(lines[j]);
                    }
                }
            }
            File.Delete(filePath); // Optional: delete original large file
        }
    }
}