using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Eksen_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            pictureBox1.MouseDown += new MouseEventHandler(pictureBox1_MouseDown);
            pictureBox1.MouseUp += new MouseEventHandler(pictureBox1_MouseUp);
            pictureBox1.MouseMove += new MouseEventHandler(pictureBox1_MouseMove);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            degerAl();

        }

        void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (mouseDown == true)
            {
                btm.SetPixel(e.X, e.Y, Color.Green);
                gr.DrawImage(btm, 0, 0);                
            }
            
        }

        void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            mouseDown = false;            
        }

        //########################################################################

        void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            mouseDown = true;
            btm.SetPixel(e.X, e.Y, Color.Green);
            gr.DrawImage(btm, 0, 0);
        }

        //------------------------------------------------------------
        Graphics gr;
        Bitmap btm;
        bool mouseDown = false;
        int Xk;
        
        //------------------------------------------------------------

        public void degerAl()
        {
            gr = pictureBox1.CreateGraphics();
            btm = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            button2.Enabled = false;        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int x = Convert.ToInt16(textBox1.Text);
                Xk = x;
                gr.DrawLine(new Pen(Color.Black), new Point(x, 0), new Point(x, pictureBox1.Height));
            }
            catch
            {
                int x = pictureBox1.Width / 2;
                Xk = x;
                gr.DrawLine(new Pen(Color.Black), new Point(x, 0), new Point(x, pictureBox1.Height));
            }
            button2.Enabled = true;
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Color renk = btm.GetPixel(0, 0);
            for (int y = 0; y < pictureBox1.Height; y++)
            {
                for (int x = 0; x < pictureBox1.Width; x++)
                {
                    if(renk != btm.GetPixel(x,y))
                    {
                        int fark = Xk - x;
                        gr.DrawLine(new Pen(Color.Green), new Point(x, y), new Point(Xk + fark, y));
                    }
                }
            }

            kaynagiYerlestir();
        }

        //#########################################################

        public void kaynagiYerlestir()
        {
            Point Kaynak = new Point(1, pictureBox1.Height / 2);
            int alpha = 255;
            int i = 0;
            int a = 1;
            int alphaArtim = 0;
            while (alpha > 0)
            {
                if (alpha >= 0)
                {
                    gr.DrawEllipse(new Pen(Color.FromArgb(alpha, Color.White)), Kaynak.X - (a / 2), Kaynak.Y - (a / 2), a, a);
                    a++;
                    i++;
                    alphaArtim++;
                    if ((alpha > 0) && (alphaArtim % 4 == 0))
                    {
                        alpha -= 1;
                        alphaArtim = 0;
                    }
                }
            }
        }

        //#########################################################
    }
}
