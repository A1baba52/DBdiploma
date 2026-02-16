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
using DocumentFormat.OpenXml.Drawing.Charts;


namespace DiplomAlpha
{
    public partial class FormMenu : Form
    {
        private string connStr = "Data Source=\"C:\\Users\\Maxim\\Desktop\\cop\\DiplomAlpha\\DiplomAlpha\\eye.db\";";
        System.Data.DataTable excelTable = new System.Data.DataTable();



        public FormMenu()
        {
            InitializeComponent();
           // LoadOrdersData();
           // textBoxSearch.TextChanged += textBoxSearch_TextChanged;
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {
            LoadOrdersData();
        }

        private void LoadOrdersData()
        {
            
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT order_date AS 'Дата заказа', quantity AS 'Количество', price AS 'Цена' FROM orders";
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                    System.Data.DataTable table = new System.Data.DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;

                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки заказов: " + ex.Message);
                }
            }
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            string input = textBoxSearch.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                LoadOrdersData();
                return;
            }

            
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                conn.Open();
                string query = @"SELECT customer_name AS 'Клиент', motor_model AS 'Модель мотора', order_date AS 'Дата заказа', quantity AS 'Количество' 
                                 FROM orders WHERE customer_name LIKE @search OR motor_model LIKE @search OR order_date LIKE @search OR quantity LIKE @search";

                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@search", $"%{input}%");

                SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                System.Data.DataTable table = new System.Data.DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table;
                
        }

        

       // private void buttonAdd_Click(object sender, EventArgs e)
       // {
       //     // Отключено поле ввода
       // }
       //
       // private void buttonUpdate_Click(object sender, EventArgs e)
       // {
       //     // Отключено поле ввода
       // }
       //
       // private void buttonDelete_Click(object sender, EventArgs e)
       // {
       //     if (dataGridView1.CurrentRow == null) return;
       //     string name = dataGridView1.CurrentRow.Cells["Клиент"].Value?.ToString();
       //     string date = dataGridView1.CurrentRow.Cells["Дата заказа"].Value?.ToString();
       //
       //     string connStr = "Data Source=eye.db;";
       //     using (SQLiteConnection conn = new SQLiteConnection(connStr))
       //     {
       //         conn.Open();
       //         string query = "DELETE FROM orders WHERE customer_name = @name AND order_date = @date";
       //         SQLiteCommand cmd = new SQLiteCommand(query, conn);
       //         cmd.Parameters.AddWithValue("@name", name);
       //         cmd.Parameters.AddWithValue("@date", date);
       //         cmd.ExecuteNonQuery();
       //         LoadOrdersData();
       //     }
       // }
       //
       // private void button5_Click(object sender, EventArgs e)
       // {
       //     var app = new Excel.Application();
       //     app.Workbooks.Add();
       //     Excel._Worksheet sheet = app.ActiveSheet;
       //
       //     for (int i = 0; i < dataGridView1.Columns.Count; i++)
       //     {
       //         sheet.Cells[1, i + 1] = dataGridView1.Columns[i].HeaderText;
       //     }
       //
       //     for (int i = 0; i < dataGridView1.Rows.Count; i++)
       //     {
       //         for (int j = 0; j < dataGridView1.Columns.Count; j++)
       //         {
       //             sheet.Cells[i + 2, j + 1] = dataGridView1.Rows[i].Cells[j].Value;
       //         }
       //     }
       //
       //     // Итоги
       //     int total = 0;
       //     foreach (DataGridViewRow row in dataGridView1.Rows)
       //     {
       //         if (row.IsNewRow) continue;
       //         if (int.TryParse(row.Cells["Количество"].Value?.ToString(), out int qty))
       //             total += qty;
       //     }
       //     int summaryRow = dataGridView1.Rows.Count + 3;
       //     sheet.Cells[summaryRow, 1] = "Всего заказов";
       //     sheet.Cells[summaryRow, 2] = total;
       //
       //     Excel.Range range = sheet.Range[sheet.Cells[1, 1], sheet.Cells[dataGridView1.Rows.Count + 1, dataGridView1.Columns.Count]];
       //     range.Columns.AutoFit();
       //     Excel.Range boldRow = sheet.Range[sheet.Cells[summaryRow, 1], sheet.Cells[summaryRow, 2]];
       //     boldRow.Borders.Weight = Excel.XlBorderWeight.xlMedium;
       //
       //     app.Visible = true;
       // }
       //
       // private void buttonBack_Click(object sender, EventArgs e)
       // {
       //     this.Close();
       //     main mainForm = new main();
       //     mainForm.Show();
       // }
    }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку для удаления.");
                return;
            }

            var result = MessageBox.Show("Удалить выбранный заказ?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            var rowView = dataGridView1.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null) return;

            DataRow row = rowView.Row;
            object idValue = row["Дата заказа"];

            if (idValue != DBNull.Value)
            {
                int orderId;
                if (int.TryParse(idValue.ToString(), out orderId))
                {
                    using (var connection = new SQLiteConnection(connStr))
                    {
                        connection.Open();
                        using (var command = new SQLiteCommand("DELETE FROM orders WHERE order_date = @ordate", connection))
                        {
                            command.Parameters.AddWithValue("@ordate", orderId);
                            command.ExecuteNonQuery();
                        }
                    }

                   
                }
            }

            row.Delete();
        }

        private void InsertRow(SQLiteConnection conn, DataRow row)
        {
            string query = @"INSERT INTO orders (order_date, quantity, price) 
                    VALUES (@ordate, @quantity, @price)";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ordate", row["order_date"]);
                cmd.Parameters.AddWithValue("@quantity", row["quantity"]);
                cmd.Parameters.AddWithValue("@price", row["price"]);
                
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateRow(SQLiteConnection conn, DataRow row)
        {
            string query = @"UPDATE orders SET 
                    order_date = @ordate, 
                    quantity = @quantity, 
                    price = @price, 
                    WHERE order_id = @id";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ordate", row["order_date"]);
                cmd.Parameters.AddWithValue("@quantity", row["quantity"]);
                cmd.Parameters.AddWithValue("@price", row["price"]);        
                cmd.Parameters.AddWithValue("@id", row["order_id"]);
                cmd.ExecuteNonQuery();
            }
        }



        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            string dbPath = @"C:\Users\Maxim\Desktop\cop\DiplomAlpha\DiplomAlpha\eye.db";
            string connectionString = $"Data Source={dbPath};Version=3;";

            try
            {
                // Получаем измененные данные
                System.Data.DataTable dt = (System.Data.DataTable)dataGridView1.DataSource;
                System.Data.DataTable changes = dt.GetChanges();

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

        private void buttonAdd_Click(object sender, EventArgs e)
        {

            var bindingSource = dataGridView1.DataSource as System.Data.DataTable;


            DataRow sourceRow = ((DataRowView)dataGridView1.CurrentRow.DataBoundItem).Row;
            DataRow newRow = bindingSource.NewRow();

            foreach (DataColumn column in bindingSource.Columns)
            {
                if (column.ColumnName != "order_id") // Не копируем первичный ключ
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
                saveFileDialog.FileName = "orders_export.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new ClosedXML.Excel.XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Orders");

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

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Excel Files|*.xls;*.xlsx";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                    using (var stream = File.Open(ofd.FileName, FileMode.Open, FileAccess.Read))
                    using (var reader = ExcelReaderFactory.CreateReader(stream))
                    {
                        var conf = new ExcelDataSetConfiguration
                        {
                            ConfigureDataTable = _ => new ExcelDataTableConfiguration
                            {
                                UseHeaderRow = true
                            }
                        };

                        var result = reader.AsDataSet(conf);
                        if (result.Tables.Count > 0)
                        {
                            System.Data.DataTable table = result.Tables[0];
                            dataGridView1.DataSource = table;
                        }
                    }
                }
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

        private void ApplySearchFilter(string searchText)
        {
            string connectionString = "Data Source=\"C:\\Users\\Maxim\\Desktop\\cop\\DiplomAlpha\\DiplomAlpha\\eye.db\";";
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT order_date AS 'Дата заказа', quantity AS 'Количество', price AS 'Цена' FROM orders
                WHERE 
                    order_date LIKE @search OR 
                    quantity LIKE @search OR 
                    price LIKE @search";

                    SQLiteCommand cmd = new SQLiteCommand(query, conn);
                    cmd.Parameters.AddWithValue("@search", $"%{searchText}%");

                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                    System.Data.DataTable table = new System.Data.DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при поиске: " + ex.Message);
                }
            }
        }

        private void textBoxSearch_TextChanged_1(object sender, EventArgs e)
        {
            string input = textBoxSearch.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                LoadOrdersData();
            }
            else
            {
                ApplySearchFilter(input);
            }
        }
    }

    


}
