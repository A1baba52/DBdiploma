using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Xml.Linq;

namespace DiplomAlpha
{
    public partial class status : Form
    {
        private SqlDataAdapter adapter;
        private string connStr = "Data Source=\"C:\\Users\\Maxim\\Desktop\\cop\\DiplomAlpha\\DiplomAlpha\\eye.db\";";
        DataTable excelTable = new DataTable();

        DataTable motorsTable;

        public status()
        {
            InitializeComponent();

        }

        private void FormStatus_Load(object sender, EventArgs e)
        {
            LoadEmployeeStatuses();
            LoadMotors();
        }

        private void LoadMotors(string filter = "")
        {
            using (var connection = new SQLiteConnection(connStr))
            {
                connection.Open();
                using (var command = new SQLiteCommand("SELECT * FROM motors", connection))
                using (var adapter = new SQLiteDataAdapter(command))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }

            // Настройки внешнего вида
            if (dataGridView1.Columns.Contains("motor_id"))
            {
                dataGridView1.Columns["motor_id"].Visible = false;
            }

            if (dataGridView1.Columns.Contains("model"))
            {
                dataGridView1.Columns["model"].HeaderText = "Модель";
                dataGridView1.Columns["power_hp"].HeaderText = "Мощность";
                dataGridView1.Columns["volume_l"].HeaderText = "Объем(л)";
                dataGridView1.Columns["fuel_type"].HeaderText = "Тип_топлива";

            }
        }



        private void LoadEmployeeStatuses()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT  model AS [Модель], " +
                                   "power_hp AS [Мощность], " +
                                   "volume_l AS [Объем(л)], " +
                                   "fuel_type AS [Тип_топлива] FROM motors";




                SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }




        private void status_Load(object sender, EventArgs e)
        {
            LoadEmployeeStatuses();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            main newform = new main();
            {
                newform.Show();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog()
            {
                Filter = "Excel Files|*.xls;*.xlsx",
                Title = "Выберите Excel-файл"
            })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Открытие файла
                        using (var stream = File.Open(ofd.FileName, FileMode.Open, FileAccess.Read))
                        {
                            // Чтение Excel-файла
                            using (var reader = ExcelReaderFactory.CreateReader(stream))
                            {
                                var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                                {
                                    ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                                    {
                                        UseHeaderRow = true // Если в первой строке — заголовки
                                    }
                                });

                                // Загружаем первую таблицу (лист) Excel
                                DataTable dt = result.Tables[0];
                                dataGridView1.DataSource = dt;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при импорте: " + ex.Message);
                    }
                }
            }
        }




        private void SearchDatabase(string searchText)
        {
            using (SQLiteConnection conn = new SQLiteConnection("Data Source=eye.db;Version=3;"))
            {
                conn.Open();
                // Пример для таблицы Devices
                string query = "SELECT * FROM motors WHERE model LIKE @search";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
        }


        private void ApplySearchFilter(string searchText)
        {
            string connectionString = "Data Source=\"C:\\Users\\Maxim\\Desktop\\cop\\DiplomAlpha\\DiplomAlpha\\eye.db\";";
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT 
                model AS 'Модель', 
                power_hp AS 'Дата выпуска', 
                volume_l AS 'Состояние', 
                fuel_type AS 'Количество' 
                FROM motors 
                WHERE 
                    model LIKE @search OR 
                    power_hp LIKE @search OR 
                    volume_l LIKE @search OR 
                    fuel_type LIKE @search";

                    SQLiteCommand cmd = new SQLiteCommand(query, conn);
                    cmd.Parameters.AddWithValue("@search", $"%{searchText}%");

                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при поиске: " + ex.Message);
                }
            }
        }


        private void txtEmployeeId_TextChanged(object sender, EventArgs e)
        {
            string input = textBoxSearch.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                LoadEmployeeStatuses();
            }
            else
            {
                ApplySearchFilter(input);
            }
        }




        

        private void InsertRow(SQLiteConnection conn, DataRow row)
        {
            string query = @"INSERT INTO motors (model, power_hp, volume_l, fuel_type) 
                    VALUES (@model, @power, @volume, @fuel)";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@model", row["model"]);
                cmd.Parameters.AddWithValue("@power", row["power_hp"]);
                cmd.Parameters.AddWithValue("@volume", row["volume_l"]);
                cmd.Parameters.AddWithValue("@fuel", row["fuel_type"]);
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateRow(SQLiteConnection conn, DataRow row)
        {
            string query = @"UPDATE motors SET 
                    model = @model, 
                    power_hp = @power, 
                    volume_l = @volume, 
                    fuel_type = @fuel
                    WHERE motor_id = @id";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@model", row["model"]);
                cmd.Parameters.AddWithValue("@power", row["power_hp"]);
                cmd.Parameters.AddWithValue("@volume", row["volume_l"]);
                cmd.Parameters.AddWithValue("@fuel", row["fuel_type"]);
                cmd.Parameters.AddWithValue("@id", row["motor_id"]);
                cmd.ExecuteNonQuery();
            }
        }






        private void button3_Click(object sender, EventArgs e)
        {
            string dbPath = @"C:\Users\Maxim\Desktop\cop\DiplomAlpha\DiplomAlpha\eye.db";
            string connectionString = $"Data Source={dbPath};Version=3;";

            try
            {
                // Получаем измененные данные
                DataTable dt = (DataTable)dataGridView1.DataSource;
                DataTable changes = dt.GetChanges();

                if (changes == null || changes.Rows.Count == 0)
                {
                    MessageBox.Show("Нет изменений для сохранения");
                    return;
                }

                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    using (SQLiteTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            foreach (DataRow row in changes.Rows)
                            {
                                if (row.RowState == DataRowState.Added)
                                {
                                    InsertRow(conn, row);
                                }
                                else if (row.RowState == DataRowState.Modified)
                                {
                                    UpdateRow(conn, row);
                                }
                                // Для удаления: else if (row.RowState == DataRowState.Deleted)
                            }

                            transaction.Commit();
                            dt.AcceptChanges();
                            MessageBox.Show($"Успешно сохранено {changes.Rows.Count} изменений");
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}");
            }
        }
    






        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку для удаления.");
                return;
            }

            var result = MessageBox.Show("Удалить выбранную строку?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            var dataSource = dataGridView1.DataSource as DataTable;
            if (dataSource == null) return;

            var rowView = dataGridView1.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null) return;

            DataRow row = rowView.Row;

            
            object idValue = row["Модель"];
            if (idValue != DBNull.Value && idValue.ToString() != "")
            {
                int model;
                if (int.TryParse(idValue.ToString(), out model))
                {
                    using (var connection = new SQLiteConnection(connStr))
                    {
                        connection.Open();
                        using (var command = new SQLiteCommand("DELETE FROM motors WHERE model = @model", connection))
                        {
                            command.Parameters.AddWithValue("@model", model);
                            command.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Строка удалена из базы данных.");
                }
            }

            // Удалим строку из таблицы (локально)
            row.Delete();


        }
        




        private void button6_Click(object sender, EventArgs e)
        {

           

            var bindingSource = dataGridView1.DataSource as DataTable;
            

            DataRow sourceRow = ((DataRowView)dataGridView1.CurrentRow.DataBoundItem).Row;
            DataRow newRow = bindingSource.NewRow();

            foreach (DataColumn column in bindingSource.Columns)
            {
                if (column.ColumnName != "motor_id") // Не копируем первичный ключ
                {
                    newRow[column.ColumnName] = sourceRow[column.ColumnName];
                }
            }

            bindingSource.Rows.Add(newRow);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel файлы (*.xlsx)|*.xlsx";
                saveFileDialog.FileName = "motors_export.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new ClosedXML.Excel.XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Motors");

                            // Заголовки столбцов
                            for (int i = 0; i < dataGridView1.Columns.Count; i++)
                            {
                                worksheet.Cell(1, i + 1).Value = dataGridView1.Columns[i].HeaderText;
                            }

                            // Данные строк
                            for (int i = 0; i < dataGridView1.Rows.Count; i++)
                            {
                                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                                {
                                    object value = dataGridView1.Rows[i].Cells[j].Value;
                                    worksheet.Cell(i + 2, j + 1).Value = value?.ToString() ?? "";
                                }
                            }

                            workbook.SaveAs(saveFileDialog.FileName);
                        }

                        MessageBox.Show("Экспорт успешно завершён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при экспорте: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
