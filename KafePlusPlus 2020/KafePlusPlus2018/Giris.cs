using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using StackExchange.Redis;

namespace KafePlusPlus2019
{
    public partial class Giris : Form
    {
        public Giris() {
            InitializeComponent(); this.Text += Genel.Prefix;
        }

        static readonly ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(Genel.conString);
        IDatabase bag = muxer.GetDatabase(Genel.dbID);

        int loading = 0;

        private void GirisSayaci_Tick(object sender, EventArgs e)
        {

            //try {
                AnaMenu aMenu = new AnaMenu();
                loading++; if (loading >= 1) { GirisSayaci.Stop(); loading = 0; this.Hide(); aMenu.Show(); }
            //} catch { MessageBox.Show("Sayaçta bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 205", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Error); Application.Exit(); }
        }

        void yuvarlakForm()
        {
            loading = 0; SolPanel.Visible = false; SagPanel.Visible = false; GirisSayaci.Start();
            GraphicsPath sekil = new GraphicsPath(); sekil.AddEllipse(165, 10, 520, 520);
            Region sekilbolge = new Region(sekil); this.Region = sekilbolge;
        }

        private void Araclar_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                PictureBox p = (PictureBox)sender;
                if (p.Tag.ToString() == "Cikis")
                {
                    CikisButonu.Image = AracResimleri.Images[0];
                    Application.Exit();
                }
                else if (p.Tag.ToString() == "Kucultme")
                {
                    KucultmeButonu.Image = AracResimleri.Images[2]; this.WindowState = FormWindowState.Minimized;
                }
            }
            catch { MessageBox.Show("Araç butonlarında bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 204", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Araclar_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                PictureBox p = (PictureBox)sender;
                if (p.Tag.ToString() == "Cikis") CikisButonu.Image = AracResimleri.Images[1];
                else if (p.Tag.ToString() == "Kucultme") KucultmeButonu.Image = AracResimleri.Images[3];
            }
            catch { MessageBox.Show("Araç butonlarında bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 203", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Kutu_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                PictureBox p = (PictureBox)sender;
                if (p.Tag.ToString() == "Kutu1") Kutu1.Image = KutuResimleri.Images[1];
                else if (p.Tag.ToString() == "Kutu2") Kutu2.Image = KutuResimleri.Images[1];
                else if (p.Tag.ToString() == "Kutu3") Kutu3.Image = KutuResimleri.Images[1];
                else if (p.Tag.ToString() == "Kutu4") Kutu4.Image = KutuResimleri.Images[1];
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
                    if (p.Tag.ToString() == "Kutu1") { Kutu1.Image = KutuResimleri.Images[0]; numara = "1"; }
                    else if (p.Tag.ToString() == "Kutu2") { Kutu2.Image = KutuResimleri.Images[0]; numara = "2"; }
                    else if (p.Tag.ToString() == "Kutu3") { Kutu3.Image = KutuResimleri.Images[0]; numara = "3"; }
                    else if (p.Tag.ToString() == "Kutu4") { Kutu4.Image = KutuResimleri.Images[0]; numara = "4"; }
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
                                    yuvarlakForm();
                                    Hoşgeldin.Text = "Hoş Geldin, " + Genel.AdSoyad + "!\nGiriş Yapılıyor..";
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

        private void Giris_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Giris_Load(object sender, EventArgs e)
        {
            
        }

        private void SolPanel_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}