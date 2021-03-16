using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CafePlusPlus
{
    public partial class Masalar : Form
    {
        public Masalar()
        {
            InitializeComponent();
        }

        static readonly ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(Genel.conString);
        IDatabase bag = muxer.GetDatabase();

        private void Cikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Masalar_FormClosed(object sender, FormClosedEventArgs e)
        {
            try { CafePlusPlus cpp = new CafePlusPlus(); cpp.Show(); }
            catch { MessageBox.Show("Ana menü kapatılırken bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 402", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); Application.Exit(); }
        }

        private void Ekran_Click(object sender, EventArgs e)
        {
            try
            {
                if (Ekran.ImageKey == "kucult.png")
                {
                    this.CenterToScreen(); this.FormBorderStyle = FormBorderStyle.FixedSingle;
                    this.WindowState = FormWindowState.Normal;
                    this.Width = 1000; this.Height = 617; this.CenterToScreen();
                    Ekran.ImageKey = "buyult.png";
                    if (Ekran.Text != "") Ekran.Text = "Büyük Ekran";
                }
                else
                {
                    this.FormBorderStyle = FormBorderStyle.None; this.WindowState = FormWindowState.Maximized;
                    this.Width = 1000; this.Height = 617; Ekran.ImageKey = "kucult.png";
                    if (Ekran.Text != "") Ekran.Text = "Küçük Ekran";
                }
            }
            catch { MessageBox.Show("Ekran küçültme butonunda bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 405", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void MenuGorunurluk_Click(object sender, EventArgs e)
        {
            try
            {
                if (MenuGorunurluk.ImageKey == "gizle.png") { MenuGorunurluk.ImageKey = "goster.png"; YanPanel.Visible = false; }
                else { MenuGorunurluk.ImageKey = "gizle.png"; YanPanel.Visible = true; }
            }
            catch { MessageBox.Show("Gizleme butonunda bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 406", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        void tasimaMenusuSifirla()
        {
            doluMasa.Text = "Masa X"; bosMasa.Text = "Masa X";
            doluMasa.ForeColor = Color.LightGray; bosMasa.ForeColor = Color.LightGray;
            MasaTasimaPaneli.Visible = false;
        }

        private void MasaTasi_Click(object sender, EventArgs e)
        {
            if (MasaTasimaPaneli.Visible == false) MasaTasimaPaneli.Visible = true;
            else tasimaMenusuSifirla();
        }

        ArrayList masaKontrolListesi = new ArrayList();
        ArrayList masaKontrolListesi2 = new ArrayList();
        void renkGetir()
        {
            masaKontrolListesi2.Clear();
            bool kontrol = false;

            foreach (var item in bag.HashGetAll("Masalar"))
            {
                string masaNo = item.Name;
                string[] veri = item.Value.ToString().Split(';');
                for (int i = 0; i < AnaPanel.Items.Count; i++)
                {
                    if (AnaPanel.Items[i].Text == masaNo)
                    {
                        if (veri[3] != "")
                        {
                            if (veri[1] != "")
                            {
                                DateTime zaman = Convert.ToDateTime(veri[1]);
                                DateTime simdi = Convert.ToDateTime(DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute);
                                TimeSpan kalan = simdi - zaman;
                                try
                                {
                                    if (Kontrol.uyariSuresiKontrol() != "Kapalı")
                                    {
                                        if (kalan.TotalMinutes >= int.Parse(Kontrol.uyariSuresiKontrol().Replace(" dakika", ""))) AnaPanel.Items[i].ImageKey = "UyariliMasa.png";
                                        else AnaPanel.Items[i].ImageKey = "KapaliMasa.png";
                                    }
                                    else AnaPanel.Items[i].ImageKey = "KapaliMasa.png";
                                }
                                catch { AnaPanel.Items[i].ImageKey = "KapaliMasa.png"; }
                            }
                            else AnaPanel.Items[i].ImageKey = "KapaliMasa.png";
                        }
                        else AnaPanel.Items[i].ImageKey = "AcikMasa.png";
                    }

                    if (!(masaKontrolListesi.Contains(masaNo)))
                    {
                        kontrol = true;
                    }
                    masaKontrolListesi2.Add(masaNo);
                }
            }

            if (kontrol == false)
            {
                for (int i = 0; i < masaKontrolListesi.Count; i++)
                {
                    if (!(masaKontrolListesi2.Contains(masaKontrolListesi[i].ToString())))
                    {
                        kontrol = true;
                        break;
                    }
                }
            }
            if (kontrol == true) veriGetir();
        }
        void veriGetir()
        {
            ArrayList Masalar = new ArrayList();

            //MasaSayaci.Enabled = false;
            AnaPanel.Items.Clear();
            foreach (var item in bag.HashGetAll("Masalar"))
            {
                string masaNo = item.Name;
                if (masaNo.Contains("Ortak Masa")) AnaPanel.Items.Add(masaNo);
                else Masalar.Add(masaNo);
            }

            ArrayList s = new ArrayList();
            for (int i = 0; i < Masalar.Count; i++)
            {
                try { s.Add(int.Parse(Masalar[i].ToString().Replace("Masa ", ""))); }
                catch { }
            }
            s.Sort();

            for (int i = 0; i < s.Count; i++)
            {
                AnaPanel.Items.Add("Masa " + s[i]);
            }


            masaKontrolListesi.Clear();
            for (int i = 0; i < AnaPanel.Items.Count; i++)
            {
                masaKontrolListesi.Add(AnaPanel.Items[i].Text);
            }

            renkGetir();
            //MasaSayaci.Enabled = true;
        }

        private void Masalar_Load(object sender, EventArgs e)
        {
            veriGetir();
            ToolTip AciklamaKutusu = new ToolTip();
            AciklamaKutusu.SetToolTip(Cikis, "Çıkış Yap:\nPersonel hesabından çıkış yapar.");
            AciklamaKutusu.SetToolTip(MasaTasi, "Masa Taşı:\nSeçtiğiniz masayı başka bir boş masaya taşımanızı sağlar.");
            AciklamaKutusu.SetToolTip(OrtakMasa, "Masa Birleştir:\nBirden fazla masayı tek bir masa ile yönetebilirsiniz.");
            AciklamaKutusu.SetToolTip(Ayarlar, "Ayarlar:\nUygulamanızın varsayılan ayarlarını kişiselleştirebilirsiniz.");
            AciklamaKutusu.SetToolTip(Ekran, "Ekran Boyutu:\nArayüzü küçük veya büyük ekran modunda kullanmanızı sağlar.");
            AciklamaKutusu.SetToolTip(Istatistik, "İstatistikler:\nGünlük, Aylık veya Yıllık istatistiklerinizi incelemenizi sağlar.");
            AciklamaKutusu.SetToolTip(AcilirMenu, "Menü:\nMenü butonlarının detaylı olarak gözükmesini sağlar.");
            AciklamaKutusu.SetToolTip(MenuGorunurluk, "Gizle/Göster:\nAraç menüsünü gizlemenizi veya göstermenizi sağlar.");
            /*AciklamaKutusu.SetToolTip(Logo, Kontrol.kafeIsimCek());
            AciklamaKutusu.SetToolTip(kafeIsim, Kontrol.kafeIsimCek());
            AciklamaKutusu.SetToolTip(Reklam, Genel.Prefix + " by Enes Alkuş");*/
        }
    }
}
