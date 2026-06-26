using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace приложение_фото
{
    public partial class Podpic : Form
    {
        Image ToView;
        
        
        public Podpic(Image view)
        {
            ToView = view;
            InitializeComponent();
        }

       
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if(ToView != null)
            {
                pictureBox1.Size=new Size(ToView.Width, ToView.Height);
                pictureBox1.BackgroundImage=ToView;
                loadPictureBox();
                return;
            }
            return;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {

        }
        //Рисовка
        Bitmap paintImage;
        Graphics paintGraphics;
        private void loadPictureBox()
        {
            int width = pictureBox1.Width;
            int height = pictureBox1.Height;

            paintImage = new Bitmap(ToView);

            paintGraphics = Graphics.FromImage(paintImage);

            pictureBox1.Image =paintImage;

            pictureBox1.MouseDown += new MouseEventHandler(pictureBox1_MouseDown);
            pictureBox1.MouseMove += new MouseEventHandler(pictureBox1_MouseMove);
            pictureBox1.MouseUp += new MouseEventHandler(pictureBox1_MouseUp);
            return;
        }

        Point lastPoint;
        bool isMouse = false;
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint=e.Location;
            isMouse=true;
            return;

        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            isMouse=false;
            return;
        }
        

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if(isMouse) 
                {
               
                    DrawLineInCanvas(e.Location);
              
            }
            return;

        }

 
        private void DrawLineInCanvas(Point currentPoint)
        {
            Pen pen = new Pen(Color.Black, 3f);

            paintGraphics.DrawLine(pen, lastPoint, currentPoint);

            lastPoint = currentPoint;

            pictureBox1.Refresh();
            return;

        }
        ColorDialog colorPicker = new ColorDialog();

        private void button2_Click(object sender, EventArgs e)
        {
            
        }
    }
}
