using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiplomAlpha
{
    public partial class OrderForm : Form
    {
        string connectionString = "Data Source=\"C:\\Users\\Maxim\\Desktop\\cop\\DiplomAlpha\\DiplomAlpha\\eye.db\";";
        private void LoadOrdersData()
        {
            
            string query = @"
            SELECT 
                o.order_id,
                c.name AS customer_name,
                m.model,
                o.quantity,
                o.price,
                o.order_date
            FROM orders o
            JOIN customers c ON o.customer_id = c.customer_id
            JOIN production p ON o.production_id = p.production_id
            JOIN motors m ON p.motor_id = m.motor_id
            ORDER BY o.order_date DESC";

            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        DataTable dt = new DataTable();
                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
            UpdateStatistics();
        }




        private void ConfigureOrdersGridView()
        {
            // Отключаем автоматическое создание колонок
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;


            // Очищаем существующие колонки
            dataGridView1.Columns.Clear();

            // Настраиваем основные свойства
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true; // Разрешаем редактирование только определенных колонок

            // Добавляем колонки вручную с нужными настройками

            // 1. Колонка ID Заказа
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "order_id",
                HeaderText = "ID Заказа",
                DataPropertyName = "order_id", // Связь с полем в DataTable
                Width = 70,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                  
                }
            });

            // 2. Колонка ФИО Клиента
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "customer_name",
                HeaderText = "ФИО Клиента",
                DataPropertyName = "customer_name",
                Width = 180,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // 3. Колонка Модель
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "model",
                HeaderText = "Модель",
                DataPropertyName = "model",
                Width = 150
            });

            // 4. Колонка Количество
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "quantity",
                HeaderText = "Количество",
                DataPropertyName = "quantity",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    
                }
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "price",
                HeaderText = "Цена",
                DataPropertyName = "price",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "C2" // Формат валюты с 2 знаками после запятой
                }
            });

            // 5. Колонка Дата заказа
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "order_date",
                HeaderText = "Дата заказа",
                DataPropertyName = "order_date",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Format = "dd.MM.yyyy" // Формат даты
                }
            });

            // Настройка стилей заголовков
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };

            // Настройка альтернативных строк
            dataGridView1.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
        }


        public OrderForm()
        {
            InitializeComponent();
            ConfigureOrdersGridView();
            LoadOrdersData();
            LoadDateFilters();
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            comboBoxFrom.SelectedIndexChanged += ApplyDateFilter;
            comboBoxTo.SelectedIndexChanged += ApplyDateFilter;
            buttonResetFilter.Click += buttonResetFilter_Click;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;

           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            main newform = new main();
            {
                newform.Show();
            }
        }

        private void LoadDateFilters()
        {
            
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT DISTINCT order_date FROM orders ORDER BY order_date";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        comboBoxFrom.Items.Clear();
                        comboBoxTo.Items.Clear();
                        while (reader.Read())
                        {
                            string date = reader.GetString(0);
                            comboBoxFrom.Items.Add(date);
                            comboBoxTo.Items.Add(date);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке дат: " + ex.Message);
                }
            }
        }

        private void ApplyDateFilter(object sender, EventArgs e)
        {


            if (comboBoxFrom.SelectedItem == null || comboBoxTo.SelectedItem == null)
                return;

            string dateFrom = comboBoxFrom.SelectedItem.ToString();
            string dateTo = comboBoxTo.SelectedItem.ToString();

            
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT 
                    o.order_id,
                    c.name AS customer_name,
                    m.model,
                    o.quantity,
                    o.price,
                    o.order_date
                FROM orders o
                JOIN customers c ON o.customer_id = c.customer_id
                JOIN production p ON o.production_id = p.production_id
                JOIN motors m ON p.motor_id = m.motor_id
                WHERE order_date BETWEEN @from AND @to;";

                    SQLiteCommand cmd = new SQLiteCommand(query, conn);
                    cmd.Parameters.AddWithValue("@from", dateFrom);
                    cmd.Parameters.AddWithValue("@to", dateTo);

                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;

                    UpdateStatistics(); // обновление после фильтрации
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при фильтрации: " + ex.Message);
                }
            }
        }



        private void amountForm_Load(object sender, EventArgs e)
        {


        }

        private void buttonSaveRelease_Click(object sender, EventArgs e)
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

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {


            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                
                textBoxID.Text = row.Cells["order_id"].Value?.ToString();
                textBoxName.Text = row.Cells["customer_name"].Value?.ToString();
                textBoxModel.Text = row.Cells["model"].Value?.ToString();
                textBoxQuanity.Text = row.Cells["quantity"].Value?.ToString();
                textBoxPrice.Text = row.Cells["price"].Value?.ToString();
                textBoxDate.Text = row.Cells["order_date"].Value?.ToString();
            }
        }

        private void buttonResetFilter_Click(object sender, EventArgs e)
        {
            // Сброс выбранных значений в ComboBox
            comboBoxFrom.SelectedItem = null;
            comboBoxTo.SelectedItem = null;

            // Заново загружаем все данные
            LoadOrdersData();
        }

       

        private void ApplySearchFilter(string searchText)
        {
            // Если строка поиска пустая - загружаем все данные
            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadOrdersData();
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    o.order_id,
                    c.name,
                    m.model,
                    o.quantity,
                    o.price,
                    o.order_date
                FROM orders o
                JOIN customers c ON o.customer_id = c.customer_id
                JOIN production p ON o.production_id = p.production_id
                JOIN motors m ON p.motor_id = m.motor_id
                WHERE 
                    o.order_id LIKE @search OR
                    c.name LIKE @search OR 
                    m.model LIKE @search OR
                    CAST(o.quantity AS TEXT) LIKE @search OR
                    CAST(o.price AS TEXT) LIKE @search OR
                    o.order_date LIKE @search
                ORDER BY o.order_date DESC";

                    SQLiteCommand cmd = new SQLiteCommand(query, conn);
                    cmd.Parameters.AddWithValue("@search", $"%{searchText}%");

                    DataTable table = new DataTable();
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        // Создаем столбцы вручную
                        table.Columns.Add("order_id", typeof(int));
                        table.Columns.Add("customer_name", typeof(string));
                        table.Columns.Add("model", typeof(string));
                        table.Columns.Add("quantity", typeof(int));
                        table.Columns.Add("price", typeof(decimal));
                        table.Columns.Add("order_date", typeof(string));

                        // Заполняем таблицу данными
                        while (reader.Read())
                        {
                            table.Rows.Add(
                                reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                                reader.IsDBNull(1) ? "" : reader.GetString(1),
                                reader.IsDBNull(2) ? "" : reader.GetString(2),
                                reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                                reader.IsDBNull(4) ? 0m : reader.GetDecimal(4),
                                reader.IsDBNull(5) ? "" : reader.GetString(5)
                            );
                        }
                    }

                    dataGridView1.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при поиске: " + ex.Message, "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateStatistics()
        {
            int totalMotors = 0;
            

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                if (int.TryParse(row.Cells["quantity"].Value?.ToString(), out int quantity))
                    totalMotors += quantity;

            }

            labelTotalMotors.Text = $"Всего: {totalMotors}";
            
        }


        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            
            
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.");
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel Workbook|*.xlsx";
                saveFileDialog.Title = "Сохранить как Excel-файл";
                saveFileDialog.FileName = "order_export.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Моторы");

                            // Заголовки
                            for (int i = 0; i < dataGridView1.Columns.Count; i++)
                            {
                                var cell = worksheet.Cell(1, i + 1);
                                cell.Value = dataGridView1.Columns[i].HeaderText;
                                cell.Style.Font.Bold = true;
                            }

                            // Данные
                            for (int i = 0; i < dataGridView1.Rows.Count; i++)
                            {
                                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                                {
                                    var cell = worksheet.Cell(i + 2, j + 1);
                                    var value = dataGridView1.Rows[i].Cells[j].Value;
                                    cell.Value = value?.ToString();
                                }
                            }

                            int dataRowCount = dataGridView1.Rows.Count;

                            // Итоговые строки
                            var totalMotorsCellLabel = worksheet.Cell(dataRowCount + 2, 1);
                            var totalMotorsCellValue = worksheet.Cell(dataRowCount + 2, 2);
                            totalMotorsCellLabel.Value = "Всего моторов:";
                            totalMotorsCellValue.Value = labelTotalMotors.Text.Replace("Всего моторов: ", "");
                            totalMotorsCellLabel.Style.Font.Bold = true;
                            totalMotorsCellValue.Style.Font.Bold = true;


                            // Автоширина для всех столбцов
                            worksheet.Columns().AdjustToContents();

                            // Толстые внешние границы для итоговых строк (обе строки, столбцы 1 и 2)
                            var rangeTotals = worksheet.Range(dataRowCount + 2, 1, dataRowCount + 3, 2);
                            rangeTotals.Style.Border.OutsideBorder = XLBorderStyleValues.Thick;

                            workbook.SaveAs(saveFileDialog.FileName);
                        }

                        MessageBox.Show("Данные экспортированы.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при экспорте: " + ex.Message);
                    }
                }
            }
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            this.Close();
            main n = new main();
            {
                n.Show();
            }
        }

        private void AddNewOrder(int customerId, int productionId, int quantity, decimal price)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO orders 
                          (customer_id, production_id, quantity, price, order_date)
                          VALUES (@cid, @pid, @qty, @price, date('now'))";

                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@cid", customerId);
                        cmd.Parameters.AddWithValue("@pid", productionId);
                        cmd.Parameters.AddWithValue("@qty", quantity);
                        cmd.Parameters.AddWithValue("@price", price);

                        cmd.ExecuteNonQuery();
                    }
                }

                LoadOrdersData(); // Обновляем данные
                MessageBox.Show("Заказ успешно добавлен");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении заказа: {ex.Message}");
            }
        }

        private int GetOrCreateProductionId(int motorId)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                // Проверка, есть ли уже запись
                string checkQuery = "SELECT production_id FROM production WHERE motor_id = @motor_id LIMIT 1";
                using (var checkCmd = new SQLiteCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@motor_id", motorId);
                    var result = checkCmd.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int id))
                        return id;
                }

                // Если нет — создаём
                string insertQuery = "INSERT INTO production (motor_id) VALUES (@motor_id); SELECT last_insert_rowid();";
                using (var insertCmd = new SQLiteCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@motor_id", motorId);
                    return Convert.ToInt32(insertCmd.ExecuteScalar());
                }
            }
        }

        private void AddOrderToDatabase(int customerId, int motorId, int quantity, decimal price, DateTime orderDate)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                // Получаем или создаём запись в таблице production
                int productionId = GetOrCreateProductionId(motorId);

                string query = @"
            INSERT INTO orders (customer_id, production_id, quantity, price, order_date)
            VALUES (@customer_id, @production_id, @quantity, @price, @order_date)";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@customer_id", customerId);
                    cmd.Parameters.AddWithValue("@production_id", productionId);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@order_date", orderDate.ToString("yyyy-MM-dd"));

                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void buttonAdd_Click_1(object sender, EventArgs e)
        {
            using (var form = new AddOrderForm(connectionString))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    AddOrderToDatabase(form.CustomerId, form.MotorId, form.Quantity, form.Price, form.OrderDate);
                    LoadOrdersData(); // перезагрузить таблицу
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
           
               textBoxID.Text = row.Cells["order_id"].Value?.ToString();
               textBoxName.Text = row.Cells["customer_name"].Value?.ToString();
               textBoxModel.Text = row.Cells["model"].Value?.ToString();
               textBoxQuanity.Text = row.Cells["quantity"].Value?.ToString();
               textBoxPrice.Text = row.Cells["price"].Value?.ToString();
               textBoxDate.Text = row.Cells["order_date"].Value?.ToString();
            }
        }

        private void textBoxSearch_TextChanged_1(object sender, EventArgs e)
        {

            string input = textBoxSearch.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                LoadOrdersData();
                UpdateStatistics(); // обновить статистику
            }
            else
            {
                ApplySearchFilter(textBoxSearch.Text.Trim());
                UpdateStatistics(); // обновить статистику
            }
        }

        private void buttonResetFilter_Click_1(object sender, EventArgs e)
        {
            comboBoxFrom.SelectedItem = null;
            comboBoxTo.SelectedItem = null;

            // Заново загружаем все данные
            LoadOrdersData();
        }

        private void labelTotalMotors_Click(object sender, EventArgs e)
        {

        }

        private void buttonDelete_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку для удаления.");
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить выбранный заказ?",
                                         "Подтверждение удаления",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                int orderId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["order_id"].Value);

                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM orders WHERE order_id = @id";
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", orderId);
                        UpdateStatistics();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Заказ успешно удалён.");
                LoadOrdersData(); // обновить таблицу
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
            }
        }

        private void buttonUpdate_Click_1(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.");
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel Workbook|*.xlsx";
                saveFileDialog.Title = "Сохранить как Excel-файл";
                saveFileDialog.FileName = "product_export.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Моторы");

                            // Заголовки
                            for (int i = 0; i < dataGridView1.Columns.Count; i++)
                            {
                                var cell = worksheet.Cell(1, i + 1);
                                cell.Value = dataGridView1.Columns[i].HeaderText;
                                cell.Style.Font.Bold = true;
                            }

                            // Данные
                            for (int i = 0; i < dataGridView1.Rows.Count; i++)
                            {
                                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                                {
                                    var cell = worksheet.Cell(i + 2, j + 1);
                                    var value = dataGridView1.Rows[i].Cells[j].Value;
                                    cell.Value = value?.ToString();
                                }
                            }

                            int dataRowCount = dataGridView1.Rows.Count;

                            // Итоговые строки
                            var totalMotorsCellLabel = worksheet.Cell(dataRowCount + 2, 1);
                            var totalMotorsCellValue = worksheet.Cell(dataRowCount + 2, 2);
                            totalMotorsCellLabel.Value = "Всего моторов:";
                            totalMotorsCellValue.Value = labelTotalMotors.Text.Replace("Всего моторов: ", "");
                            totalMotorsCellLabel.Style.Font.Bold = true;
                            totalMotorsCellValue.Style.Font.Bold = true;

                            var totalDefectsCellLabel = worksheet.Cell(dataRowCount + 3, 1);
                            var totalDefectsCellValue = worksheet.Cell(dataRowCount + 3, 2);
                            totalDefectsCellLabel.Value = "Всего брака:";
                            totalDefectsCellValue.Value = labelTotalMotors.Text.Replace("Всего брака: ", "");
                            totalDefectsCellLabel.Style.Font.Bold = true;
                            totalDefectsCellValue.Style.Font.Bold = true;

                            // Автоширина для всех столбцов
                            worksheet.Columns().AdjustToContents();

                            // Толстые внешние границы для итоговых строк (обе строки, столбцы 1 и 2)
                            var rangeTotals = worksheet.Range(dataRowCount + 2, 1, dataRowCount + 3, 2);
                            rangeTotals.Style.Border.OutsideBorder = XLBorderStyleValues.Thick;

                            workbook.SaveAs(saveFileDialog.FileName);
                        }

                        MessageBox.Show("Данные экспортированы.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при экспорте: " + ex.Message);
                    }
                }
            }
        }
    }
}
