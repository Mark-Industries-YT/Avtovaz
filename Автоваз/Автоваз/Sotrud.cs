using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Автоваз
{
    public partial class Sotrud : Form
    {
        int n, m, i, j;

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewCell cell in dataGridView1.SelectedCells) {
                dataGridView1.Rows.RemoveAt(cell.RowIndex);
                }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            n= dataGridView1.RowCount;
            m= dataGridView1.ColumnCount;
            StreamWriter sw = File.CreateText("data.txt");
            sw.WriteLine(Convert.ToString(n));
            sw.WriteLine(Convert.ToString(m));
            for(i=0; i<n; i++)
            {
                for(j=0; j<m; j++)
                {
                    sw.WriteLine(Convert.ToString(dataGridView1[j, i].Value));
                }
            }
            sw.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            StreamReader f = new StreamReader("data.txt");
            n=Convert.ToInt32(f.ReadLine());
            m= Convert.ToInt32(f.ReadLine());
            for(i=0;i<n-1;i++)
            {
                int rowNumber = dataGridView1.Rows.Add();
                dataGridView1.Rows[rowNumber].Cells["ID"].Value = f.ReadLine();
                dataGridView1.Rows[rowNumber].Cells[1].Value = f.ReadLine();
                dataGridView1.Rows[rowNumber].Cells[2].Value = f.ReadLine();
                dataGridView1.Rows[rowNumber].Cells["Tel"].Value = f.ReadLine();
                dataGridView1.Rows[rowNumber].Cells["@"].Value = f.ReadLine();
                dataGridView1.Rows[rowNumber].Cells["@"].Value = f.ReadLine();
                dataGridView1.Rows[rowNumber].Cells["OT"].Value = f.ReadLine();
                dataGridView1.Rows[rowNumber].Cells["Date"].Value = dateTimePicker1.Value.ToString();
            }
            f.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://info.avtovaz.ru/main");
        }
        private string result = "";
        private void button5_Click(object sender, EventArgs e)
        {
            result = "Строка 1\n\n";
            result = "Строка 2\nСтрока 3";
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += PrintPageHandler;
            PrintDialog printDialog = new PrintDialog();
            printDialog.Document=printDocument;
            if(printDialog.ShowDialog() == DialogResult.OK)
            {
                printDialog.Document.Print();
            }
        }
        void PrintPageHandler(object sender, PrintPageEventArgs e)
        {
            e.Graphics.DrawString(result, new Font("Arial", 14),Brushes.Black, 0, 0);
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int rowNumber = dataGridView1.Rows.Add();
            dataGridView1.Rows[rowNumber].Cells["ID"].Value = rowNumber;
            dataGridView1.Rows[rowNumber].Cells[1].Value = textBox1.Text;
            dataGridView1.Rows[rowNumber].Cells[2].Value = textBox2.Text;
            dataGridView1.Rows[rowNumber].Cells["Tel"].Value = textBox3.Text;
            dataGridView1.Rows[rowNumber].Cells["@"].Value = textBox4.Text;
            dataGridView1.Rows[rowNumber].Cells["OT"].Value = textBox5.Text;
            dataGridView1.Rows[rowNumber].Cells["Date"].Value = dateTimePicker1.Value.ToString();
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = ""; 
            textBox4.Text = "";
            textBox5.Text = "";
        }

        public Sotrud()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("ID", "Id");
            dataGridView1.Columns.Add("Fa", "Фамилия");
            dataGridView1.Columns.Add("Name", "Имя");
            dataGridView1.Columns.Add("Tel", "Телефон");
            dataGridView1.Columns.Add("@", "Email");
            dataGridView1.Columns.Add("OT", "отчество");
            dataGridView1.Columns.Add("Date", "Дата рождения");
        }
    }
}
