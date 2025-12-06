using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace project_1.SushiBar
{
    public partial class registration : Form
    {

        public registration()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Регистрация_Load(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 order = new Form2();
            order.Show();
            this.Hide();
            MessageBox.Show("Регистрация прошла успешно!");
            {
                string Name, Email, Password, Login;
                Name = textBox1.Text;
                Email = textBox2.Text;
                Password = textBox3.Text;
                Login = textBox4.Text;

                string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source= E:\Модел и анализ ПО\Database1.accdb";
                using (OleDbConnection dbConnection = new OleDbConnection(connectionString))
                {
                    try
                    {
                        dbConnection.Open();

                        string query = "INSERT INTO Clients VALUES ('" + @Name + "', '" + @Email + "', '" + @Password + "', '" + @Login + "')";
                        OleDbCommand dbCommand = new OleDbCommand(query, dbConnection);

                        int result = dbCommand.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Данные добавлены успешно!");
                        }
                        else
                        {
                            MessageBox.Show("Ошибка выполнения - данные не добавлены");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message);
                    }
                }
            }
        }
    }
}
