using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            this.Hide();
            form4.ShowDialog();
            this.Close();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string FIO = textBox1.Text;
            string telephone = textBox2.Text;
            string usluga = comboBox1.Text;
            string master = comboBox2.Text;

            OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source= E:\Database11.accdb");

            string ins = "INSERT INTO base VALUES ( '" + FIO + "','" + telephone + "', '" + usluga + "','" + master + "')";
            conn.Open();
            OleDbCommand dbCommand = new OleDbCommand(ins, conn);
            if (dbCommand.ExecuteNonQuery() != 1)
                MessageBox.Show("Ошибка выполнения запроса", "Внимание!");
            else
                MessageBox.Show("Данные добавлены", "Внимание!");
            conn.Close();
        }
    }
}
