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
    public partial class Avto : Form
    {
        public string yourText;
        public Avto()
        {
            InitializeComponent();
        }

        private void Avto_Load(object sender, EventArgs e)
        {
            string path = " ";
            int avtolen;
            string[] pathFiles = Directory.GetFiles("../../avto/", "*.png", SearchOption.AllDirectories);
            avtolen = path.Length;
            string line;
            for(int i = 0; i< pathFiles.Length; i++)
            {
                int id = i;
                Bitmap yourPic = new Bitmap(pathFiles[id]);
                FileInfo yourFile = new FileInfo(pathFiles[id]);
                yourText = yourFile.Name;
                yourText = yourText.Replace(".png", "");
                if(i == 0)
                {
                    if (yourText != "")
                        pictureBox1.Image = yourPic;
                    path = yourText + ".txt";
                    if (File.Exists(yourText + ".txt"))
                    {
                        StreamReader sr = new StreamReader(path);
                        line = sr.ReadToEnd();
                        label1.Text = line;
                        sr.Close();
                    }
                }
                else if (i == 1)
                {
                    if (yourText != "")
                        pictureBox2.Image = yourPic;
                    path = yourText + ".txt";
                    if (File.Exists(yourText + ".txt"))
                    {
                        StreamReader sr = new StreamReader(path);
                        line = sr.ReadToEnd();
                        label2.Text = line;
                        sr.Close();
                    }
                }
                else if (i == 2)
                {
                    if (yourText != "")
                        pictureBox3.Image = yourPic;
                    path = yourText + ".txt";
                    if (File.Exists(yourText + ".txt"))
                    {
                        StreamReader sr = new StreamReader(path);
                        line = sr.ReadToEnd();
                        label3.Text = line;
                        sr.Close();
                    }
                }
                else if (i == 3)
                {
                    if(yourText!="")
                        pictureBox4.Image = yourPic;
                    path = yourText + ".txt";
                    if (File.Exists(yourText + ".txt"))
                    {
                        StreamReader sr = new StreamReader(path);
                        line = sr.ReadToEnd();
                        label4.Text = line;
                        sr.Close();
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NasAvto f2 = new NasAvto();
            f2.Show();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
