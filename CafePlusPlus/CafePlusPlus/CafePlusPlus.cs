using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CafePlusPlus
{
    public partial class CafePlusPlus : Form
    {
        public CafePlusPlus()
        {
            InitializeComponent();
        }

        static readonly ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(Genel.conString);
        IDatabase bag = muxer.GetDatabase();

        private void Kutu_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                PictureBox p = (PictureBox)sender;
                if (p.Name == "Kutu1") Kutu1.Image = KutuResimleri.Images[1];
                else if (p.Name == "Kutu2") Kutu2.Image = KutuResimleri.Images[1];
                else if (p.Name == "Kutu3") Kutu3.Image = KutuResimleri.Images[1];
                else if (p.Name == "Kutu4") Kutu4.Image = KutuResimleri.Images[1];
            }
            catch { MessageBox.Show("Giriş butonlarında bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 202", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Kutu_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                if (SifreOnizlemesi.TextLength < 4)
                {
                    PictureBox p = (PictureBox)sender;
                    string numara = "";
                    if (p.Name == "Kutu1") { Kutu1.Image = KutuResimleri.Images[0]; numara = "1"; }
                    else if (p.Name == "Kutu2") { Kutu2.Image = KutuResimleri.Images[0]; numara = "2"; }
                    else if (p.Name == "Kutu3") { Kutu3.Image = KutuResimleri.Images[0]; numara = "3"; }
                    else if (p.Name == "Kutu4") { Kutu4.Image = KutuResimleri.Images[0]; numara = "4"; }
                    SifreOnizlemesi.Text += numara;
                    if (SifreOnizlemesi.TextLength > 3)
                    {
                        this.Enabled = false;
                        Cursor.Current = Cursors.WaitCursor;
                        try
                        {
                            foreach (var item in bag.HashGetAll("Yonetim"))
                            {
                                if (SifreOnizlemesi.Text == item.Name)
                                {
                                    Genel.Sifre = item.Name;
                                    Genel.AdSoyad = item.Value.ToString().Split(';')[0];
                                    //yuvarlakForm();
                                    Masalar m = new Masalar();
                                    Hide(); m.Show();
                                    //Hoşgeldin.Text = "Hoş Geldin, " + Genel.AdSoyad + "!\nGiriş Yapılıyor..";
                                }
                            }
                            SifreOnizlemesi.Clear();
                        }
                        catch { MessageBox.Show("Giriş sırasında bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 200", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Error); SifreOnizlemesi.Clear(); }
                        this.Enabled = true; Cursor.Current = Cursors.Default;
                    }
                }
                else SifreOnizlemesi.Clear();
            }
            catch { MessageBox.Show("Giriş butonlarında bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 201", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void CafePlusPlus_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Cikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Kucult_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}
