using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;

namespace DiplomAlpha
{
    public partial class ProfLog : Form
    {
        public ProfLog()
        {
            InitializeComponent();
        }

        void LogProfileAction(int employedId, string action, string performedby)
        {
            string connectionString = @"Data Source=eye.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO ProfileLog (EmployeeId, Action, PerformedBy) VALUES (@id ,@act, @who)";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", employedId);
                    cmd.Parameters.AddWithValue("@act", employedId);
                    cmd.Parameters.AddWithValue("@who", employedId);
                    cmd.ExecuteNonQuery();

                }

            }

        }

        void EnsureTablesExist()
        {
            string connStr = "Data Source=eye.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                conn.Open();

                string createEmployees = @"
        CREATE TABLE IF NOT EXISTS Employees (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            LastName TEXT NOT NULL,
            FirstName TEXT NOT NULL,
            MiddleName TEXT,
            Position TEXT NOT NULL
        );";

                string createLog = @"
        CREATE TABLE IF NOT EXISTS ProfileLog (
            LogId INTEGER PRIMARY KEY AUTOINCREMENT,
            EmployeeId INTEGER NOT NULL,
            Action TEXT NOT NULL,
            ActionDate TEXT DEFAULT (datetime('now')),
            PerformedBy TEXT,
            FOREIGN KEY(EmployeeId) REFERENCES Employees(Id)
        );";

                using (SQLiteCommand cmd = new SQLiteCommand(createEmployees, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd = new SQLiteCommand(createLog, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void UpdateEmployee(int employeeId, string newPosition, string performedBy)
        {
            string connectionString = @"Data Source=eye.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string update = "UPDATE Employees SET Position = @pos WHERE Id = @id";
                using (SQLiteCommand cmd = new SQLiteCommand(update, conn))
                {
                    cmd.Parameters.AddWithValue("@id", employeeId);
                    cmd.Parameters.AddWithValue("@pos", newPosition);
                    
                    cmd.ExecuteNonQuery();

                }

                string actionText = $"Изменена должность на \"{newPosition}\"";
                LogProfileAction(employeeId, actionText, performedBy);

            }

        }

        private void LoadProfileLog()
        {
            string connectionString = @"Data Source=eye.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT
                    l.LogId,
                    e.LastName || ' ' || e.FirstName || ' ' || IFNULL(e.MiddleName, '') AS Сотрудник,
                    l.Action AS Действие,
                    l.ActionDate AS Дата,
                    l.PerformedBy AS Изменил
                FROM ProfileLog l
                JOIN Employees e ON l.EmployeeId = e.Id
                ORDER BY l.ActionDate DESC";

                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridViewLog.DataSource = dt;

                if (dataGridViewLog.Columns.Contains("LogId"))
                {
                    dataGridViewLog.Columns["LogId"].Visible = false;
                }


            }
        }


        private void ProfLog_Load(object sender, EventArgs e)
        {
            EnsureTablesExist();
            LoadProfileLog();
        }
    }
}
