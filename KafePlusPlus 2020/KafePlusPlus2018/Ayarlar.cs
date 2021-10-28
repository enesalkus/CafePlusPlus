using KafePlusPlus2020;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using StackExchange.Redis;
using System.Drawing.Printing;
using System.Net;

namespace KafePlusPlus2019
{
    public partial class Ayarlar : Form
    {
        int stage = 0;
        static readonly ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(Genel.conString);
        IDatabase bag = muxer.GetDatabase(Genel.dbID);
        public Ayarlar() {
            InitializeComponent(); this.Text += Genel.Prefix;
            GenelAyarlar.Visible = true;
            KullaniciAyarlari.Visible = false;
            MasaAyarlari.Visible = false;
            AdisyonAyarlari.Visible = false;
            GenelAyarlar.Dock = DockStyle.Fill;
            GenelAyarlar.BringToFront();
            if (masaUyariSuresi1.Items.Contains(Kontrol.uyariSuresiKontrol()))
            { masaUyariSuresi1.SelectedItem = Kontrol.uyariSuresiKontrol(); }
            else masaUyariSuresi1.SelectedIndex = 2;
            if (Kontrol.ekranKlavyesiKontrol() == true)
            {
                ekranKlavyesiCheck.Image = checkBox.Images[0]; ekranKlavyesiCheck.Tag = "On";
                ekranKlavyesiCheck1.Text = "Açık";
                ekPanel.Visible = true;
            }
            else if (Kontrol.ekranKlavyesiKontrol() == false)
            {
                ekranKlavyesiCheck.Image = checkBox.Images[1]; ekranKlavyesiCheck.Tag = "Off";
                ekranKlavyesiCheck1.Text = "Kapalı";
                surum.Location = new Point(surum.Location.X, surum.Location.Y + 50);
                surumBilgi.Location = new Point(surumBilgi.Location.X, surumBilgi.Location.Y + 50);
                ekPanel.Visible = false;
            }
            if (Kontrol.urunIkonlariKontrol() == true)
            {
                urunIkonlariCheck.Image = checkBox.Images[0]; urunIkonlariCheck.Tag = "On";
                urunIkonlariCheck1.Text = "Açık";
            }
            else if (Kontrol.urunIkonlariKontrol() == false)
            {
                urunIkonlariCheck.Image = checkBox.Images[1]; urunIkonlariCheck.Tag = "Off";
                urunIkonlariCheck1.Text = "Kapalı";
            }
            if (Kontrol.aracCubuguKontrol() == true)
            {
                aracCubuguCheck.Image = checkBox.Images[0]; aracCubuguCheck.Tag = "On";
                aracCubuguCheck1.Text = "Açık";
            }
            else if (Kontrol.aracCubuguKontrol() == false)
            {
                aracCubuguCheck.Image = checkBox.Images[1]; aracCubuguCheck.Tag = "Off";
                aracCubuguCheck1.Text = "Kapalı";
            }
            if (Kontrol.sifresizMasaKontrol() == true)
            {
                sifresizMasaCheck.Image = checkBox.Images[0]; sifresizMasaCheck.Tag = "On";
                sifresizMasaCheck1.Text = "Açık";
            }
            else if (Kontrol.sifresizMasaKontrol() == false)
            {
                sifresizMasaCheck.Image = checkBox.Images[1]; sifresizMasaCheck.Tag = "Off";
                sifresizMasaCheck1.Text = "Kapalı";
            }
            if (Kontrol.kafeIsimKontrol() == null)
            {
                kafeAdiCheck.Image = checkBox.Images[1]; kafeAdiCheck.Tag = "Off";
                kafeAdiCheck1.Text = "Kapalı"; kafeAdi.Enabled = false;

                Kontrol.kafeLogo(true);
                kafeLogoCheck.Image = checkBox.Images[0]; kafeLogoCheck.Tag = "On";
                kafeLogoCheck1.Text = "Açık"; kafeLogoYol.Enabled = true; logoSec.Enabled = true;
                logoSec.Visible = true; kafeLogoPrev1.Visible = true; kafeLogoPrev.Visible = true;
            }
            else if (Kontrol.kafeIsimKontrol() != null)
            {
                kafeAdiCheck.Image = checkBox.Images[0]; kafeAdiCheck.Tag = "On";
                kafeAdiCheck1.Text = "Açık"; kafeAdi.Enabled = true;

                Kontrol.kafeLogo(false);
                kafeLogoCheck.Image = checkBox.Images[1]; kafeLogoCheck.Tag = "Off";
                kafeLogoCheck1.Text = "Kapalı"; kafeLogoYol.Enabled = false; logoSec.Enabled = false;
                logoSec.Visible = false; kafeLogoPrev1.Visible = false; kafeLogoPrev.Visible = false;
            }
            if (Kontrol.masaBoyutKontrol() == "x64") x64.Checked = true;
            else if (Kontrol.masaBoyutKontrol() == "x72") x72.Checked = true;
            else if (Kontrol.masaBoyutKontrol() == "x80") x80.Checked = true;
            else if (Kontrol.masaBoyutKontrol() == "x90") x90.Checked = true;
            else if (Kontrol.masaBoyutKontrol() == "x100") x100.Checked = true;
            else if (Kontrol.masaBoyutKontrol() == "x120") x120.Checked = true;


            foreach (var item in bag.HashGetAll("Resimler"))
            {
                try
                {
                    var img = Image.FromStream(new MemoryStream(Convert.FromBase64String(item.Value)));
                    ResimListesi1.Images.Add(item.Name, img);
                }
                catch { }
            }
            //DirectoryInfo di = new DirectoryInfo(@"İkonlar\Kategoriler");
            //FileInfo[] rgFiles2 = di.GetFiles();
            //foreach (FileInfo fi in rgFiles2)
            //{
            //    if (fi.Extension == ".png")
            //    {
            //        ResimListesi1.Images.Add(fi.Name, Image.FromFile(@"İkonlar\\Kategoriler\\" + fi.Name));
            //    }
            //}
        }


        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Ayarlar_Load(object sender, EventArgs e)
        {
            surum.Text = "Sürümü : " + Genel.surum;
            if (Genel.surumBilgi == false)
            {
                surumBilgi.ForeColor = Color.FromArgb(249, 48, 65);
                surumBilgi.Text = "Güncelleme Gerekli";
            }
            else
            {
                surumBilgi.ForeColor = Color.SpringGreen;
                surumBilgi.Text = "Sürümünüz Güncel";
            }
            kafeAdi.Text = Kontrol.kafeIsimCek();
            kafeLogoYol.Text = Kontrol.kafeLogoYolCek();
            try { kafeLogoPrev.Image = Image.FromFile(Kontrol.kafeLogoYolCek()); } catch { }

        }
        
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            PictureBox pb = (PictureBox)sender;
            if (pb.Tag.ToString() == "Off")
            {
                pb.Image = checkBox.Images[0]; pb.Tag = "On";
                if (stage == 0)
                {
                    if (pb.Name.ToString().Contains("kafeAdi"))
                    {
                        kafeAdiCheck1.Text = "Açık";
                        kafeLogoCheck.Image = checkBox.Images[1];
                        kafeLogoCheck.Tag = "Off";
                        kafeLogoCheck1.Text = "Kapalı";
                        kafeAdi.Enabled = true;
                        kafeLogoYol.Enabled = false;
                        Kontrol.kafeIsim(true);
                        Kontrol.kafeLogo(false);
                        logoSec.Enabled = false;
                        logoSec.Visible = false;
                        kafeLogoPrev1.Visible = false;
                        kafeLogoPrev.Visible = false;
                    }
                    else if (pb.Name.ToString() == "ekranKlavyesiCheck")
                    {
                        ekranKlavyesiCheck1.Text = "Açık";
                        surum.Location = new Point(surum.Location.X, surum.Location.Y - 50);
                        surumBilgi.Location = new Point(surumBilgi.Location.X, surumBilgi.Location.Y - 50);
                        ekPanel.Visible = true;
                        Kontrol.ekranKlavyesi(true);
                    }
                    else if (pb.Name.ToString() == "urunIkonlariCheck")
                    {
                        urunIkonlariCheck1.Text = "Açık";
                        Kontrol.urunIkonlari(true);
                    }
                    else if (pb.Name.ToString() == "kafeLogoCheck")
                    {
                        kafeLogoCheck1.Text = "Açık";
                        kafeAdiCheck.Image = checkBox.Images[1];
                        kafeAdiCheck.Tag = "Off";
                        kafeAdiCheck1.Text = "Kapalı";
                        kafeAdi.Enabled = false;
                        kafeLogoYol.Enabled = true;
                        Kontrol.kafeIsim(false);
                        Kontrol.kafeLogo(true);
                        logoSec.Enabled = true;
                        logoSec.Visible = true;
                        kafeLogoPrev1.Visible = true;
                        kafeLogoPrev.Visible = true;
                    }
                    else if (pb.Name.ToString() == "aracCubuguCheck")
                    {
                        aracCubuguCheck1.Text = "Açık";
                        Kontrol.aracCubugu(true);
                    }
                    else if (pb.Name.ToString() == "sifresizMasaCheck")
                    {
                        sifresizMasaCheck1.Text = "Açık";
                        Kontrol.sifresizMasa(true);
                    }
                }
            }
            else if (pb.Tag.ToString() == "On")
            {
                pb.Image = checkBox.Images[1]; pb.Tag = "Off";
                if (stage == 0)
                {
                    if (pb.Name.ToString().Contains("kafeAdi"))
                    {
                        kafeAdiCheck1.Text = "Kapalı";
                        kafeLogoCheck.Image = checkBox.Images[0];
                        kafeLogoCheck.Tag = "On";
                        kafeLogoCheck1.Text = "Açık";
                        kafeAdi.Enabled = false;
                        kafeLogoYol.Enabled = true;
                        Kontrol.kafeIsim(false);
                        Kontrol.kafeLogo(true);
                        logoSec.Enabled = true;
                        logoSec.Visible = true;
                        kafeLogoPrev1.Visible = true;
                        kafeLogoPrev.Visible = true;
                    }
                    else if (pb.Name.ToString() == "ekranKlavyesiCheck")
                    {
                        ekranKlavyesiCheck1.Text = "Kapalı";
                        surum.Location = new Point(surum.Location.X, surum.Location.Y + 50);
                        surumBilgi.Location = new Point(surumBilgi.Location.X, surumBilgi.Location.Y + 50);
                        ekPanel.Visible = false;
                        Kontrol.ekranKlavyesi(false);
                    }
                    else if (pb.Name.ToString() == "urunIkonlariCheck")
                    {
                        urunIkonlariCheck1.Text = "Kapalı";
                        Kontrol.urunIkonlari(false);
                    }
                    else if (pb.Name.ToString() == "kafeLogoCheck")
                    {
                        kafeLogoCheck1.Text = "Kapalı";
                        kafeAdiCheck.Image = checkBox.Images[0];
                        kafeAdiCheck.Tag = "On";
                        kafeAdiCheck1.Text = "Açık";
                        kafeAdi.Enabled = true;
                        kafeLogoYol.Enabled = false;
                        Kontrol.kafeIsim(true);
                        Kontrol.kafeLogo(false);
                        logoSec.Enabled = false;
                        logoSec.Visible = false;
                        kafeLogoPrev1.Visible = false;
                        kafeLogoPrev.Visible = false;
                    }
                    else if (pb.Name.ToString() == "aracCubuguCheck")
                    {
                        aracCubuguCheck1.Text = "Kapalı";
                        Kontrol.aracCubugu(false);
                    }
                    else if (pb.Name.ToString() == "sifresizMasaCheck")
                    {
                        sifresizMasaCheck1.Text = "Kapalı";
                        Kontrol.sifresizMasa(false);
                    }
                }
            }
            pb.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void pictureBox2_MouseEnter(object sender, EventArgs e)
        {
            pictureBox2.BackColor = System.Drawing.ColorTranslator.FromHtml("#a31926");
        }

        private void pictureBox2_MouseLeave(object sender, EventArgs e)
        {
            pictureBox2.BackColor = System.Drawing.ColorTranslator.FromHtml("#1f1f1f");
        }

        private void genelButon_Click(object sender, EventArgs e)
        {
            panel1.Location = genelButon.Location;
            GenelAyarlar.Visible = true;
            KullaniciAyarlari.Visible = false;
            MasaAyarlari.Visible = false;
            AdisyonAyarlari.Visible = false;
            GenelAyarlar.Dock = DockStyle.Fill;
            GenelAyarlar.BringToFront();
            stage = 0;
        }
        void kullaniciListe()
        {
            dataGridView1.Rows.Clear();
            foreach (var item in bag.HashGetAll("Yonetim"))
            {
                var index = this.dataGridView1.Rows.Add();
                string[] veri = item.Value.ToString().Split(';');
                dataGridView1.Rows[index].Cells[0].Value = item.Name;
                dataGridView1.Rows[index].Cells[1].Value = veri[0];
                dataGridView1.Rows[index].Cells[2].Value = veri[1];
            }
            dataGridView1.Rows[0].Selected = false;
        }
        private void kullaniciButon_Click(object sender, EventArgs e)
        {
            panel1.Location = kullaniciButon.Location;
            KullaniciAyarlari.Visible = true;
            MasaAyarlari.Visible = false;
            AdisyonAyarlari.Visible = false;
            GenelAyarlar.Visible = false;
            KullaniciAyarlari.Dock = DockStyle.Fill;
            KullaniciAyarlari.BringToFront();
            stage = 1; kullaniciListe();
        }

        private void masaButon_Click(object sender, EventArgs e)
        {
            AnaMenu rsmlr = new AnaMenu();
            MasaAyarlari.Visible = true;
            AdisyonAyarlari.Visible = false;
            GenelAyarlar.Visible = false;
            KullaniciAyarlari.Visible = false;
            yeniMasaSayisi.Value = masaSaydir();
            ortakMasaLbl.Text = ortak.ToString()+"\nOrtak";
            doluMasaLbl.Text = dolu.ToString() + "\nDolu";
            bosMasaLbl.Text = bos.ToString() + "\nBoş";
            ortakMasa.Image = rsmlr.MasaResimler64.Images[1];
            doluMasa.Image = rsmlr.MasaResimler64.Images[1];
            bosMasa.Image = rsmlr.MasaResimler64.Images[0];
            panel1.Location = masaButon.Location;
            MasaAyarlari.Dock = DockStyle.Fill;
            MasaAyarlari.BringToFront();
            stage = 2;

            masaCihaz.Items.Clear();
            foreach (var item in bag.HashGetAll("Adisyonlar"))
            {
                masaCihaz.Items.Add(item.Name);
            }

            uFiyatLbl.Visible = false;
            uFiyatOrn.Visible = false;
            uFiyat.Visible = false;
            label7.Text = "Kategori İsmi :";
            label9.Text = "Kategori Iconu :";
            label10.Text = "Özelliğini değiştirmek istediğin kategoriyi seç;";
            groupBox1.Text = "Kategori";
            kIsim.Clear();
            kIcon.Image = null;
            uFiyat.Clear();
            listele("0");
        }

        private void ekranKlavyesiAc_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.Tag.ToString() == "Ac")
            {
                btn.Enabled = false;
                ekranKlavyesiKapat.Enabled = true;
                Process.Start("Ekran Klavyesi.exe");
            }
            else
            {
                btn.Enabled = false;
                ekranKlavyesiAc.Enabled = true;
                var processes = Process.GetProcessesByName("osk").ToArray();
                foreach (var proc in processes)
                {
                    proc.Kill();
                }
            }
        }

        private void kEkle_Sifre_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox pb = (PictureBox)sender;
            pb.BackColor = System.Drawing.ColorTranslator.FromHtml("#a31926");
        }

        private void kEkle_Sifre_MouseUp(object sender, MouseEventArgs e)
        {
            PictureBox pb = (PictureBox)sender;
            pb.BackColor = System.Drawing.ColorTranslator.FromHtml("#000");
            for (int i = 1; i < 5; i++)
            { if (pb.Tag.ToString() == i.ToString()) kEkle_Sifre5.Text += i.ToString(); }
            if (kEkle_Sifre5.TextLength > 4)
            {
                kEkle_Sifre5.Clear();
                for (int i = 1; i < 5; i++)
                { if (pb.Tag.ToString() == i.ToString()) kEkle_Sifre5.Text += i.ToString(); }
            }
        }

        private void kEkle_Kaydet_Click(object sender, EventArgs e)
        {
            if (kEkle_Ad1.Text != "" && kEkle_Soyad1.Text != "" && kEkle_Sifre5.TextLength > 3)
            {
                if (bag.HashGet("Yonetim", kEkle_Sifre5.Text).HasValue)
                {
                    MessageBox.Show("Bu şifre zaten farklı bir kullanıcı adına kayıtlı!", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    kEkle_Ad1.Focus();
                }
                else
                {
                    string yetki = "Personel";
                    if (kEkle_Yonetici.Checked == true) yetki = "Yönetici";
                    else if (kEkle_Sef.Checked == true) yetki = "Şef";
                    bag.HashSet("Yonetim", kEkle_Sifre5.Text, kEkle_Ad1.Text + " " + kEkle_Soyad1.Text + ";" + yetki);
                    MessageBox.Show("Kullanıcı kaydı başarı ile oluşturuldu!\nOluşturulan Şifre : " + kEkle_Sifre5.Text, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    kEkle_Ad1.Clear();
                    kEkle_Soyad1.Clear();
                    kEkle_Personel.Checked = true;
                    kEkle_Sifre5.Clear();
                    kEkle_Ad1.Focus();
                    kullaniciListe();
                }
            }
            else MessageBox.Show("Lütfen tüm alanları doldurunuz.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void logoSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog file = new OpenFileDialog();
            file.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            file.Filter = "Tüm Resimler|*.png;*.jpg;*.jpeg;*.gif;*.svg";
            file.Title = "Kafeniz için uygun bir logo seçiniz..";
            if (file.ShowDialog() == DialogResult.OK)
            {
                kafeLogoYol.Text = file.FileName;
                Kontrol.kafeLogoYolSec(file.FileName);
                kafeLogoPrev.Image = Image.FromFile(file.FileName);
            }
        }

        private void kafeAdi_TextChanged(object sender, EventArgs e)
        {
            Kontrol.kafeIsimSec(kafeAdi.Text);
        }

        private void boyut_CheckedChanged(object sender, EventArgs e)
        {
            if (x64.Checked == true) Kontrol.masaBoyut("x64");
            else if (x72.Checked == true) Kontrol.masaBoyut("x72");
            else if (x80.Checked == true) Kontrol.masaBoyut("x80");
            else if (x90.Checked == true) Kontrol.masaBoyut("x90");
            else if (x100.Checked == true) Kontrol.masaBoyut("x100");
            else if (x120.Checked == true) Kontrol.masaBoyut("x120");
        }

        private void masaUyariSuresi1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Kontrol.uyariSuresi(masaUyariSuresi1.SelectedItem.ToString());
        }

        int ortak = 0, dolu = 0, bos = 0;

        public int masaSaydir()
        {
            int masaSayisi = 0;
            dolu = 0; bos = 0; ortak = 0;
            foreach (var item in bag.HashGetAll("Masalar"))
            {
                if (!item.Name.ToString().Contains("Ortak"))
                {
                    masaSayisi++;
                    if (item.Value.ToString().Split(';')[3] != "") dolu++;
                    else bos++;
                }
                else
                {
                    string[] masa = item.Name.ToString().Split(',');
                    masaSayisi += masa.Length; ortak++;
                }
            }
            return masaSayisi;
        }

        private void masaEsitle_Click(object sender, EventArgs e)
        {
            DialogResult rd = MessageBox.Show("Tüm masalar yeniden oluşturulurken aktif durumda olan tüm masaların içeriği silinir.\n\nEşitleme işlemine devam etmek istediğinize emin misiniz?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rd == DialogResult.Yes)
            {
                bag.KeyDelete("Masalar");
                for (int i = 1; i <= yeniMasaSayisi.Value; i++)
                {
                    bag.HashSet("Masalar", "Masa " + i, ";;;");
                }
                masaSaydir();
                ortakMasaLbl.Text = ortak.ToString() + "\nOrtak";
                doluMasaLbl.Text = dolu.ToString() + "\nDolu";
                bosMasaLbl.Text = bos.ToString() + "\nBoş";
            }
        }

        private void masaEkle_Click(object sender, EventArgs e)
        {
            int anlik = masaSaydir();
            if (anlik < yeniMasaSayisi.Value)
            {
                for (int i = anlik+1; i <= yeniMasaSayisi.Value; i++)
                { bag.HashSet("Masalar", "Masa " + i, ";;;"); }
                masaSaydir();
                ortakMasaLbl.Text = ortak.ToString() + "\nOrtak";
                doluMasaLbl.Text = dolu.ToString() + "\nDolu";
                bosMasaLbl.Text = bos.ToString() + "\nBoş";
            }
            else MessageBox.Show("Eklenen masa sayısı, mevcut masa sayısından büyük olmalıdır!", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Ayarlar_FormClosed(object sender, FormClosedEventArgs e)
        {
            AnaMenu a = new AnaMenu(); a.Show();
        }

        private void ListMenu_Click(object sender, EventArgs e)
        {
            if (ListMenu.FocusedItem.Text != "Geri dön")
            {
                kIsim.Text = ListMenu.FocusedItem.Text;
                if (ListMenu.FocusedItem.ImageKey != "Hata.png")
                    kIcon.Image = ResimListesi1.Images[ListMenu.FocusedItem.ImageKey];
                else kIcon.Image = null;
                if (sayfa != "")
                {
                    RedisValue t = bag.HashGet("Urunler", ListMenu.FocusedItem.Text);
                    if (t.HasValue)
                    {
                        string fiyat = t.ToString().Split(';')[0];
                        secilenUrun = ListMenu.FocusedItem.Text;
                        Resimler.secilenResim = t.ToString().Split(';')[1];
                        if (fiyat != "") uFiyat.Text = fiyat;
                        masaCihaz.SelectedItem = t.ToString().Split(';')[2];
                    }
                }
                else {
                    RedisValue t = bag.HashGet("Kategoriler", ListMenu.FocusedItem.Text);
                    if (t.HasValue)
                    {
                        secilenUrun = ListMenu.FocusedItem.Text;
                        Resimler.secilenResim = t.ToString().Split(';')[0];
                        masaCihaz.SelectedItem = t.ToString().Split(';')[1];
                    }
                }
            }
        }

        string katIcon = "";
        string sayfa = "";
        string secilenUrun = "";

        private void iconEkle_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            ofd.Filter = "PNG Resim|*.png";
            ofd.Title = "Kategoriniz için bir görüntü seçiniz..";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                katIcon = ofd.FileName;
                kIcon.Image = Image.FromFile(ofd.FileName);
                //Resim id kontrolü ekle
                byte[] imageArray = System.IO.File.ReadAllBytes(katIcon);
                var img = Image.FromStream(new MemoryStream(imageArray));
                string imgName = (bag.HashLength("Resimler") + 1).ToString();
                bag.HashSet("Resimler", imgName, Convert.ToBase64String(imageArray));
                ResimListesi1.Images.Add(img);
                ResimListesi1.Images.SetKeyName(ResimListesi1.Images.Count - 1, imgName);
                Resimler.secilenResim = imgName;
            }
        }

        private void iconSec_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Resimler rsm = new Resimler(); rsm.ShowDialog();
            if (ResimListesi1.Images.ContainsKey(Resimler.secilenResim))
                kIcon.Image = ResimListesi1.Images[Resimler.secilenResim];
        }

        void listele(string value)
        {
            ListMenu.Items.Clear();
            if (value == "0")
            {
                foreach (var item in bag.HashGetAll("Kategoriler"))
                {
                    string veri = item.Value.ToString().Split(';')[0];
                    ListMenu.Items.Add(item.Name);
                    if (ResimListesi1.Images.ContainsKey(veri))
                        ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = veri;
                    else
                        ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = "Hata.png";
                }
                kIcon.Image = null;
                Resimler.secilenResim = "";
                sayfa = "";
            }
            else
            {
                ListMenu.Items.Add("Geri dön"); ListMenu.Items[0].ImageKey = "Geri.png"; ListMenu.Items[0].Font = new Font(ListMenu.Items[0].Font.Name, 11, FontStyle.Underline);
                foreach (var item in bag.HashGetAll("Urunler"))
                {
                    string veri = item.Value.ToString().Split(';')[1];
                    if (item.Value.ToString().Split(';')[3] == sayfa)
                    {
                        ListMenu.Items.Add(item.Name);
                        if (ResimListesi1.Images.ContainsKey(veri))
                            ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = veri;
                        else
                            ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = "Hata.png";
                    }
                }
                string imageName = bag.HashGet("Kategoriler", sayfa).ToString().Split(';')[0];
                Resimler.secilenResim = imageName;
                kIcon.Image = ResimListesi1.Images[imageName];
            }
            kIsim.Clear();
            uFiyat.Clear();
            if(masaCihaz.Items.Count > 0) masaCihaz.SelectedIndex = 0;
            secilenUrun = "";
        }

        private void kategoriEkle_Click(object sender, EventArgs e)
        {
            if (kIsim.Text != "" && masaCihaz.SelectedIndex > -1)
            {
                if (sayfa == "")
                {
                    if (!bag.HashGet("Kategoriler", kIsim.Text).HasValue)
                    {
                        if (Resimler.secilenResim != "")
                            bag.HashSet("Kategoriler", kIsim.Text, Resimler.secilenResim + ";" + masaCihaz.SelectedItem.ToString());
                        else bag.HashSet("Kategoriler", kIsim.Text, "0;" + masaCihaz.SelectedItem.ToString());
                        MessageBox.Show(kIsim.Text + " adlı kategori sisteminize başarıyla kaydedildi.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        listele("0");
                    }
                    else MessageBox.Show("Bu kategori adı kullanılıyor. Lütfen farklı bir ad deneyin.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    if (!bag.HashGet("Urunler", kIsim.Text).HasValue)
                    {
                        float fiyat = 0;
                        try { fiyat = float.Parse(uFiyat.Text); }
                        catch { MessageBox.Show("Fiyat biçimi hatalı girildiği için ürün fiyatı 0₺ olarak belirlendi.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                        if (Resimler.secilenResim != "")
                            bag.HashSet("Urunler", kIsim.Text, fiyat + ";" + Resimler.secilenResim + ";" + masaCihaz.SelectedItem.ToString() + ";" + sayfa);
                        else bag.HashSet("Urunler", kIsim.Text, fiyat + ";0;" + masaCihaz.SelectedItem.ToString() + ";" + sayfa);
                        MessageBox.Show(kIsim.Text + " isimli ürün sisteminize başarıyla kaydedildi.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        listele(sayfa);
                    }
                    else MessageBox.Show("Bu ürün adı kullanılıyor. Lütfen farklı bir ürün adı deneyin.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else MessageBox.Show("Lütfen tüm alanları doldurun.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void kategoriSil_Click(object sender, EventArgs e)
        {
            if (kIsim.Text != "")
            {
                if (sayfa == "")
                {
                    DialogResult dr = MessageBox.Show(kIsim.Text + " isimli kategoriyi silmek istediğine emin misin?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr == DialogResult.Yes)
                    {
                        if (bag.HashGet("Kategoriler", kIsim.Text).HasValue)
                        {
                            bag.HashDelete("Kategoriler", kIsim.Text);
                            foreach (var item in bag.HashGetAll("Urunler"))
                            {
                                string veri = item.Value.ToString().Split(';')[3];
                                if (veri == kIsim.Text) bag.HashDelete("Urunler", item.Name);
                            }
                        }
                        else MessageBox.Show(kIsim.Text + " isimli kategori bulunamadı.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        listele("0");
                    }
                }
                else
                {
                    DialogResult dr = MessageBox.Show(kIsim.Text + " isimli ürünü silmek istediğine emin misin?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr == DialogResult.Yes)
                    {
                        if (bag.HashGet("Urunler", kIsim.Text).HasValue)
                            bag.HashDelete("Urunler", kIsim.Text);
                        else MessageBox.Show(kIsim.Text + " isimli ürün bulunamadı.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        listele(sayfa);
                    }
                }
            }
            else MessageBox.Show("Lütfen silmek istediğiniz ürünü veya kategoriyi seçin.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void kategoriGuncelle_Click(object sender, EventArgs e)
        {
            if (kIsim.Text != "" && secilenUrun != "")
            {
                if (sayfa == "")
                {
                    string resim_id = Resimler.secilenResim;
                    if (Resimler.secilenResim == "") { resim_id = "0"; }
                    if (secilenUrun != kIsim.Text)
                    {
                        if (!bag.HashGet("Kategoriler", kIsim.Text).HasValue)
                        {
                            foreach (var item in bag.HashGetAll("Urunler"))
                            {
                                string urunKat = item.Value.ToString().Split(';')[3];
                                if (urunKat == secilenUrun)
                                    bag.HashSet("Urunler", item.Name, item.Value.ToString().Replace(urunKat, kIsim.Text));
                            }
                            bag.HashDelete("Kategoriler", secilenUrun);
                            bag.HashSet("Kategoriler", kIsim.Text, resim_id + ";" + masaCihaz.SelectedItem.ToString());
                            MessageBox.Show(secilenUrun + " isimli kategori " + kIsim.Text + " olarak başarıyla güncellendi.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            listele("0");
                        }
                        else MessageBox.Show("Lütfen farklı bir isim girin.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (bag.HashGet("Kategoriler", secilenUrun).HasValue)
                    {
                        bag.HashSet("Kategoriler", secilenUrun, resim_id + ";" + masaCihaz.SelectedItem.ToString());
                        MessageBox.Show(secilenUrun + " isimli kategori başarıyla güncellendi.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        listele("0");
                    }
                    else MessageBox.Show("Güncellenemek istediğiniz kategori bulunamıyor.\nLütfen tekrar deneyiniz.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    string resim_id = Resimler.secilenResim;
                    if (Resimler.secilenResim == "") { resim_id = "0"; }
                    if (secilenUrun != kIsim.Text)
                    {
                        if (!bag.HashGet("Urunler", kIsim.Text).HasValue)
                        {
                            float fiyat = 0;
                            try { fiyat = float.Parse(uFiyat.Text); }
                            catch { MessageBox.Show("Fiyat biçimi hatalı girildiği için ürün fiyatı 0₺ olarak belirlendi.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                            bag.HashDelete("Urunler", secilenUrun);
                            bag.HashSet("Urunler", kIsim.Text, fiyat + ";" + resim_id + ";" + masaCihaz.SelectedItem.ToString() + ";" + sayfa);
                            MessageBox.Show(secilenUrun + " isimli ürün " + kIsim.Text + " olarak başarıyla güncellendi.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            listele(sayfa);
                        }
                        else MessageBox.Show("Lütfen farklı bir isim girin.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (bag.HashGet("Urunler", secilenUrun).HasValue)
                    {
                        float fiyat = 0;
                        try { fiyat = float.Parse(uFiyat.Text); }
                        catch { MessageBox.Show("Fiyat biçimi hatalı girildiği için ürün fiyatı 0₺ olarak belirlendi.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                        bag.HashSet("Urunler", secilenUrun, fiyat + ";" + resim_id + ";" + masaCihaz.SelectedItem.ToString() + ";" + sayfa);
                        MessageBox.Show(secilenUrun + " isimli ürün başarıyla güncellendi.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        listele(sayfa);
                    }
                    else MessageBox.Show("Güncellenemek istediğiniz ürün bulunamıyor.\nLütfen tekrar deneyiniz.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }
            else MessageBox.Show("Lütfen güncellemek istediğiniz ürünü veya kategoriyi seçin.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ListMenu_DoubleClick(object sender, EventArgs e)
        {
            if (ListMenu.FocusedItem.Text != "Geri dön")
            {
                if (sayfa == "")
                {
                    sayfa = ListMenu.FocusedItem.Text;
                    listele(sayfa);
                    masaCihaz.Items.Clear();
                    masaCihaz.Items.Add("Varsayılan");
                    foreach (var item in bag.HashGetAll("Adisyonlar"))
                    {
                        masaCihaz.Items.Add(item.Name);
                    }
                    masaCihaz.SelectedIndex = 0;
                    uFiyatLbl.Visible = true;
                    uFiyatOrn.Visible = true;
                    uFiyat.Visible = true;
                    label7.Text = "Ürün İsmi :";
                    label9.Text = "Ürün Iconu :";
                    label10.Text = "Özelliğini değiştirmek istediğin ürünü seç;";
                    label11.Text = "Seçili Cihaz : ";
                    groupBox1.Text = "Ürün";
                    kIcon.Image = ResimListesi1.Images[Resimler.secilenResim];
                }
            }
            else
            {
                listele("0");
                masaCihaz.Items.Clear();
                foreach (var item in bag.HashGetAll("Adisyonlar"))
                {
                    masaCihaz.Items.Add(item.Name);
                }
                masaCihaz.SelectedIndex = 0;
                uFiyatLbl.Visible = false;
                uFiyatOrn.Visible = false;
                uFiyat.Visible = false;
                label7.Text = "Kategori İsmi :";
                label9.Text = "Kategori Iconu :";
                label10.Text = "Özelliğini değiştirmek istediğin kategoriyi seç;";
                label11.Text = "Varsayılan Cihaz : ";
                groupBox1.Text = "Kategori";
            }
        }
        
        private void uFiyat_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ',';
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedCells.Count > 0)
            {
                string secilen = dataGridView1.Rows[dataGridView1.SelectedRows[0].Index].Cells[0].Value.ToString();
                bag.HashDelete("Yonetim", secilen);
                MessageBox.Show(secilen + " numaralı kullanıcı başarıyla silinmiştir!", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                kullaniciListe();
            }
        }

        private void adisyonButton_Click(object sender, EventArgs e)
        {
            panel1.Location = adisyonButton.Location;
            AdisyonAyarlari.Visible = true;
            GenelAyarlar.Visible = false;
            KullaniciAyarlari.Visible = false;
            MasaAyarlari.Visible = false;
            AdisyonAyarlari.Dock = DockStyle.Fill;
            AdisyonAyarlari.BringToFront();
            stage = 3; adisyonListe();
            adisyonCihazlari.Items.Clear();
            foreach (string yazici in PrinterSettings.InstalledPrinters)
            {
                adisyonCihazlari.Items.Add(yazici);
            }
        }


        void adisyonListe()
        {
            dataGridView2.Rows.Clear();
            foreach (var item in bag.HashGetAll("Adisyonlar"))
            {
                var index = this.dataGridView2.Rows.Add();
                dataGridView2.Rows[index].Cells[0].Value = item.Name;
                dataGridView2.Rows[index].Cells[1].Value = item.Value;
            }
            if(dataGridView2.Rows.Count > 0) dataGridView2.Rows[0].Selected = false;
        }

        private void adisyonKaydet_Click(object sender, EventArgs e)
        {
            if (adisyonTanim.Text != "" && adisyonCihazlari.SelectedIndex > -1)
            {
                if (!bag.HashGet("Adisyonlar", adisyonTanim.Text).HasValue)
                {
                    bag.HashSet("Adisyonlar", adisyonTanim.Text, adisyonCihazlari.SelectedItem.ToString());
                    MessageBox.Show("Tanımlama işlemi başarıyla tamamlandı!", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    adisyonListe();
                    adisyonTanim.Clear();
                    adisyonCihazlari.SelectedIndex = -1;
                }
                else MessageBox.Show("Lütfen daha önce kaydetmediğiniz bir tanım giriniz.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else MessageBox.Show("Lütfen tüm alanları doldurun.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void adisyonSil_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedCells.Count > 0)
            {
                string secilen = dataGridView2.Rows[dataGridView2.SelectedRows[0].Index].Cells[0].Value.ToString();
                bag.HashDelete("Adisyonlar", secilen);
                MessageBox.Show(secilen + " isimli tanımlama başarıyla silinmiştir!", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                adisyonListe();
            }
        }

        private void urunTasi_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem ts = (ToolStripMenuItem)sender;
            string icerik = bag.HashGet("Urunler", ListMenu.FocusedItem.Text).ToString().Replace(sayfa, "");
            bag.HashSet("Urunler", ListMenu.FocusedItem.Text, icerik + ts.Name);
            MessageBox.Show(ListMenu.FocusedItem.Text + " isimli ürün " + ts.Name + " kategorisine taşındı.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            listele(sayfa);
        }

        private void sagTikMenu_Opening(object sender, CancelEventArgs e)
        {
            urunTasi.DropDownItems.Clear();
            if (ListMenu.SelectedIndices.Count > 0 && sayfa != "" && ListMenu.FocusedItem.Text != "Geri dön")
            {
                foreach (var item in bag.HashGetAll("Kategoriler"))
                {
                    string icon = item.Value.ToString().Split(';')[0];
                    ToolStripMenuItem ts = new ToolStripMenuItem();
                    ts.Name = item.Name;
                    ts.Text = item.Name;
                    if (ResimListesi1.Images.ContainsKey(icon)) ts.Image = ResimListesi1.Images[ResimListesi1.Images.IndexOfKey(icon)];
                    else ts.Image = ResimListesi1.Images[ResimListesi1.Images.IndexOfKey("Hata.png")];
                    ts.Click += urunTasi_Click;
                    urunTasi.DropDownItems.Add(ts);
                }
            }
            else e.Cancel = true;
        }

    }
}
