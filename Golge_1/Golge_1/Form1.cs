using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Golge_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            pictureBox1.MouseDown += new MouseEventHandler(pictureBox1_MouseDown);
        }

        void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            Kaynak.X = e.X;
            Kaynak.Y = e.Y;
            Brush b;
            b = Brushes.Red;
            gr.FillEllipse(b, Kaynak.X, Kaynak.Y, 5, 5);
            try
            {
                KaynakGucu = Convert.ToInt16(textBox1.Text);
                
            }
            catch
            {
                KaynakGucu = 1;            
            }

            try
            {
                KaynakUzunlugu = Convert.ToInt16(textBox2.Text);
            }
            catch
            {
                KaynakUzunlugu = 2;
            }

            int i = KaynakGucu;
            while (i > 0)
            {
                kaynagiYerlestir();
                i--;
            }
            gr.FillEllipse(b, Kaynak.X, Kaynak.Y, 5, 5);
        }
        //-------------------------------------------
        Graphics gr;
        Bitmap btm;
        Point Kaynak;
        int KaynakGucu = 1;
        int KaynakUzunlugu = 2;
        //-------------------------------------------

        public void degerAl()
        {
            gr = pictureBox1.CreateGraphics();
            btm = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            Kaynak = new Point();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            degerAl();
        }
        //###############################################################

        
        private void button1_Click(object sender, EventArgs e)
        {
            Brush b;
            b = Brushes.Blue;
            gr.FillEllipse(b, 200,50, 300, 300);
            gr.FillEllipse(b, 20, 100, 150, 150);
            gr.FillRectangle(b, 300, 300, 150, 300);
        }

        //########################################################
        public void kaynagiYerlestir()
        {
            int alpha = 255;            
            int i = 0;
            int a = 1;
            int alphaArtim = 0;
            while (alpha>0)
            {
                if (alpha >= 0)
                {
                    gr.DrawEllipse(new Pen(Color.FromArgb(alpha, Color.White)), Kaynak.X - (a / 2), Kaynak.Y - (a / 2), a, a);
                    a++;
                    i++;
                    alphaArtim++;
                    if ((alpha > 0) && (alphaArtim % KaynakUzunlugu == 0))
                    {
                        alpha -= 1;
                        alphaArtim = 0;
                    }
                }
            }
        }

        //########################################################################
    }
}
