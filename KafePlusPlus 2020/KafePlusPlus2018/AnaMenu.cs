using KafePlusPlus2020;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace KafePlusPlus2019
{
    public partial class AnaMenu : Form
    {
        static readonly ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(Genel.conString);
        IDatabase bag = muxer.GetDatabase(Genel.dbID);
        public AnaMenu() { InitializeComponent(); this.Text += Genel.Prefix; Reklam.Text = Genel.Reklam;
            if (Kontrol.kafeIsimKontrol() != null) {
                Logo.Visible = false; kafeIsim.Text = Kontrol.kafeIsimCek();
                kafeIsim.Visible = true;
            }
            else {
                kafeIsim.Visible = false; Logo.Visible = true;
                try { Logo.Image = Image.FromFile(Kontrol.kafeLogoYolCek()); }
                catch { kafeIsim.Text = Kontrol.kafeIsimCek(); kafeIsim.Visible = true; Logo.Visible = false; }
            }
            if (Kontrol.aracCubuguKontrol() == true) {
                Gizle.ImageKey = "gizle.png"; YanPanel.Visible = true;
            }
            else if (Kontrol.aracCubuguKontrol() == false) {
                Gizle.ImageKey = "goster.png"; YanPanel.Visible = false;
            }
            if (Kontrol.masaBoyutKontrol() == "x64")
            {
                AnaPanel.SmallImageList = MasaResimler64;
                AnaPanel.LargeImageList = MasaResimler64;
                AnaPanel.Font = new Font(AnaPanel.Font.Name, 11, AnaPanel.Font.Style);
            }
            else if (Kontrol.masaBoyutKontrol() == "x72")
            {
                AnaPanel.SmallImageList = MasaResimler72;
                AnaPanel.LargeImageList = MasaResimler72;
                AnaPanel.Font = new Font(AnaPanel.Font.Name, 11, AnaPanel.Font.Style);
            }
            else if (Kontrol.masaBoyutKontrol() == "x80")
            {
                AnaPanel.SmallImageList = MasaResimler80;
                AnaPanel.LargeImageList = MasaResimler80;
                AnaPanel.Font = new Font(AnaPanel.Font.Name, 12, AnaPanel.Font.Style);
            }
            else if (Kontrol.masaBoyutKontrol() == "x90")
            {
                AnaPanel.SmallImageList = MasaResimler90;
                AnaPanel.LargeImageList = MasaResimler90;
                AnaPanel.Font = new Font(AnaPanel.Font.Name, 13, AnaPanel.Font.Style);
            }
            else if (Kontrol.masaBoyutKontrol() == "x100")
            {
                AnaPanel.SmallImageList = MasaResimler100;
                AnaPanel.LargeImageList = MasaResimler100;
                AnaPanel.Font = new Font(AnaPanel.Font.Name, 13, AnaPanel.Font.Style);
            }
            else if (Kontrol.masaBoyutKontrol() == "x120")
            {
                AnaPanel.SmallImageList = MasaResimler120;
                AnaPanel.LargeImageList = MasaResimler120;
                AnaPanel.Font = new Font(AnaPanel.Font.Name, 14, AnaPanel.Font.Style);
            }
        }


        ArrayList masaKontrolListesi = new ArrayList();
        ArrayList masaKontrolListesi2 = new ArrayList();
        ToolTip AciklamaKutusu = new ToolTip();

        private void MasaSayaci_Tick(object sender, EventArgs e)
        {
            try { renkGetir(); } catch { MasaSayaci.Enabled = false; MessageBox.Show("Masa kontrolünde bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 400", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }
        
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

            MasaSayaci.Enabled = false; AnaPanel.Items.Clear();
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
                catch {}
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

            renkGetir(); MasaSayaci.Enabled = true;
        }


        void tasimaMenusuSifirla() {
            doluMasa.Text = "Masa X"; bosMasa.Text = "Masa X";
            doluMasa.ForeColor = Color.LightGray; bosMasa.ForeColor = Color.LightGray;
            MasaTasimaPaneli.Visible = false;
        }

        private void AnaMenu_Load(object sender, EventArgs e)
        {
            MasaSayaci.Enabled = true;
            //try {
            veriGetir();
            AciklamaKutusu.SetToolTip(Cikis, "Çıkış Yap:\nPersonel hesabından çıkış yapar.");
            AciklamaKutusu.SetToolTip(MasaTasi, "Masa Taşı:\nSeçtiğiniz masayı başka bir boş masaya taşımanızı sağlar.");
            AciklamaKutusu.SetToolTip(OrtakMasa, "Masa Birleştir:\nBirden fazla masayı tek bir masa ile yönetebilirsiniz.");
            AciklamaKutusu.SetToolTip(Ayarlar, "Ayarlar:\nUygulamanızın varsayılan ayarlarını kişiselleştirebilirsiniz.");
            AciklamaKutusu.SetToolTip(Ekran, "Ekran Boyutu:\nArayüzü küçük veya büyük ekran modunda kullanmanızı sağlar.");
            AciklamaKutusu.SetToolTip(Istatistik, "İstatistikler:\nGünlük, Aylık veya Yıllık istatistiklerinizi incelemenizi sağlar.");
            AciklamaKutusu.SetToolTip(AcilirMenu, "Menü:\nMenü butonlarının detaylı olarak gözükmesini sağlar.");
            AciklamaKutusu.SetToolTip(Gizle, "Gizle/Göster:\nAraç menüsünü gizlemenizi veya göstermenizi sağlar.");
            AciklamaKutusu.SetToolTip(Logo, Kontrol.kafeIsimCek());
            AciklamaKutusu.SetToolTip(kafeIsim, Kontrol.kafeIsimCek());
            AciklamaKutusu.SetToolTip(Reklam, Genel.Prefix + " by Enes Alkuş");
            //} catch { MessageBox.Show("Ana menü yüklenirken bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 401", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void AnaMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            try { Giris KafeGiris = new Giris(); KafeGiris.Show(); }
            catch { MessageBox.Show("Ana menü kapatılırken bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 402", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        public static string kul_id = "";
        public static string kul_isim = "";
        private void AnaPanel_DoubleClick(object sender, EventArgs e)
        {
            MasaSayaci.Enabled = false;
            tasimaMenusuSifirla(); Reklam.Text = Genel.Reklam;
            if (Kontrol.sifresizMasaKontrol() == true)
            {
                kul_id = Genel.Sifre;
                kul_isim = Genel.AdSoyad;
            }
            else
            {
                Sifre sfre = new Sifre();
                sfre.ShowDialog();
            }
            if (kul_id != "")
            {
                foreach (var item in bag.HashGetAll("Masalar"))
                {
                    string masaNo = item.Name;
                    string acilisZamani = item.Value.ToString().Split(';')[0];
                    string sonSiparis = item.Value.ToString().Split(';')[1];
                    string kimvar = item.Value.ToString().Split(';')[2];
                    string icerik = item.Value.ToString().Split(';')[3];
                    if (masaNo == AnaPanel.FocusedItem.Text)
                    {
                        if (kimvar == "" || kimvar == kul_id)
                        {
                            bag.HashSet("Masalar", masaNo, acilisZamani + ";" + sonSiparis + ";" + kul_id + ";" + icerik);
                            Masa MasaHesap = new Masa(); Genel.MasaNo = AnaPanel.FocusedItem.Text;
                            MasaHesap.Tag = Genel.MasaNo;
                            MasaHesap.Text = Genel.MasaNo + " - " + Genel.Prefix; MasaHesap.ShowDialog();
                            kul_id = ""; kul_isim = "";
                        }
                        else
                        {
                            //MasaSayaci.Enabled = true;
                            string kim = bag.HashGet("Yonetim", kimvar).ToString().Split(';')[0];
                            if (kim == "") kim = "Bilinmeyen Kullanıcı";
                            MessageBox.Show("Açmak istediğiniz masa '" + kim + "' tarafından kullanılıyor.\nLütfen kullanıcının masadan çıkış yapmasını bekleyin.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        break;
                    }
                    //else MasaSayaci.Enabled = true;
                }
            }
            renkGetir();
        }

        private void AcilirMenu_Click(object sender, EventArgs e)
        {
            try {
                if (YanPanel.Width == 68)
                {
                    YanPanel.Width = 188;
                    AcilirMenu.ImageAlign = ContentAlignment.MiddleRight; Istatistik.ImageAlign = ContentAlignment.MiddleRight;
                    OrtakMasa.ImageAlign = ContentAlignment.MiddleRight; Bilgi.ImageAlign = ContentAlignment.MiddleRight;
                    Ekran.ImageAlign = ContentAlignment.MiddleRight; Cikis.ImageAlign = ContentAlignment.MiddleRight;
                    Ayarlar.ImageAlign = ContentAlignment.MiddleRight; MasaTasi.ImageAlign = ContentAlignment.MiddleRight;
                    AcilirMenu.Width = 170; Istatistik.Width = 170; MasaTasi.Width = 170;
                    Ekran.Width = 170; Cikis.Width = 170; OrtakMasa.Width = 170; Ayarlar.Width = 170; Bilgi.Width = 170;
                    AcilirMenu.Text = "Menü"; Istatistik.Text = "İstatistikler"; OrtakMasa.Text = "Masa Birleştir";
                    if (Ekran.ImageKey == "kucult.png") Ekran.Text = "Küçük Ekran";
                    else Ekran.Text = "Büyük Ekran"; Cikis.Text = "Çıkış"; Ayarlar.Text = "Ayarlar"; MasaTasi.Text = "Masa Taşı"; Bilgi.Text = "Bilgi Al";
                }
                else
                {
                    YanPanel.Width = 68;
                    AcilirMenu.Text = ""; Istatistik.Text = ""; OrtakMasa.Text = ""; Bilgi.Text = "";
                    Ekran.Text = ""; Cikis.Text = ""; Ayarlar.Text = ""; MasaTasi.Text = "";
                    AcilirMenu.ImageAlign = ContentAlignment.MiddleCenter; Istatistik.ImageAlign = ContentAlignment.MiddleCenter;
                    OrtakMasa.ImageAlign = ContentAlignment.MiddleCenter; MasaTasi.ImageAlign = ContentAlignment.MiddleCenter;
                    Ekran.ImageAlign = ContentAlignment.MiddleCenter; Cikis.ImageAlign = ContentAlignment.MiddleCenter;
                    Ayarlar.ImageAlign = ContentAlignment.MiddleCenter; Bilgi.ImageAlign = ContentAlignment.MiddleCenter;
                    AcilirMenu.Width = 50; Ayarlar.Width = 50; Istatistik.Width = 50; Bilgi.Width = 50;
                    Ekran.Width = 50; Cikis.Width = 50; OrtakMasa.Width = 50; MasaTasi.Width = 50;
                }
            } catch { MessageBox.Show("Açılır menüde bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 404", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void Ekran_Click(object sender, EventArgs e)
        {

            try {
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
            } catch { MessageBox.Show("Ekran küçültme butonunda bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 405", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void Cikis_Click(object sender, EventArgs e) { MasaSayaci.Stop(); this.Close(); }

        private void Gizle_Click(object sender, EventArgs e)
        {
            try {
                if (Gizle.ImageKey == "gizle.png") { Gizle.ImageKey = "goster.png"; YanPanel.Visible = false; }
                else { Gizle.ImageKey = "gizle.png"; YanPanel.Visible = true; }
            } catch { MessageBox.Show("Gizleme butonunda bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 406", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void sizeClick(object sender, EventArgs e)
        {
            ToolStripMenuItem ts = (ToolStripMenuItem)sender;
            if (ts.Tag.ToString() == "64") { AnaPanel.SmallImageList = MasaResimler64;
                AnaPanel.LargeImageList = MasaResimler64; Kontrol.masaBoyut("x64");
                AnaPanel.Font = new Font(AnaPanel.Font.Name, 11, AnaPanel.Font.Style); }
            else if (ts.Tag.ToString() == "72") { AnaPanel.SmallImageList = MasaResimler72;
                AnaPanel.LargeImageList = MasaResimler72; Kontrol.masaBoyut("x72");
                AnaPanel.Font = new Font(AnaPanel.Font.Name, 11, AnaPanel.Font.Style); }
            else if (ts.Tag.ToString() == "80") { AnaPanel.SmallImageList = MasaResimler80;
                AnaPanel.LargeImageList = MasaResimler80; Kontrol.masaBoyut("x80");
                AnaPanel.Font = new Font(AnaPanel.Font.Name, 12, AnaPanel.Font.Style);
            }
            else if (ts.Tag.ToString() == "90") { AnaPanel.SmallImageList = MasaResimler90;
                AnaPanel.LargeImageList = MasaResimler90; Kontrol.masaBoyut("x90");
                AnaPanel.Font = new Font(AnaPanel.Font.Name, 13, AnaPanel.Font.Style);
            }
            else if (ts.Tag.ToString() == "100"){ AnaPanel.SmallImageList = MasaResimler100;
                AnaPanel.LargeImageList = MasaResimler100; Kontrol.masaBoyut("x100");
                AnaPanel.Font = new Font(AnaPanel.Font.Name, 13, AnaPanel.Font.Style);
            }
            else if (ts.Tag.ToString() == "120") { AnaPanel.SmallImageList = MasaResimler120;
                AnaPanel.LargeImageList = MasaResimler120; Kontrol.masaBoyut("x120");
                AnaPanel.Font = new Font(AnaPanel.Font.Name, 14, AnaPanel.Font.Style);
            }
        }

        private void yenileToolStripMenuItem_Click(object sender, EventArgs e)
        { veriGetir(); }

        private void OrtakMasa_Click(object sender, EventArgs e)
        {
            try
            {
                MasaSayaci.Enabled = false;
                OrtakMasaPaneli omp = new OrtakMasaPaneli(); omp.ShowDialog();
                MasaSayaci.Enabled = true;
            }
            catch { MessageBox.Show("Bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 403", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }
        
        private void AnaPanel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(AnaPanel.SelectedItems.Count > 0)) Reklam.Text = Genel.Reklam;
        }

        private void Ayarlar_Click(object sender, EventArgs e)
        {
            //try { 
            MasaSayaci.Enabled = false;
            Ayarlar ayarlar = new Ayarlar(); ayarlar.Show(); this.Hide();
            //} catch { MessageBox.Show("Bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 555", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void MasaTasi_Click(object sender, EventArgs e)
        {
            if (MasaTasimaPaneli.Visible == false) MasaTasimaPaneli.Visible = true;
            else tasimaMenusuSifirla();
        }
        
        private void tasimaMenusuKapat_Click(object sender, EventArgs e)
        { tasimaMenusuSifirla(); }

        private void masaTasiyici_Click(object sender, EventArgs e)
        {
            if (doluMasa.Text != "Masa X" && bosMasa.Text != "Masa X")
            {
                MasaSayaci.Stop();
                string aciliszamani = null, sonsiparis = null, icerik = null;
                int kim = 0;
                foreach (var item in bag.HashGetAll("Masalar"))
                {
                    string masa = item.Name;
                    string[] veri = bag.HashGet("Masalar", masa).ToString().Split(';');
                    if (doluMasa.Text == masa)
                    {
                        aciliszamani = veri[0];
                        sonsiparis = veri[1];
                        icerik = veri[3];
                    }
                    if (doluMasa.Text == masa || bosMasa.Text == masa)
                    {
                        if (veri[2] != "") kim++;
                    }
                }

                if (kim > 1)
                    MessageBox.Show("masa açıkken taşıma yapamazsın");
                else
                {
                    bag.HashSet("Masalar", doluMasa.Text, ";;;");
                    bag.HashSet("Masalar", bosMasa.Text, aciliszamani + ";" + sonsiparis + ";;" + icerik);
                    tasimaMenusuSifirla(); veriGetir();
                }
                MasaSayaci.Start();

            }
        }

        private void AnaPanel_Click(object sender, EventArgs e)
        {
            if (AnaPanel.SelectedItems.Count == 1)
            {
                if (AnaPanel.FocusedItem.ImageKey.Contains("Kapali") || AnaPanel.FocusedItem.ImageKey.Contains("Uyarili"))
                {
                    if (MasaTasimaPaneli.Visible == true)
                    {
                        doluMasa.Text = AnaPanel.FocusedItem.Text;
                        doluMasa.ForeColor = Color.SpringGreen;
                    }
                    else
                    {

                        foreach (var item in bag.HashGetAll("Masalar"))
                        {
                            string masaNo = item.Name;
                            string[] veri = item.Value.ToString().Split(';');
                            if (masaNo == AnaPanel.FocusedItem.Text)
                            {
                                if (veri[0] != "" && veri[1] != "")
                                {
                                    DateTime zaman = Convert.ToDateTime(veri[0]);
                                    DateTime simdi = Convert.ToDateTime(DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute);
                                    TimeSpan kalan = simdi - zaman;

                                    DateTime zaman1 = Convert.ToDateTime(veri[1]);
                                    TimeSpan kalan1 = simdi - zaman1;
                                    if (AnaPanel.FocusedItem.Text.Contains("Ortak Masa"))
                                        Reklam.Text = AnaPanel.FocusedItem.Text.Replace("Ortak Masa ", "") + " numaralı ortak masa " + kalan.TotalMinutes + " dakikadır kapalı durumda.  -  Son Siparişi " + kalan1.TotalMinutes + " dakika önce alınmış.";
                                    else
                                        Reklam.Text = AnaPanel.FocusedItem.Text.Replace("Masa ", "") + " numaralı masa " + kalan.TotalMinutes + " dakikadır kapalı durumda.  -  Son Siparişi " + kalan1.TotalMinutes + " dakika önce alınmış.";
                                }
                                else Reklam.Text = Genel.Reklam;
                            }
                        }
                    }
                }
                else
                {
                    if (MasaTasimaPaneli.Visible == true)
                    {
                        bosMasa.Text = AnaPanel.FocusedItem.Text;
                        bosMasa.ForeColor = Color.SpringGreen;
                    }
                    else Reklam.Text = Genel.Reklam;
                }
            }
            else Reklam.Text = Genel.Reklam;
        }

        private void Istatistik_Click(object sender, EventArgs e)
        {
            MasaSayaci.Enabled = false;
            Rapor r = new Rapor();
            r.Show();
            this.Hide();
        }
        private void sagTikMenu_Opening(object sender, CancelEventArgs e)
        {
            if (AnaPanel.SelectedItems.Count == 1)
            {
                sagTikMenu.Items[2].Visible = true;
                if (AnaPanel.FocusedItem.Text.Contains("Ortak Masa"))
                    sagTikMenu.Items[1].Visible = true;
            }
            else if (AnaPanel.SelectedItems.Count > 1)
            {
                sagTikMenu.Items[0].Visible = true;
                sagTikMenu.Items[2].Visible = true;
                foreach (ListViewItem item in AnaPanel.SelectedItems)
                {
                    if (item.Text.Contains("Ortak Masa"))
                    {
                        sagTikMenu.Items[1].Visible = true;
                        break;
                    }
                }
            }
        }

        private void sagTikMenu_Closed(object sender, ToolStripDropDownClosedEventArgs e)
        {
            sagTikMenu.Items[0].Visible = false;
            sagTikMenu.Items[1].Visible = false;
            sagTikMenu.Items[2].Visible = false;
        }

        private void masayıKapatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            DialogResult rd = MessageBox.Show("Seçilen masaların içeriğini sıfırlamak istediğinize emin misiniz?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rd == DialogResult.Yes)
            {
                foreach (ListViewItem item in AnaPanel.SelectedItems)
                { bag.HashSet("Masalar", item.Text, ";;;"); }
                renkGetir();
            }
        }

        private void masalarıAyırToolStripMenuItem_Click(object sender, EventArgs e)
        {

            DialogResult rd = MessageBox.Show("Seçilen masaları ayırmak istediğinize emin misiniz?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rd == DialogResult.Yes)
            {
                string icerik = null, acilisZamani = null, sonsiparis = null;
                foreach (ListViewItem item in AnaPanel.SelectedItems)
                {
                    if (item.Text.Contains("Ortak Masa"))
                    {
                        string[] masalar = null;
                        string masa = item.Text.Substring(12).Replace(")", "");
                        masalar = masa.Split(',');
                        for (int i = 0; i < masalar.Length; i++) { masalar[i] = "Masa " + masalar[i]; }

                        string[] veri = bag.HashGet("Masalar", item.Text).ToString().Split(';');


                        icerik = veri[3];
                        acilisZamani = veri[0];
                        sonsiparis = veri[1];

                        bag.HashDelete("Masalar", item.Text);


                        bool icerikaktarim = false;
                        for (int i = 0; i <= masalar.Length - 1; i++)
                        {
                            if (icerikaktarim == false && icerik != "")
                            {
                                bag.HashSet("Masalar", masalar[i], acilisZamani + ";" + sonsiparis + ";;" + icerik);
                                icerikaktarim = true;
                            }
                            else
                            {
                                bag.HashSet("Masalar", masalar[i], ";;;");
                            }
                        }
                        veriGetir();
                        if (icerik != "") MessageBox.Show(item.Text + "isimli ortak masanın ayırma işlemi başarıyla tamamlandı.\n\nMasa verileri " + masalar[0].Replace("Masa ", "") + " numaralı masaya aktarıldı.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                MessageBox.Show("Ortak masa ayırma işlemi başarıyla tamamlandı.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void masalarıBirleştirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MasaSayaci.Enabled = false;
            try
            {
                ArrayList kullanicilar = new ArrayList();
                Dictionary<string, string> omasa = new Dictionary<string, string>();
                ArrayList masalar = new ArrayList();
                foreach (ListViewItem item in AnaPanel.SelectedItems)
                {
                    if (!item.Text.Contains("Ortak Masa"))
                        masalar.Add(item.Text);
                }
                if (masalar.Count > 1 && masalar.Count < 11)
                {
                    string icerik = null;
                    string isim = "";
                    foreach (ListViewItem item in AnaPanel.SelectedItems)
                    {
                        if (!item.Text.Contains("Ortak Masa"))
                        {
                            if (isim != "")
                                isim += "," + item.Text.Replace("Masa ", "");
                            else isim += item.Text.Replace("Masa ", "");
                            string[] veri = bag.HashGet("Masalar", item.Text).ToString().Split(';');
                            if (veri[3] != "")
                            {
                                icerik = veri[3];
                                string[] k = icerik.Split('&');
                                foreach (var items in k)
                                { kullanicilar.Add(items); }
                            }
                        }
                    }
                    for (int i = 0; i < kullanicilar.Count; i++)
                    {
                        string[] y = kullanicilar[i].ToString().Split('|');
                        if (omasa.Keys.Contains(y[0]))
                        {
                            int b = Array.IndexOf(omasa.Keys.ToArray(), y[0]);
                            if (omasa.ElementAt(b).Value != "")
                                omasa[y[0]] = omasa.ElementAt(b).Value + "," + y[1];
                            else omasa[y[0]] = y[1];
                        }
                        else omasa.Add(y[0], y[1]);
                    }

                    for (int i = 0; i < omasa.Count; i++)
                    {
                        string[] urunler = omasa.ElementAt(i).Value.Split(',');
                        Dictionary<string, int> temp = new Dictionary<string, int>();
                        for (int k = 0; k < urunler.Length; k++)
                        {
                            string[] gecici = urunler[k].Split('=');
                            if (urunler[k].Contains("="))
                            {
                                if (temp.Keys.Contains(gecici[1]))
                                {
                                    int b = Array.IndexOf(temp.Keys.ToArray(), gecici[1]);
                                    int adet = temp.ElementAt(b).Value + int.Parse(gecici[0].Replace("x", ""));
                                    temp[temp.ElementAt(b).Key] = adet;
                                }
                                else
                                {
                                    temp.Add(gecici[1], int.Parse(gecici[0].Replace("x", "")));
                                }
                            }
                            else
                            {
                                if (temp.Keys.Contains(urunler[k]))
                                {
                                    int b = Array.IndexOf(temp.Keys.ToArray(), urunler[k]);
                                    int adet = temp.ElementAt(b).Value + 1;
                                    temp[temp.ElementAt(b).Key] = adet;
                                }
                                else
                                {
                                    temp.Add(urunler[k], 1);
                                }
                            }
                        }
                        string temp2 = "";
                        for (int j = 0; j < temp.Count; j++)
                        {
                            if (temp2 != "")
                            {
                                if (temp.ElementAt(j).Value > 1)
                                    temp2 += "," + temp.ElementAt(j).Value + "x=" + temp.ElementAt(j).Key;
                                else temp2 += "," + temp.ElementAt(j).Key;
                            }
                            else temp2 = temp.ElementAt(j).Value + "x=" + temp.ElementAt(j).Key;
                        }
                        omasa[omasa.ElementAt(i).Key] = temp2;
                    }

                    icerik = "";
                    for (int i = 0; i < omasa.Count; i++)
                    {
                        if (icerik != "")
                            icerik += "&" + omasa.ElementAt(i).Key + "|" + omasa.ElementAt(i).Value;
                        else
                            icerik += omasa.ElementAt(i).Key + "|" + omasa.ElementAt(i).Value;
                    }
                    if (icerik != "")
                    {
                        DateTime zaman = Convert.ToDateTime(DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute);
                        bag.HashSet("Masalar", "Ortak Masa (" + isim + ")", zaman + ";" + zaman + ";;" + icerik);
                    }
                    else bag.HashSet("Masalar", "Ortak Masa (" + isim + ")", ";;;");

                    foreach (ListViewItem item in AnaPanel.SelectedItems)
                    {
                        if (!item.Text.Contains("Ortak Masa"))
                            bag.HashDelete("Masalar", item.Text);
                    }
                    veriGetir();
                }
                else MessageBox.Show((masalar.Count < 11 ? "Bu işlem için birden fazla masa seçmeniz gerekmektedir." : "10'dan fazla masayı birleştirmezsin."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch { }
            MasaSayaci.Enabled = true;
        }
    }
}
