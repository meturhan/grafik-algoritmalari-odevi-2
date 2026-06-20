using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Disbukey_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            degerAl();
        }

        // Globaller -----------------------------------------------
        Graphics gr;
        Bitmap btm;
        //-----------------------------------------------

        public void degerAl()
        {
            gr = pictureBox1.CreateGraphics();
            btm = new Bitmap(pictureBox1.Width, pictureBox1.Height, gr);
            button2.Enabled = false;
        }

        //################################################################

        private void button1_Click(object sender, EventArgs e) // Noktalar
        {
            btm.Dispose();
            btm = new Bitmap(pictureBox1.Width, pictureBox1.Height, gr);
            gr.Clear(Color.White);
            Random rnd = new Random();

            for (int i = 0; i < numericUpDown1.Value; i++)
            {
                int setX = rnd.Next(1, pictureBox1.Width);
                int setY = rnd.Next(1, pictureBox1.Height);

                btm.SetPixel(setX, setY, Color.Black);
            }
            gr.DrawImage(btm, new Point(0, 0));
            button2.Enabled = true;
            
        }

        //################################################################

        private void button2_Click(object sender, EventArgs e)
        {
            disBuk();
        }

        //################################################################

        public Point Kontrolcu(Point p1, Point p2) // CizCizgi Fonksiyonunun �vey karde�idir
        {
            int x, y;
            x = Math.Abs(p1.X - p2.X);
            y = Math.Abs(p1.Y - p2.Y);

            Color kesisimRenk = btm.GetPixel(0,0);            

            Point cP = new Point();

            cP.X = p1.X;
            cP.Y = p1.Y;

            if (y == 0)
            {
                y = 1;
            }
            if (x == 0)
            {
                x = 1;
            }

            float artim = (float)y / (float)x;
            float deger = 0;
            
            if (artim < 1)
            {
                while (cP.X != p2.X && cP.Y != p2.Y)
                {                               
                    deger += artim;

                    if (deger >= 1)
                    {
                        deger -= 1;
                        if (cP.Y <= p2.Y)
                        {
                            cP.Y++;
                        }
                        else
                        {
                            cP.Y--;
                        }
                    }

                    if (cP.X <= p2.X)
                    {
                        cP.X++;
                    }
                    else
                    {
                        cP.X--;
                    }
                    
                    try
                    {
                        if (kesisimRenk != btm.GetPixel(cP.X, cP.Y))
                        {
                            return cP;
                        }
                    }
                    catch { }
                }

                if (cP.X == p2.X && cP.Y != p2.Y)
                {
                    while (cP.Y != p2.Y)
                    {                       
                        if (cP.Y <= p2.Y)
                        {
                            cP.Y++;
                        }
                        else
                        {
                            cP.Y--;
                        }
                        try
                        {
                            if (kesisimRenk != btm.GetPixel(cP.X, cP.Y))
                            {
                                return cP;
                            }
                        }
                        catch { }                      
                        
                    }
                }
            }

            else
            {
                artim = (float)x / (float)y;
                while (cP.X != p2.X && cP.Y != p2.Y)
                {              
                    deger += artim;

                    if (deger >= 1)
                    {
                        deger -= 1;
                        if (cP.X <= p2.X)
                        {
                            cP.X++;
                        }
                        else
                        {
                            cP.X--;
                        }
                    }

                    if (cP.Y <= p2.Y)
                    {
                        cP.Y++;
                    }
                    else
                    {
                        cP.Y--;
                    }
                    try
                    {
                        if (kesisimRenk != btm.GetPixel(cP.X, cP.Y))
                        {
                            return cP;
                        }
                    }
                    catch { }
                }

                if (cP.X == p2.X && cP.Y != p2.Y)
                {
                    while (cP.Y != p2.Y)
                    {                        
                        if (cP.Y <= p2.Y)
                        {
                            cP.Y++;
                        }
                        else
                        {
                            cP.Y--;
                        }

                        try
                        {
                            if (kesisimRenk != btm.GetPixel(cP.X, cP.Y))
                            {
                                return cP;
                            }
                        }
                        catch { }   
                    }
                }
            }            

            return new Point();
        }

        //################################################################

        public void disBuk()
        {
            Point baslangicNoktasi = new Point();

            int ilkSay = 1;

            while ((baslangicNoktasi.IsEmpty == true) && (ilkSay < pictureBox1.Width))

            {
                baslangicNoktasi = Kontrolcu(new Point(pictureBox1.Width - ilkSay, 0), new Point(pictureBox1.Width - ilkSay, pictureBox1.Height - 1));
                ilkSay++;
            }

            Point bitisNoktasi = new Point();
            Point kontrolNoktasi = new Point(baslangicNoktasi.X, 0);
            int bitirim = baslangicNoktasi.X;          
          

                while (kontrolNoktasi.X >= 0)
                {
                    kontrolNoktasi.X--;
                    bitisNoktasi = Kontrolcu(baslangicNoktasi, kontrolNoktasi);
                    if (bitisNoktasi.IsEmpty == false)
                    {
                        gr.DrawLine(new Pen(Color.Black), baslangicNoktasi, bitisNoktasi);
                        baslangicNoktasi = bitisNoktasi;
                    }
                }
                
                kontrolNoktasi.X++;

                while (kontrolNoktasi.Y < pictureBox1.Height)
                {
                    kontrolNoktasi.Y++;
                    bitisNoktasi = Kontrolcu(baslangicNoktasi, kontrolNoktasi);
                    if (bitisNoktasi.IsEmpty == false)
                    {
                        gr.DrawLine(new Pen(Color.Black), baslangicNoktasi, bitisNoktasi);
                        baslangicNoktasi = bitisNoktasi;
                    }
                }

                while (kontrolNoktasi.X < pictureBox1.Width)
                {
                    kontrolNoktasi.X++;
                    bitisNoktasi = Kontrolcu(baslangicNoktasi, kontrolNoktasi);
                    if (bitisNoktasi.IsEmpty == false)
                    {
                        gr.DrawLine(new Pen(Color.Black), baslangicNoktasi, bitisNoktasi);
                        baslangicNoktasi = bitisNoktasi;
                    }
                }

                while (kontrolNoktasi.Y >= 0)
                {
                    kontrolNoktasi.Y--;
                    bitisNoktasi = Kontrolcu(baslangicNoktasi, kontrolNoktasi);
                    if (bitisNoktasi.IsEmpty == false)
                    {
                        gr.DrawLine(new Pen(Color.Black), baslangicNoktasi, bitisNoktasi);
                        baslangicNoktasi = bitisNoktasi;
                    }
                }

                while (kontrolNoktasi.X >= bitirim)
                {
                    kontrolNoktasi.X--;
                    bitisNoktasi = Kontrolcu(baslangicNoktasi, kontrolNoktasi);
                    if (bitisNoktasi.IsEmpty == false)
                    {
                        gr.DrawLine(new Pen(Color.Black), baslangicNoktasi, bitisNoktasi);
                        baslangicNoktasi = bitisNoktasi;
                    }
                }
            
        }

        //################################################################
    }
}
