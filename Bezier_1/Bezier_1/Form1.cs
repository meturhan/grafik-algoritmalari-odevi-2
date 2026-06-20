using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bezier_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            pictureBox1.MouseDown += new MouseEventHandler(pictureBox1_MouseDown); // mousedown eventi eklendi
        }

        //---------------------------------------------------------
        Graphics gr;
        Bitmap btm;
        //---------------------------------------------------------

        //#########################################################

        public void degerYukle() // �lk de�erleri veren fonksiyon...
        {
            gr = pictureBox1.CreateGraphics();
            btm = new Bitmap(pictureBox1.Width, pictureBox1.Height, gr);
        }

        //#########################################################

        private void Form1_Load(object sender, EventArgs e)
        {
            degerYukle(); // ��len ba�las�n
        }

        //#########################################################
        
        //mouse ile t�klanan yere piksel konulsun
        void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            btm.SetPixel(e.Location.X, e.Location.Y, Color.Black);
            gr.DrawImage(btm, 0, 0);
            //gr.DrawString(e.Location.X.ToString()+","+e.Location.Y.ToString(),new Font("Georgia",10),new SolidBrush(Color.Tomato),e.Location);
        }

        //#########################################################

        //esas o�lan sahneye ��ks�n
        public void bezierBul()
        {
            try
            {
                Point ilkNokta = new Point(); // bezier e�risinin ba�lang�c�
                Point sonNokta = new Point(); // bezier e�risinin biti�i

                Color renk = btm.GetPixel(0, 0);

                int x = 0, y = 0; // picturebox �n ilk nooktas�ndan ba�layacak

                // ilk noktadan itibaren rengi siyah olan pikseli ara
                while (btm.GetPixel(x, y) == renk)
                {
                    if (y < pictureBox1.Height)
                    {
                        y++;
                    }
                    if (y == pictureBox1.Height)
                    {
                        x++;
                        y = 0;
                    }
                }

                progressBar1.Value += 10;
                progressBar1.Update();

                // buldu�umuz piksel ilk noktad�r
                ilkNokta.X = x;
                ilkNokta.Y = y;

                y = 0;
                x = pictureBox1.Width - 1;

                //sol taraftan itibaren son noktay� ar�yoruz
                while (btm.GetPixel(x, y) == renk)
                {
                    if (y < pictureBox1.Height)
                    {
                        y++;
                    }
                    if (y == pictureBox1.Height)
                    {
                        x--;
                        y = 0;
                    }
                }

                //progressbar bize klavuz olsun
                progressBar1.Value += 10;
                progressBar1.Update();

                //buldu�umuz nokta bezierin son noktas�d�r
                sonNokta.X = x;
                sonNokta.Y = y;

                //noktalar� g�relim
                label2.Text = ilkNokta.X.ToString() + "," + ilkNokta.Y.ToString();
                label3.Text = sonNokta.X.ToString() + "," + sonNokta.Y.ToString();

                Point[] noktaDizi = new Point[20];
                int sira = 0;
                x = 0;
                y = 0;
                bool ilkNoktaMi = false;

                // ilk nokta d���ndakileri diziye alal�m...
                while (x < pictureBox1.Width)
                {
                    if (btm.GetPixel(x, y) != renk)
                    {
                        if (ilkNoktaMi == false)
                        {
                            noktaDizi[sira] = new Point(x, y);
                            sira++;
                            gr.DrawEllipse(new Pen(Color.Red), x - 2, y - 2, 4, 4);
                            progressBar1.Value += 1;
                        }
                        ilkNoktaMi = false;
                    }
                    if (y < pictureBox1.Height)
                    {
                        y++;
                    }
                    if (y == pictureBox1.Height)
                    {
                        x++;
                        y = 0;
                    }
                }

                progressBar1.Value += 10;
                progressBar1.Update();

                int sonSira = sira;
                float artim = 1 / (float)sira;
                float t;
                int index = 0;

                for (t = 0; t < 1; t += artim)
                {
                    index++;
                }

                Point[] bezier = new Point[index + 1]; // bezier dizisi

                index = 0;

                for (t = 0; t < 1; t += artim)
                {
                    double toplamX = 0, toplamY = 0;

                    for (int i = 0; i <= sira - 1; i++)
                    {
                        // sira  ,nokta say�s�n� g�steriyor...
                        double carpim = (faktoriyel(sira - 1) / (faktoriyel(i) * faktoriyel(sira - 1 - i))) * Math.Pow((double)t, (double)i) * Math.Pow((double)(1 - (double)t), (double)((double)sira - 1 - (double)i));
                        toplamX += noktaDizi[i].X * carpim;
                        toplamY += noktaDizi[i].Y * carpim;

                    }

                    bezier[index].X = (int)toplamX;
                    bezier[index].Y = (int)toplamY;
                    index++;
                    progressBar1.Value += 1;
                }
                bezier[index] = sonNokta;

                gr.DrawCurve(new Pen(Color.Green), bezier);
                progressBar1.Value = 0;

            }
            catch(Exception ex)
            {
                gr.DrawString(ex.Message, new Font("Georgia", 20), new SolidBrush(Color.BlueViolet), new Point(0, 0));
            }

        }

        //##############################################################

        private void button1_Click(object sender, EventArgs e)
        {
            bezierBul();
        }
        //#############################################
        public int faktoriyel(int n)
        {
            int fakt = 1;
            for (; n > 0; n--)
            {
                fakt *= n;            
            }
            return fakt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            gr.Clear(Color.White);
            pictureBox1.Refresh();
            btm.Dispose();
            btm = new Bitmap(pictureBox1.Width, pictureBox1.Height, gr);
            
        }

    }
}
