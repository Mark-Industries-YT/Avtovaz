using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace приложение_фото
{
    public partial class Document : Form
    {
        public Document()
        {
            InitializeComponent();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult rsl = MessageBox.Show("Вы действительно хотите выйти?", "Внимание!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(rsl==DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        Image MemForImage;
        private void LoadImage(bool jpg)
        {
            openFileDialog1.InitialDirectory = "c:";
            if(jpg)
            {
                openFileDialog1.Filter = "image(JPEG)files(*.jpg)|*.jpg|All files(*.*)|*.*";
            }
            else
            {
                openFileDialog1.Filter = "image(PNG)files(*.png)|*.png|All files(*.*)|*.*";
            }
            if(openFileDialog1.ShowDialog()==DialogResult.OK)
            {
                try
                {
                    MemForImage = Image.FromFile(openFileDialog1.FileName);
                    pictureBox1.Image = MemForImage;
                }
                catch(Exception ex) 
                {
                    MessageBox.Show("Не удалось загрузить файл: "+ex.Message);
                }
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Form Form2 = new Podpic(MemForImage);
            Form2.ShowDialog();
        }

        private void вФорматеJPGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadImage(true);
        }

        private void вФорматеPNGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadImage(false);
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            LoadImage(true);
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            LoadImage(false);
        }
    }
}
