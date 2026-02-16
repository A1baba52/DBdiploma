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
    public partial class amountForm : Form
    {

        private void LoadMotorsData()
        {
            string connectionString = "Data Source=\"C:\\Users\\Maxim\\Desktop\\cop\\DiplomAlpha\\DiplomAlpha\\eye.db\";";
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    name AS 'Название', 
                    release_date AS 'Дата выпуска', 
                    status AS 'Состояние', 
                    quantity AS 'Количество', 
                    defect_quantity AS 'Брак'
                FROM productmotors";

                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;

                    // Обновление текстбоксов 
                    if (table.Rows.Count > 0)
                        dataGridView1.Rows[0].Selected = true;

                    // Пересчёт статистики 
                    UpdateStatistics();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
                }
            }
        }



        public amountForm()
        {
            InitializeComponent();
            LoadMotorsData(); // загрузка при старте
            LoadDateFilters();
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            comboBoxFrom.SelectedIndexChanged += ApplyDateFilter;
            comboBoxTo.SelectedIndexChanged += ApplyDateFilter;
            buttonResetFilter.Click += buttonResetFilter_Click;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            
            UpdateStatistics();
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
            string connectionString = "Data Source=\"C:\\Users\\Maxim\\Desktop\\cop\\DiplomAlpha\\DiplomAlpha\\eye.db\";";
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT DISTINCT release_date FROM productmotors ORDER BY release_date";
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

            string connectionString = "Data Source=\"C:\\Users\\Maxim\\Desktop\\cop\\DiplomAlpha\\DiplomAlpha\\eye.db\";";
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT 
                name AS 'Название', 
                release_date AS 'Дата выпуска', 
                status AS 'Состояние', 
                quantity AS 'Количество', 
                defect_quantity AS 'Брак' 
                FROM productmotors 
                WHERE release_date BETWEEN @from AND @to";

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

                textBoxName.Text = row.Cells["Название"].Value?.ToString();
                textBoxDate.Text = row.Cells["Дата выпуска"].Value?.ToString();
                textBoxStatus.Text = row.Cells["Состояние"].Value?.ToString();
                textBoxQuanity.Text = row.Cells["Количество"].Value?.ToString();
                textBoxDefect.Text = row.Cells["Брак"].Value?.ToString();
            }
        }

        private void buttonResetFilter_Click(object sender, EventArgs e)
        {
            // Сброс выбранных значений в ComboBox
            comboBoxFrom.SelectedItem = null;
            comboBoxTo.SelectedItem = null;

            // Заново загружаем все данные
            LoadMotorsData();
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
                name AS 'Название', 
                release_date AS 'Дата выпуска', 
                status AS 'Состояние', 
                quantity AS 'Количество', 
                defect_quantity AS 'Брак' 
                FROM productmotors 
                WHERE 
                    name LIKE @search OR 
                    release_date LIKE @search OR 
                    status LIKE @search OR 
                    quantity LIKE @search OR 
                    defect_quantity LIKE @search";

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

        private void UpdateStatistics()
        {
            int totalMotors = 0;
            int totalDefects = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                if (int.TryParse(row.Cells["Количество"].Value?.ToString(), out int quantity))
                    totalMotors += quantity;

                if (int.TryParse(row.Cells["Брак"].Value?.ToString(), out int defects))
                    totalDefects += defects;
            }

            labelTotalMotors.Text = $"Всего моторов: {totalMotors}";
            labelTotalDefects.Text = $"Всего брака: {totalDefects}";
        }


        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            string input = textBoxSearch.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                LoadMotorsData();
                UpdateStatistics(); // обновить статистику
            }
            else
            {
                ApplySearchFilter(input);
                UpdateStatistics(); // обновить статистику
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                textBoxName.Text = dataGridView1.CurrentRow.Cells["Название"].Value?.ToString();
                textBoxDate.Text = dataGridView1.CurrentRow.Cells["Дата выпуска"].Value?.ToString();
                textBoxStatus.Text = dataGridView1.CurrentRow.Cells["Состояние"].Value?.ToString();
                textBoxQuanity.Text = dataGridView1.CurrentRow.Cells["Количество"].Value?.ToString();
                textBoxDefect.Text = dataGridView1.CurrentRow.Cells["Брак"].Value?.ToString();
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=\"C:\\Users\\Maxim\\Desktop\\cop\\DiplomAlpha\\DiplomAlpha\\eye.db\";";
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string dateInput = textBoxDate.Text.Trim();
                    if (!DateTime.TryParseExact(dateInput, "yyyy-MM-dd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out DateTime parsedDate))
                    {
                        MessageBox.Show("Дата должна быть в формате: ГГГГ-ММ-ДД (например, 2025-06-16)");
                        return;
                    }

                    string query = @"INSERT INTO productmotors 
                (name, release_date, status, quantity, defect_quantity)
                VALUES (@name, @date, @status, @quantity, @defects)";

                    SQLiteCommand cmd = new SQLiteCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", textBoxName.Text);
                    cmd.Parameters.AddWithValue("@date", parsedDate.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@status", textBoxStatus.Text);
                    cmd.Parameters.AddWithValue("@quantity", int.Parse(textBoxQuanity.Text));
                    cmd.Parameters.AddWithValue("@defects", int.Parse(textBoxDefect.Text));

                    cmd.ExecuteNonQuery();

                    LoadMotorsData();
                    UpdateStatistics();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при добавлении: " + ex.Message);
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
                return;

            string name = dataGridView1.CurrentRow.Cells["Название"].Value?.ToString();
            string date = dataGridView1.CurrentRow.Cells["Дата выпуска"].Value?.ToString();

            DialogResult result = MessageBox.Show($"Удалить мотор «{name}» от {date}?", "Подтверждение", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
                return;

            string connectionString = "Data Source=\"C:\\Users\\Maxim\\Desktop\\cop\\DiplomAlpha\\DiplomAlpha\\eye.db\";";
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "DELETE FROM productmotors WHERE name = @name AND release_date = @date";

                    SQLiteCommand cmd = new SQLiteCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@date", textBoxDate.Text);

                    cmd.ExecuteNonQuery();

                    LoadMotorsData();
                    UpdateStatistics();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                }
            }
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
                            totalDefectsCellValue.Value = labelTotalDefects.Text.Replace("Всего брака: ", "");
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

        private void labelTotalMotors_Click(object sender, EventArgs e)
        {

        }
    }
}
    

