using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Автоваз
{
    public partial class TexPoder : Form
    {
        public int a,b;
        public bool check1,check2;
        public TexPoder()
        {
            InitializeComponent();
        }

        private void TexPoder_Load(object sender, EventArgs e)
        {
            label2.Text = "Добрый день Пользователь";
            button1.Text = "Да";
            button2.Text = "Нет";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            check2 = false;
            check1 =true;
            dialog();
        }
        public void dialog()
        {
            if (a == 0 && check1 == true)
            {
                a++;
                label2.Text = "Хорошо, вам нужна помощь";

            }
            else if (a == 0 && check2 == true)
            {
                MessageBox.Show(
                "Вы просчитались",
                "Внимание",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.DefaultDesktopOnly);
                Close();
            }
            else if (a == 1 && check1 == true)
            {
                a++;
                label2.Text = "Хорошо, ваша проблема состоит в покупке авто";
            }
            else if (a == 1 && check2 == true)
            {
                MessageBox.Show(
                "ТАК ЗАЧЕМ МЕНЯ ТРЕВОЖИТЬ",
                "Внимание",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.DefaultDesktopOnly);
                Close();
            }
            else if (a == 2 && check1 == true)
            {
                a++;
                label2.Text = "У вас есть в наличии 35 000 000 000 рублей";
            }
            //---------------------
            else if (a == 2 && check2 == true||a==4)
            {
                if (b == 0)
                {
                    a = 4;
                    b++;
                    label2.Text = "Извините но давайте вы лучше купите авто";
                }
                else if (b == 1 && check1 == true)
                {
                    b++;
                    label2.Text = "Отлично тогда У вас есть в наличии 35 000 000 000 рублей";
                }
                else if (b == 1 && check2 == true )
                {
                    MessageBox.Show(
                   "Ты допустил слишком много ошибок",
                   "Внимание",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information,
                   MessageBoxDefaultButton.Button1,
                   MessageBoxOptions.DefaultDesktopOnly);
                    Close();

                }
                else if (b == 2 && check1 == true )
                {
                    b++;
                    label2.Text = "Отлично тогда мы списываем деньги и покупаем за вас машину";
                }
                else if (b == 2 && check2 == true )
                {
                    MessageBox.Show(
                   "МЫ УЖЕ СПИСАЛИ ДЕНЬГИ С КРЕДИТНОЙ >:)",
                   "Внимание",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information,
                   MessageBoxDefaultButton.Button1,
                   MessageBoxOptions.DefaultDesktopOnly);
                    Close();

                }
            }
            else if (a == 3 && check1 == true)
            {
                label2.Text = "Отлично тогда мы списываем деньги и покупаем за вас машину";
            }
            else if (a == 3 && check2 == true)
            {
                label2.Text = "не бойтесь кредит уже оформлен и машина уже куплена";
                button1.Text = "Прекрасно";
                button2.Text = "Прекрасно";
                button1.Enabled= false;
                button2.Enabled= false;
            }
            else if (a == 4)
            {

            }
            //B
        }
        private void button2_Click(object sender, EventArgs e)
        {
            check1 = false;
            check2 =true;
            dialog();
        }
    }
}
