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
    public partial class AddOrderForm : Form
    {
        string connectionString = "Data Source=\"C:\\Users\\Maxim\\Desktop\\cop\\DiplomAlpha\\DiplomAlpha\\eye.db\";";

        public int CustomerId { get; private set; }
        public int MotorId { get; private set; }
        public int Quantity { get; private set; }
        public decimal Price { get; private set; }
        public DateTime OrderDate { get; private set; }

        

        public AddOrderForm(string connStr)
        {
            InitializeComponent();
            connectionString = connStr;
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadMotors();
            dateTimePicker1.Value = DateTime.Today;
        }

        private void LoadCustomers()
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT customer_id, name FROM customers";
                    using (var cmd = new SQLiteCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        comboCustomers.DataSource = dt;
                        comboCustomers.DisplayMember = "name";
                        comboCustomers.ValueMember = "customer_id";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message);
            }
        }

        private void LoadMotors()
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT p.production_id, m.model
                FROM production p
                JOIN motors m ON p.motor_id = m.motor_id";

                    using (var cmd = new SQLiteCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        comboMotors.DataSource = dt;
                        comboMotors.DisplayMember = "model";
                        comboMotors.ValueMember = "production_id";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки моторов: " + ex.Message);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            
        }

        private void buttonCancel_Click_1(object sender, EventArgs e)
        {
            this .Close();
        }

        private void buttonSave_Click_1(object sender, EventArgs e)
        {
            if (comboCustomers.SelectedValue == null || comboMotors.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента и мотор.");
                return;
            }

            CustomerId = Convert.ToInt32(comboCustomers.SelectedValue);
            MotorId = Convert.ToInt32(comboMotors.SelectedValue);
            Quantity = (int)numQuantity.Value;

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Некорректная цена.");
                return;
            }

            Price = price;
            OrderDate = dateTimePicker1.Value;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void AddOrderForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadMotors();
        }
    }
}
