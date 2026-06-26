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
    public partial class Vxod : Form
    {
        public string yourText;
        public bool otvet;
        public Vxod()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[]pathFiles=Directory.GetFiles("../../cap/","*.png",SearchOption.AllDirectories);
            Random r=new Random();
            int id =r.Next(0,pathFiles.Length);
            Bitmap yourPic=new Bitmap(pathFiles[id]);
            FileInfo yourFile=new FileInfo(pathFiles[id]);
            yourText=yourFile.Name;
            yourText = yourText.Replace(".png", "");
            pictureBox1.Image = yourPic;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string proverka=textBox1.Text;
            if(proverka == yourText)
            {
                MessageBox.Show("Правильно");
                otvet = true;
                
            }
            else
            {
                MessageBox.Show("Неправильно");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login="admin",password="admin",ulogin=textBox2.Text,upassword=textBox3.Text;
            if (ulogin == login && password == upassword)
            {
                if (otvet == true)
                {
                    MessageBox.Show("Логин и пароль верны и капча пройдена");
                    MENU f2=new MENU();
                    f2.Show();
                }
                else
                {
                    MessageBox.Show("Логин и пароль верны но капча непройдена");
                }
            }
            else
            {
                MessageBox.Show("Логин и пароль неверны ");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MENU f2 = new MENU();
                f2.Show();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://info.avtovaz.ru/main");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
