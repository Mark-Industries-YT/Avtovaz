using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using приложение_фото;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Автоваз
{
    public partial class MENU : Form
    {
        public MENU()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Sotrud f2 = new Sotrud();
            f2.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Vodila f2 = new Vodila();
            f2.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Avto f2 = new Avto();
            f2.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            TexPoder f2 = new TexPoder();
            f2.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            NasAvto f2 = new NasAvto();
            f2.Show();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Document f2 = new Document();
            f2.Show();
        }

        private void MENU_Load(object sender, EventArgs e)
        {
            this.button7.Location = new Point(
           this.button7.Location.X,
           this.button7.Location.Y);

            button7.Location = new Point(button7.Location.X, button7.Location.Y);
        }

        private void button1_MouseMove(object sender, MouseEventArgs e)
        {
            
           
        }
        int r=0,xod=50,proxod=0;

        private void label2_Click(object sender, EventArgs e)
        {

        }
        public int publictime,publictime2;
        private void timer1_Tick(object sender, EventArgs e)
        {

            publictime += 1;
            label2.Text = Convert.ToString(publictime);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Test f2 = new Test();
            f2.Show(); 
        }
        
        private void label4_Click(object sender, EventArgs e)
        {
            
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            publictime2 += 1;
            label4.Text = Convert.ToString(publictime2);
            if(publictime2>=30)
            {
                publictime = 0;
                label4.Text = Convert.ToString(publictime2);
            }
        }

        private void button7_MouseMove(object sender, MouseEventArgs e)
        {
            if (proxod!=5)
            {
                button7.Location = new Point(button7.Location.X , button7.Location.Y+ xod );
                r += xod;
                proxod += 1;
            }
            else
            {
                button7.Location = new Point(button7.Location.X , button7.Location.Y- r );
                r = 0;
                proxod = 0;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
               "Упс Произошла техническая ошибка ;3",
               "Внимание",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information,
               MessageBoxDefaultButton.Button1,
               MessageBoxOptions.DefaultDesktopOnly);
        }
    }
}
