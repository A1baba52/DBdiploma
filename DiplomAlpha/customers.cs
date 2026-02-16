using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using OfficeOpenXml;
using System.IO;
using ExcelDataReader;
using OfficeOpenXml.Table;
using System.Data.SQLite;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Windows.Forms.VisualStyles;

namespace DiplomAlpha
{
    public partial class customers : Form
    {
        private string connStr = "Data Source=\"C:\\Users\\Maxim\\Desktop\\cop\\DiplomAlpha\\DiplomAlpha\\eye.db\";";
        DataTable excelTable = new DataTable();

        public customers()
        {
            InitializeComponent();
            
        }

        private void customers_Load(object sender, EventArgs e)
        {
            LoadEmployeeStatuses();
        }

        private void EnsureStatusTableExists()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                conn.Open();
                string sql = @"
                 CREATE TABLE IF NOT EXISTS customers (
                     customer_id INT AUTOINCREMENT PRIMARY KEY,
                     name VARCHAR(100) NOT NULL,
                     tax_id VARCHAR(20) NULL,
                     phone VARCHAR(20) NOT NULL
                     
               
                );";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void EnsureTestEmployees()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                conn.Open();
                string checkSql = "SELECT COUNT(*) FROM customers;";
                using (var cmd = new SQLiteCommand(checkSql, conn))
                {
                    long count = (long)cmd.ExecuteScalar();
                    if (count == 0)
                    {
                        string insertSql = @"
                       INSERT INTO customers (name, tax_id, phone)
                        VALUES
                        ('Иванов Иван Иванович', NULL, '+79161234567'),
                        ('Петров Петр Петрович', NULL, '+79265554433'),
                        ('ООО ""АвтоСервис Плюс""', '7701123456', '+74951234567'),
                        ('ООО ""ТехМоторы""','7705987654', '+74952345678'),
                        ('Сидорова Анна Викторовна', NULL, '+79031234567');
                        ";

                        using (var insertCmd = new SQLiteCommand(insertSql, conn))
                        {
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private void LoadEmployeeStatuses()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                conn.Open();
                string sql = @"
                   SELECT           name AS[ФИО Клиента], " +
                                   "tax_id AS [ИНН], " +
                                   "phone AS [Телефон] FROM customers";
                                  




                SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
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
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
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





        private void txtEmployeeId_TextChanged(object sender, EventArgs e)
        {
            string filterText = txtEmployeeId.Text.Trim();

            if (excelTable != null)
            {
                DataView dv = new DataView(excelTable);
                // Пример: фильтрация по колонке "DeviceName"
                dv.RowFilter = $"Convert([model], 'System.String') LIKE '%{filterText}%'";

                dataGridView1.DataSource = dv;
            }
        }


        private void SaveData()
        {
            if (motorsTable == null) return;

            using (var conn = new SQLiteConnection(connStr))
            {
                conn.Open();

                foreach (DataRow row in motorsTable.Rows)
                {
                    if (row.RowState == DataRowState.Added || row.RowState == DataRowState.Modified)
                    {
                        // Защищённое извлечение данных из строки
                        string model = row["model"]?.ToString() ?? "";
                        int power = row.IsNull("power_hp") ? 0 : Convert.ToInt32(row["power_hp"]);
                        double volume = row.IsNull("volume_l") ? 0.0 : Convert.ToDouble(row["volume_l"]);
                        string fuel = row["fuel_type"]?.ToString() ?? "";

                        // Обработка motor_id
                        object idObj = row["motor_id"];
                        int motorId = 0;
                        bool hasId = idObj != DBNull.Value && int.TryParse(idObj.ToString(), out motorId);

                        // Подготовка SQL-запроса
                        string query;

                        if (hasId)
                        {
                            // Обновление существующей записи
                            query = @"UPDATE motors 
                              SET model = @model, power_hp = @power, volume_l = @volume, fuel_type = @fuel 
                              WHERE motor_id = @id";
                        }
                        else
                        {
                            // Добавление новой записи
                            query = @"INSERT INTO motors (model, power_hp, volume_l, fuel_type) 
                              VALUES (@model, @power, @volume, @fuel)";
                        }

                        // Выполнение запроса
                        using (var cmd = new SQLiteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@model", model);
                            cmd.Parameters.AddWithValue("@power", power);
                            cmd.Parameters.AddWithValue("@volume", volume);
                            cmd.Parameters.AddWithValue("@fuel", fuel);

                            if (hasId)
                                cmd.Parameters.AddWithValue("@id", motorId);

                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                motorsTable.AcceptChanges();
                MessageBox.Show("Данные успешно сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                var row = dataGridView1.CurrentRow;
                string model = row.Cells["Модель"].Value?.ToString();

                DialogResult confirm = MessageBox.Show($"Удалить строку с моделью '{model}'?", "Удаление", MessageBoxButtons.YesNo);

                if (confirm == DialogResult.Yes)
                {
                    object idValue = row.Cells["ID мотора"].Value;

                    using (var conn = new SQLiteConnection(connStr))
                    {
                        conn.Open();

                        if (idValue != null && int.TryParse(idValue.ToString(), out int motorId))
                        {
                            // Удаление по motor_id
                            string deleteById = "DELETE FROM motors WHERE motor_id = @id";
                            using (var cmd = new SQLiteCommand(deleteById, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", motorId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (!string.IsNullOrWhiteSpace(model))
                        {
                            // Удаление по model, если motor_id отсутствует
                            string deleteByModel = "DELETE FROM customers WHERE name = @name";
                            using (var cmd = new SQLiteCommand(deleteByModel, conn))
                            {
                                cmd.Parameters.AddWithValue("@model", model);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Невозможно удалить: отсутствуют motor_id и model.");
                            return;
                        }
                    }

                    // Удалить из DataGridView
                    dataGridView1.Rows.Remove(row);
                }
            }
        }
        DataTable motorsTable;




        private void button6_Click(object sender, EventArgs e)
        {

            
        }

        

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
            main newform = new main();
            {
                newform.Show();
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel файлы (*.xlsx)|*.xlsx";
                saveFileDialog.FileName = "customers_export.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new ClosedXML.Excel.XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Customers");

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

        private void button6_Click_1(object sender, EventArgs e)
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

        private void button4_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
                return;

            string name = dataGridView1.CurrentRow.Cells["ФИО Клиента"].Value?.ToString();
            

            

            string connectionString = "Data Source=\"C:\\Users\\Maxim\\Desktop\\cop\\DiplomAlpha\\DiplomAlpha\\eye.db\";";
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "DELETE FROM customers WHERE name = @name";

                    SQLiteCommand cmd = new SQLiteCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    

                    cmd.ExecuteNonQuery();

                    LoadEmployeeStatuses();
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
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
                name AS 'ФИО Клиента', 
                tax_id AS 'ИНН', 
                phone AS 'Телефон'
                FROM customers
                WHERE 
                    name LIKE @search OR 
                    tax_id LIKE @search OR        
                    phone LIKE @search";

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

        private void txtEmployeeId_TextChanged_1(object sender, EventArgs e)
        {
            string input = txtEmployeeId.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                LoadEmployeeStatuses();
            }
            else
            {
                ApplySearchFilter(input);
            }
        }

        private void button5_Click(object sender, EventArgs e)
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


        private void InsertRow(SQLiteConnection conn, DataRow row)
        {
            string query = @"INSERT INTO customers (name, tax_id, phone) 
                    VALUES (@name, @tax_id, @phone)";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@name", row["ФИО Клиента"]);
                cmd.Parameters.AddWithValue("@tax_id", row["ИНН"]);
                cmd.Parameters.AddWithValue("@phone", row["Телефон"]);
                
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateRow(SQLiteConnection conn, DataRow row)
        {
            string query = @"UPDATE customers SET 
                    name = @name, 
                    tax_id = @tax_id, 
                    phone = phone, 
                    WHERE customer_id = @id";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@name", row["ФИО Клиента"]);
                cmd.Parameters.AddWithValue("@tax_id", row["ИНН"]);
                cmd.Parameters.AddWithValue("@phone", row["Телефон"]);
                
                
                cmd.ExecuteNonQuery();
            }
        }



        private void button2_Click_1(object sender, EventArgs e)
        {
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

                using (SQLiteConnection conn = new SQLiteConnection(connStr))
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
    }

}

