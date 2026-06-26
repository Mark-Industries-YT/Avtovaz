using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Автоваз
{
    public partial class NasAvto : Form
    {
        int n, m, i, j;

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public NasAvto()
        {
            InitializeComponent();
        }

        private void NasAvto_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            n = 6;
            StreamWriter sw = File.CreateText(textBox1.Text+".txt");
            sw.WriteLine(Convert.ToString(n));
            sw.WriteLine(Convert.ToString(m));
                sw.WriteLine(Convert.ToString(textBox1.Text));
                sw.WriteLine(Convert.ToString("Тип Двигателя:   "+comboBox1.Text));
                sw.WriteLine(Convert.ToString("Коробка передач:   " + comboBox2.Text));
                sw.WriteLine(Convert.ToString("Привод:   " + comboBox3.Text));
                sw.WriteLine(Convert.ToString("Цвет:   " + comboBox4.Text));
                sw.WriteLine(Convert.ToString("Комплектация:   " + comboBox5.Text));
            sw.Close();

            StreamReader SRD = new StreamReader(textBox1.Text + ".txt", Encoding.GetEncoding(1251));
            string Array = SRD.ReadToEnd();
            SRD.Close();

            string[] lines = System.Text.RegularExpressions.Regex.Split(Array, "\n");
            StreamWriter SWP = new StreamWriter(textBox1.Text + ".txt", false, Encoding.GetEncoding(1251));

            for (int i = 0; i < lines.Length; i++)
            {
                if (i == 0||i== 1)
                    continue;
                SWP.WriteLine(lines[i]);
            }
            SWP.Close();
        }
    }
}
