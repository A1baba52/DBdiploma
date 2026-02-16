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
using System.Xml.Linq;
using System.Data.SQLite;

namespace DiplomAlpha
{
    public partial class Form1 : Form
    {

        private void CreateUser()
        {
            string connectionstring = "Data Source=MyDBlite.db;Version=3;";

            using (SQLiteConnection conn = new SQLiteConnection(connectionstring))
            {
                conn.Open();

                string query = @"CREATE TABLE IF NOT EXISTS Users(ID INTEGER PRIMARY KEY AUTOINCREMENT, Login TEXT NOT NULL, Password TEXT NOT NULL);";

                SQLiteCommand command = new SQLiteCommand(query, conn);

                command.ExecuteNonQuery();

            }
        }

        private void AddUser(string Login, string password)
        {
            string connstr = "Data Source=MyDBlite.db;Version=3;";

            using (SQLiteConnection conn = new SQLiteConnection(connstr))
            {
                conn.Open();

                string query = "INSERT INTO Users (Login, Password) VALUES (@log, @pas)";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@log", Login);
                cmd.Parameters.AddWithValue("@pas", password);

                int result = cmd.ExecuteNonQuery();


                if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    MessageBox.Show("Поля не должны быть пустыми.");
                    return;
                }

            }
        }



        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            
            textBox1.Text = "Введите логин";
            textBox1.ForeColor = Color.Gray;

            textBox2.Text = "Введите пароль";
            textBox2.ForeColor = Color.Gray;
            textBox2.UseSystemPasswordChar = false;
            CreateUser();
        }


        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void textBox1_MouseEnter(object sender, EventArgs e)
        {
           
        }

        private void buttonEnt_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;

            string connString = "Data Source=MyDBlite.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connString))
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM Users WHERE Login = @log AND Password = @pas";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@log", login);
                cmd.Parameters.AddWithValue("@pas", password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
               

                AddUser(textBox1.Text, textBox2.Text);

                if (count > 0)
                {
                    MessageBox.Show("Авторизация прошла успешно");
                    main newform = new main();
                    {
                        newform.Show();
                        this.Hide();
                    }

                }
                else MessageBox.Show("Неавторизован");

            }


            


            
        }

        private void textBox1_Enter(object sender, EventArgs e)  
        {
                if (textBox1.Text == "Введите логин")
                {
                    textBox1.Text = "";
                    textBox1.ForeColor = Color.Black;
                }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = "Введите логин";
                textBox1.ForeColor = Color.Gray;
            }
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "Введите пароль")
            {
                textBox2.Text = "";
                textBox2.ForeColor = Color.Black;
                textBox2.UseSystemPasswordChar = true; 
            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                textBox2.UseSystemPasswordChar = false; // выключаем маску
                textBox2.Text = "Введите пароль";
                textBox2.ForeColor = Color.Gray;
            }
        }




        private void textBox2_MouseEnter(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonReg_Click(object sender, EventArgs e)
        {
            
            
                string login = textBox1.Text.Trim();
                string password = textBox2.Text.Trim();

                if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Поля не должны быть пустыми.");
                    return;
                }

                string connString = "Data Source=MyDBlite.db;Version=3;";

                using (SQLiteConnection conn = new SQLiteConnection(connString))
                {
                    conn.Open();

                    // Проверка, есть ли уже такой пользователь
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Login = @log";
                    SQLiteCommand checkCmd = new SQLiteCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@log", login);

                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (exists > 0)
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует.");
                        return;
                    }

                    // Добавление нового пользователя
                    string insertQuery = "INSERT INTO Users (Login, Password) VALUES (@log, @pass)";
                    SQLiteCommand insertCmd = new SQLiteCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@log", login);
                    insertCmd.Parameters.AddWithValue("@pass", password);

                    int rows = insertCmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Регистрация прошла успешно!");
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при регистрации.");
                    }
                }
            
        }
    }
}
