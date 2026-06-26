using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Автоваз
{
    public partial class Test : Form
    {
        public Test()
        {
            InitializeComponent();
        }

        private void Test_Load(object sender, EventArgs e)
        {
            button1.Enabled = false;
        }
        public bool a= true;
        public int publictime=15;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (publictime <= 0)
            {
                a = false;
                Application.Exit();
            }
            else
            {
                publictime -= 1;
                label2.Text = Convert.ToString(publictime);
            }
            
        }
        public int r = 0,xod=50,proxod=0;

        private void button7_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            timer2.Stop();
            button1.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            a = false;
            this.Close();
        }

        public void Test_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = a;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (proxod != 5)
            {
                button7.Location = new Point(button7.Location.X+xod, button7.Location.Y + xod);
                button7.Location = new Point(button7.Location.X + xod*2, button7.Location.Y );
                r += xod;
                proxod += 1;

            }
            else
            {
                button7.Location = new Point(button7.Location.X-r, button7.Location.Y - r);
                button7.Location = new Point(button7.Location.X - r*2, button7.Location.Y );
                r = 0;
                proxod = 0;
            }
            button7.Location = new Point(button7.Location.X + 3, button7.Location.Y + 3);
        }
    }
}
