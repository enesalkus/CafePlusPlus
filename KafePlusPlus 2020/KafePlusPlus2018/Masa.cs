using StackExchange.Redis;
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

namespace KafePlusPlus2019
{
    public partial class Masa : Form
    {
        public Masa() { InitializeComponent(); this.Text += Genel.Prefix;
            if (Kontrol.ekranKlavyesiKontrol() == true)
            {
                ekranKlavyesiAc.Visible = true;
                ekranKlavyesiKapat.Visible = true;
            }
            else if (Kontrol.ekranKlavyesiKontrol() == false)
            {
                ekranKlavyesiAc.Visible = false;
                ekranKlavyesiKapat.Visible = false;
            }
            if (Kontrol.urunIkonlariKontrol() == true)
            {
                ListSepet.SmallImageList = ResimListesi2;
                ListSepet.LargeImageList = ResimListesi2;
                ListSiparis.SmallImageList = ResimListesi2;
                ListSiparis.LargeImageList = ResimListesi2;
                ListMenu.SmallImageList = ResimListesi1;
                ListMenu.LargeImageList = ResimListesi1;
            }
            else if (Kontrol.urunIkonlariKontrol() == false)
            {
                ListSepet.SmallImageList = null;
                ListSepet.LargeImageList = null;
                ListSiparis.SmallImageList = null;
                ListSiparis.LargeImageList = null;
                ListMenu.SmallImageList = null;
                ListMenu.LargeImageList = null;
            }

            //for (int i = 0; i < bag.ListLength("Resimler"); i++)
            //{
            //    try
            //    {
            //        var img = Image.FromStream(new MemoryStream(Convert.FromBase64String(bag.ListGetByIndex("Resimler", i).ToString().Split(';')[1])));
            //        ResimListesi1.Images.Add(bag.ListGetByIndex("Resimler", i).ToString().Split(';')[0], img);
            //        ResimListesi2.Images.Add(bag.ListGetByIndex("Resimler", i).ToString().Split(';')[0], img);
            //    } catch {}
            //}
            foreach (var item in bag.HashGetAll("Resimler"))
            {
                try
                {
                    var img = Image.FromStream(new MemoryStream(Convert.FromBase64String(item.Value)));
                    ResimListesi1.Images.Add(item.Name, img);
                    ResimListesi2.Images.Add(item.Name, img);
                }
                catch { }
            }
        }

        OleDbConnection conn = new OleDbConnection(Genel.Baglanti);
        OleDbCommand cmd = new OleDbCommand(); OleDbDataReader dr;
        ArrayList menuler = new ArrayList();

        void menuDoldur()
        {
            ListMenu.Items.Clear();

            //for (int i = 0; i < bag.ListLength("Kategoriler"); i++)
            //{
            //    string isim = bag.ListGetByIndex("Kategoriler", i).ToString().Split(';')[0];
            //    string icon = bag.ListGetByIndex("Kategoriler", i).ToString().Split(';')[2];
            //    ListMenu.Items.Add(isim);
            //    if (ResimListesi1.Images.ContainsKey(icon))
            //        ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = icon;
            //    else
            //        ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = "Hata.png";
            //}
            foreach (var item in bag.HashGetAll("Kategoriler"))
            {
                string icon = item.Value.ToString().Split(';')[0];
                ListMenu.Items.Add(item.Name);
                if (ResimListesi1.Images.ContainsKey(icon))
                    ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = icon;
                else
                    ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = "Hata.png";
            }
            /*
            conn.Open();
            cmd = new OleDbCommand("Select * From Kategoriler", conn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                ListMenu.Items.Add(dr["kategori"].ToString());
                if (ResimListesi1.Images.ContainsKey(dr["kategori"] + ".png"))
                    ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = dr["kategori"] + ".png";
                else
                    ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = "Hata.png";
            }
            conn.Close();*/
        }

        void sepetDoldur()
        {
            ArrayList f = new ArrayList();
            string[] veri = bag.HashGet("Masalar", Genel.MasaNo).ToString().Split(';');

            string dbicerik = veri[3];
            if (dbicerik != "" && dbicerik.Contains("|"))
            {
                f.Clear();
                string[] kullanicilar = dbicerik.Split('&');
                foreach (string items in kullanicilar)
                { f.Add(items); }
                ListSepet.Groups.Clear();
                for (int k = 0; k < f.Count; k++)
                {
                    string[] icerik = f[k].ToString().Split('|');
                    string[] liste = icerik[1].Split(',');
                    ListSepet.Groups.Add(new ListViewGroup(icerik[0], HorizontalAlignment.Left));

                    for (int i = 0; i < liste.Length; i++)
                    {
                        ArrayList urunler = new ArrayList();
                        foreach (var item in bag.HashGetAll("Urunler"))
                        {
                            urunler.Add(item.Name);
                        }
                        string[] isim = liste[i].Split('=');
                        string resim_id = null;
                        if (liste[i].Contains("="))
                        {
                            RedisValue rv = bag.HashGet("Urunler", isim[1]);
                            if (rv.HasValue)
                                resim_id = rv.ToString().Split(';')[1];
                        }
                        else
                        {
                            RedisValue rv = bag.HashGet("Urunler", isim[0]);
                            if (rv.HasValue)
                                resim_id = rv.ToString().Split(';')[1];
                        }

                        ListSepet.Items.Add(liste[i]);
                        if (ResimListesi2.Images.ContainsKey(resim_id))
                            ListSepet.Items[ListSepet.Items.Count - 1].ImageKey = resim_id;
                        else
                            ListSepet.Items[ListSepet.Items.Count - 1].ImageKey = "Hata.png";
                        ListSepet.Items[ListSepet.Items.Count - 1].EnsureVisible();
                        ListSepet.Items[ListSepet.Items.Count - 1].Group = ListSepet.Groups[k];
                    }
                }
            }
            else
            {
                ListSepet.Clear();
            }

        }
        protected static string GetBase64StringForImage(string imgPath)
        {
            byte[] imageBytes = System.IO.File.ReadAllBytes(imgPath);
            string base64String = Convert.ToBase64String(imageBytes);
            return base64String;
        }

        static readonly ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(Genel.conString);
        IDatabase bag = muxer.GetDatabase(Genel.dbID);
        private void Masa_Load(object sender, EventArgs e)
        {
            //try { 
            hgLabel.Text = "Hoş Geldin, " + AnaMenu.kul_isim + "!";
                panel1.Location = new Point(0, 0); panel1.Dock = DockStyle.Fill; panel1.Visible = true;
                /*try
                {
                    DirectoryInfo di = new DirectoryInfo(@"İkonlar\Ürünler");
                    FileInfo[] rgFiles = di.GetFiles();
                    foreach (FileInfo fi in rgFiles)
                    {
                        if (fi.Extension == ".png")
                        {
                            ResimListesi1.Images.Add(fi.Name, Image.FromFile(@"İkonlar\\Ürünler\\" + fi.Name));
                            ResimListesi2.Images.Add(fi.Name, Image.FromFile(@"İkonlar\\Ürünler\\" + fi.Name));
                        }
                    }

                    di = new DirectoryInfo(@"İkonlar\Kategoriler");
                    FileInfo[] rgFiles2 = di.GetFiles();
                    foreach (FileInfo fi in rgFiles2)
                    {
                        if (fi.Extension == ".png")
                        {
                            ResimListesi1.Images.Add(fi.Name, Image.FromFile(@"İkonlar\\Kategoriler\\" + fi.Name));
                            ResimListesi2.Images.Add(fi.Name, Image.FromFile(@"İkonlar\\Kategoriler\\" + fi.Name));
                        }
                    }
                }
                catch { MessageBox.Show("Ürün resimleri yüklenemedi!", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Error); }
                */
                menuDoldur(); sepetDoldur();

                //for (int i = 0; i < bag.ListLength("Kategoriler"); i++)
                //{
                //    string[] veri = bag.ListGetByIndex("Kategoriler", i).ToString().Split(';');
                //    string[] menu = veri[1].Split(',');
                //    for (int j = 0; j < menu.Length; j++)
                //    {
                //        if (menu[j] != "") menuler.Add(menu[j].Split('-')[0]);
                //    }
                //}
                foreach (var item in bag.HashGetAll("Urunler"))
                {
                    menuler.Add(item.Name);
                }
                /*conn.Open(); cmd = new OleDbCommand("Select * From Kategoriler", conn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    string[] liste = dr["menu"].ToString().Split(',');
                    for (int item = 0; item < liste.Length; item++)
                    {
                        menuler.Add(liste[item]);
                    }
                }
                conn.Close();*/
            //} catch { MessageBox.Show("Masa açılırken bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 300", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void ListMenu_DoubleClick(object sender, EventArgs e)
        {
            //try {
            if (ListMenu.SelectedIndices.Count > 0)
            {
                if (ListMenu.FocusedItem.Text != "Geri dön")
                {
                    if (KategoriMenusu.Text == "Sayfa 1")
                    {
                        //for (int i = 0; i < bag.ListLength("Kategoriler"); i++)
                        //{
                        //    string[] veri = bag.ListGetByIndex("Kategoriler", i).ToString().Split(';');
                        //    if (veri[0] == ListMenu.FocusedItem.Text)
                        //    {
                        //        string[] liste = veri[1].Split(',');
                        //        ListMenu.Items.Clear(); ListMenu.Items.Add("Geri dön"); ListMenu.Items[0].ImageKey = "Geri.png"; ListMenu.Items[0].Font = new Font(ListMenu.Items[0].Font.Name, 11, FontStyle.Underline); KategoriMenusu.Text = "Sayfa 2";
                        //        for (int j = 0; j < liste.Length; j++)
                        //        {
                        //            if (liste[j] != "" && liste[j].Contains('-'))
                        //            {
                        //                ListMenu.Items.Add(liste[j].Split('-')[0]);
                        //                if (ResimListesi1.Images.ContainsKey(liste[j].Split('-')[1]))
                        //                    ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = liste[j].Split('-')[1];
                        //                else
                        //                    ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = "Hata.png";
                        //            }
                        //        }
                        //        break;
                        //    }
                        //}
                        string kategori = ListMenu.FocusedItem.Text;
                        ListMenu.Items.Clear(); ListMenu.Items.Add("Geri dön"); ListMenu.Items[0].ImageKey = "Geri.png"; ListMenu.Items[0].Font = new Font(ListMenu.Items[0].Font.Name, 11, FontStyle.Underline); KategoriMenusu.Text = "Sayfa 2";
                        foreach (var item in bag.HashGetAll("Urunler"))
                        {
                            string[] veri = item.Value.ToString().Split(';');
                            if (veri[3] == kategori)
                            {
                                ListMenu.Items.Add(item.Name);
                                if (ResimListesi1.Images.ContainsKey(veri[1]))
                                    ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = veri[1];
                                else
                                    ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = "Hata.png";
                            }
                        }
                    }
                    else
                    {

                        string resim_id = null;
                        //for (int i = 0; i < bag.ListLength("Kategoriler"); i++)
                        //{
                        //    string[] veri = bag.ListGetByIndex("Kategoriler", i).ToString().Split(';');
                        //    string[] urunler = veri[1].Split(',');
                        //    foreach (var item in urunler)
                        //    {
                        //        if (item != "" && item.ToString().Split('-')[0] == ListMenu.FocusedItem.Text)
                        //        {
                        //            resim_id = item.ToString().Split('-')[1];
                        //        }
                        //    }
                        //}
                        RedisValue rv = bag.HashGet("Urunler", ListMenu.FocusedItem.Text);
                        if (rv.HasValue)
                            resim_id = rv.ToString().Split(';')[1];
                        if (AdetKutusu.Text != "" && AdetKutusu.Text != "1 Adet")
                        {
                            int adet = int.Parse(AdetKutusu.Text.Replace(" Adet", ""));

                            bool itemvarmi = false;
                            for (int i = 0; i < ListSiparis.Items.Count; i++)
                            {
                                string[] item = ListSiparis.Items[i].Text.Split('=');
                                if (item[0] == ListSiparis.Items[i].Text)
                                {
                                    if (ListMenu.FocusedItem.Text == item[0])
                                    { itemvarmi = true; ListSiparis.Items[i].Text = (adet + 1) + "x=" + ListSiparis.Items[i].Text; }
                                }
                                else
                                {
                                    if (ListMenu.FocusedItem.Text == item[1])
                                    {
                                        itemvarmi = true; int sayi = int.Parse(item[0].Replace("x", ""));
                                        sayi = sayi + adet; ListSiparis.Items[i].Text = sayi + "x=" + item[1];
                                    }
                                }
                            }

                            if (itemvarmi == false)
                            {
                                ListSiparis.Items.Add(adet + "x=" + ListMenu.FocusedItem.Text);
                                if (ResimListesi2.Images.ContainsKey(resim_id))
                                    ListSiparis.Items[ListSiparis.Items.Count - 1].ImageKey = resim_id;
                                else
                                    ListSiparis.Items[ListSiparis.Items.Count - 1].ImageKey = "Hata.png";
                                ListSiparis.Items[ListSiparis.Items.Count - 1].EnsureVisible();
                            }
                            AdetKutusu.Clear();
                        }
                        else
                        {
                            bool itemvarmi = false;
                            for (int i = 0; i < ListSiparis.Items.Count; i++)
                            {
                                string[] item = ListSiparis.Items[i].Text.Split('=');
                                if (item[0] == ListSiparis.Items[i].Text)
                                {
                                    if (ListMenu.FocusedItem.Text == item[0])
                                    { itemvarmi = true; ListSiparis.Items[i].Text = "2x=" + ListSiparis.Items[i].Text; }
                                }
                                else
                                {
                                    if (ListMenu.FocusedItem.Text == item[1])
                                    {
                                        itemvarmi = true; int sayi = int.Parse(item[0].Replace("x", ""));
                                        sayi++; ListSiparis.Items[i].Text = sayi + "x=" + item[1];
                                    }
                                }
                            }
                            if (itemvarmi == false)
                            {
                                ListSiparis.Items.Add(ListMenu.FocusedItem.Text);
                                if (ResimListesi1.Images.ContainsKey(resim_id))
                                    ListSiparis.Items[ListSiparis.Items.Count - 1].ImageKey = resim_id;
                                else
                                    ListSiparis.Items[ListSiparis.Items.Count - 1].ImageKey = "Hata.png";
                                ListSiparis.Items[ListSiparis.Items.Count - 1].EnsureVisible();
                            }
                        }
                    }
                }
                else { menuDoldur(); KategoriMenusu.Text = "Sayfa 1"; }
            }
            //} catch { MessageBox.Show("Ürün seçilirken bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 301", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void SiparisIptalEt_Click(object sender, EventArgs e)
        {
            try {
                if (ListSiparis.Items.Count > 0)
                {
                    ListSiparis.Items.Clear(); if (KategoriMenusu.Text != "Arama Ekranı") { menuDoldur(); KategoriMenusu.Text = "Sayfa 1"; }
                }
            } catch { MessageBox.Show("Sipariş iptal edilirken bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 302", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void GeriAl_Click(object sender, EventArgs e)
        {
            try {
                if (ListSiparis.Items.Count > 0)
                {
                    string[] item = ListSiparis.Items[ListSiparis.Items.Count - 1].Text.Split(';');
                    if (item[0] == ListSiparis.Items[ListSiparis.Items.Count - 1].Text)
                    {
                        ListSiparis.Items[ListSiparis.Items.Count - 1].Remove();
                    }
                    else
                    {
                        int sayi = int.Parse(item[0].Replace("x", "")); sayi--;
                        if (sayi >= 2)
                        {
                            ListSiparis.Items[ListSiparis.Items.Count - 1].Text = sayi + "x;" + item[1];
                        }
                        else
                        {
                            ListSiparis.Items[ListSiparis.Items.Count - 1].Text = item[1];
                        }
                    }
                    if (ListSiparis.Items.Count > 1) ListSiparis.Items[ListSiparis.Items.Count - 1].EnsureVisible();
                }
            } catch { MessageBox.Show("Eklenen ürün geri alınırken bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 303", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void MasadanCik_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SiparisiGonder_Click(object sender, EventArgs e)
        {
            try
            {
                string nick = AnaMenu.kul_isim;
                if (ListSiparis.Items.Count > 0)
                {
                    string icerik = ""; bool ilk = false;

                    string[] veri = bag.HashGet("Masalar", Genel.MasaNo).ToString().Split(';');
                    icerik = veri[3];
                    if (veri[0] == "") ilk = true;

                    bool varmi = false;
                    if (icerik != "")
                    {
                        string[] ayir = icerik.Split('&');
                        for (int i = 0; i < ayir.Length; i++)
                        {
                            string[] ayir2 = ayir[i].Split('|');
                            if (ayir2[0].ToString() == nick)
                            {
                                varmi = true;
                                string[] urunAyir = ayir2[1].Split(',');
                                string olmayanlar = "";
                                for (int j = 0; j < ListSiparis.Items.Count; j++)
                                {
                                    bool icerikVarmi = false;
                                    for (int k = 0; k < urunAyir.Length; k++)
                                    {
                                        string[] siparisUrunu = ListSiparis.Items[j].Text.Split('=');
                                        string[] listeUrunu = urunAyir[k].Split('=');

                                        if (ListSiparis.Items[j].Text.Contains('='))
                                        {
                                            if (urunAyir[k].Contains('='))
                                            {
                                                if (siparisUrunu[1] == listeUrunu[1])
                                                {
                                                    int adet = int.Parse(siparisUrunu[0].Replace("x", "")) + int.Parse(listeUrunu[0].Replace("x", ""));
                                                    urunAyir[k] = adet + "x=" + siparisUrunu[1];
                                                    icerikVarmi = true;
                                                }
                                            }
                                            else
                                            {
                                                if (siparisUrunu[1] == urunAyir[k])
                                                {
                                                    int adet = int.Parse(siparisUrunu[0].Replace("x", "")) + 1;
                                                    urunAyir[k] = adet + "x=" + siparisUrunu[1];
                                                    icerikVarmi = true;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (urunAyir[k].Contains('='))
                                            {
                                                if (ListSiparis.Items[j].Text == listeUrunu[1])
                                                {
                                                    int adet = 1 + int.Parse(listeUrunu[0].Replace("x", ""));
                                                    urunAyir[k] = adet + "x=" + ListSiparis.Items[j].Text;
                                                    icerikVarmi = true;
                                                }
                                            }
                                            else
                                            {
                                                if (ListSiparis.Items[j].Text == urunAyir[k])
                                                {
                                                    int adet = 2;
                                                    urunAyir[k] = adet + "x=" + ListSiparis.Items[j].Text;
                                                    icerikVarmi = true;
                                                }
                                            }
                                        }
                                        
                                    }
                                    if (icerikVarmi == false)
                                    {
                                        if (olmayanlar != "") olmayanlar += "," + ListSiparis.Items[j].Text;
                                        else olmayanlar = ListSiparis.Items[j].Text;
                                    }
                                }
                                ayir2[1] = "";
                                for (int k = 0; k < urunAyir.Length; k++)
                                {
                                    if (ayir2[1] != "") ayir2[1] += "," + urunAyir[k];
                                    else ayir2[1] = urunAyir[k];
                                }
                                if (olmayanlar != "")
                                    ayir[i] = ayir2[0] + "|" + ayir2[1] + "," + olmayanlar;
                                else ayir[i] = ayir2[0] + "|" + ayir2[1];
                                break;
                            }
                        }
                        if (varmi == false)
                        {
                            icerik += "&" + nick + "|";
                            for (int j = 0; j < ListSiparis.Items.Count; j++)
                            {
                                if (j != 0) icerik += "," + ListSiparis.Items[j].Text;
                                else icerik += ListSiparis.Items[j].Text;
                            }
                        }
                        else
                        {
                            icerik = "";
                            for (int i = 0; i < ayir.Length; i++)
                            {
                                if (icerik != "") icerik += "&" + ayir[i];
                                else icerik = ayir[i];
                            }
                        }
                    }
                    else
                    {
                        string yicerik = "";
                        for (int j = 0; j < ListSiparis.Items.Count; j++)
                        {
                            if (yicerik != "") yicerik = yicerik + "," + ListSiparis.Items[j].Text;
                            else yicerik = ListSiparis.Items[j].Text;
                        }
                        icerik = nick + "|" + yicerik;
                    }


                    DateTime zaman = Convert.ToDateTime(DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute);
                    string[] veris = bag.HashGet("Masalar", Genel.MasaNo).ToString().Split(';');
                    if (ilk == true)
                        bag.HashSet("Masalar", Genel.MasaNo, zaman.ToString() + ";" + zaman.ToString() + ";" + veris[2] + ";" + icerik);
                    else if (ilk == false)
                        bag.HashSet("Masalar", Genel.MasaNo, bag.HashGet("Masalar", Genel.MasaNo).ToString().Split(';')[0] + ";" + zaman.ToString() + ";" + veris[2] + ";" + icerik);
                    


                    ListSiparis.Items.Clear();
                    if (KategoriMenusu.Text != "Arama Ekranı") { menuDoldur(); KategoriMenusu.Text = "Sayfa 1"; }
                    if (adisyonBilgi.Checked == true)
                    {
                        string not = adisyonNot.Text;
                        //Adisyon ile fiş gönder..
                        adisyonNot.Clear();
                    }
                    sepetDoldur();
                }
            }
            catch { MessageBox.Show("Sipariş gönderilirken bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 307", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void Adet_MouseUp(object sender, MouseEventArgs e)
        {
            try {
                PictureBox p = (PictureBox)sender;
                if (p.Tag.ToString() == "1") p.Image = Numaralar.Images[0];
                else if (p.Tag.ToString() == "2") p.Image = Numaralar.Images[2];
                else if (p.Tag.ToString() == "3") p.Image = Numaralar.Images[4];
                else if (p.Tag.ToString() == "4") p.Image = Numaralar.Images[6];
                else if (p.Tag.ToString() == "5") p.Image = Numaralar.Images[8];
                else if (p.Tag.ToString() == "6") p.Image = Numaralar.Images[10];
                else if (p.Tag.ToString() == "7") p.Image = Numaralar.Images[12];
                else if (p.Tag.ToString() == "8") p.Image = Numaralar.Images[14];
                else if (p.Tag.ToString() == "9") p.Image = Numaralar.Images[16];
                else if (p.Tag.ToString() == "0") p.Image = Numaralar.Images[18];
                else if (p.Tag.ToString() == "x") p.Image = Numaralar.Images[20];
                p.SizeMode = PictureBoxSizeMode.Zoom;
            } catch { MessageBox.Show("Butonlar üzerinde bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 304", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void Adet_MouseDown(object sender, MouseEventArgs e)
        {
            try {
                PictureBox p = (PictureBox)sender;
                if (p.Tag.ToString() == "1") p.Image = Numaralar.Images[1];
                else if (p.Tag.ToString() == "2") p.Image = Numaralar.Images[3];
                else if (p.Tag.ToString() == "3") p.Image = Numaralar.Images[5];
                else if (p.Tag.ToString() == "4") p.Image = Numaralar.Images[7];
                else if (p.Tag.ToString() == "5") p.Image = Numaralar.Images[9];
                else if (p.Tag.ToString() == "6") p.Image = Numaralar.Images[11];
                else if (p.Tag.ToString() == "7") p.Image = Numaralar.Images[13];
                else if (p.Tag.ToString() == "8") p.Image = Numaralar.Images[15];
                else if (p.Tag.ToString() == "9") p.Image = Numaralar.Images[17];
                else if (p.Tag.ToString() == "0") p.Image = Numaralar.Images[19];
                else if (p.Tag.ToString() == "x") p.Image = Numaralar.Images[21];
                p.SizeMode = PictureBoxSizeMode.Zoom;
            } catch { MessageBox.Show("Butonlar üzerinde bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 305", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void Adet_Click(object sender, EventArgs e)
        {
            try {
                PictureBox p = (PictureBox)sender;
                if (p.Tag.ToString() != "x")
                {
                    if (AdetKutusu.Text != "")
                    {
                        int sayi = int.Parse(AdetKutusu.Text.Replace(" Adet", ""));
                        if (!(sayi <= 1))
                        {
                            if (p.Tag.ToString() != "0")
                                AdetKutusu.Text = p.Tag.ToString() + " Adet";
                        }
                        else if (sayi == 1)
                        {
                            AdetKutusu.Text = "1" + p.Tag.ToString() + " Adet";
                        }
                    }
                    else
                    {
                        if (p.Tag.ToString() != "0")
                            AdetKutusu.Text = p.Tag.ToString() + " Adet";
                    }
                }
                else AdetKutusu.Clear();
            } catch { MessageBox.Show("Adet sayısı girişinde bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 306", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void AramaKutusu_TextChanged(object sender, EventArgs e)
        {
            try {
                if (AramaKutusu.Text != "")
                {
                    ListMenu.Items.Clear(); KategoriMenusu.Text = "Arama Ekranı";
                    string aranan = AramaKutusu.Text.Trim().ToLower();
                    if (aranan != "")
                    {
                        for (int i = 0; i < menuler.Count; i++)
                        {
                            string kelime = menuler[i].ToString().ToLower(); int sonuc = kelime.IndexOf(aranan);
                            if (sonuc != -1)
                            {
                                string resim_id = null;
                                foreach (var item in bag.HashGetAll("Urunler"))
                                {
                                    if (item.Name == menuler[i].ToString())
                                    {
                                        resim_id = item.Value.ToString().Split(';')[1];
                                    }
                                }
                                ListMenu.Items.Add(menuler[i].ToString());
                                if (ResimListesi1.Images.ContainsKey(resim_id))
                                    ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = resim_id;
                                else
                                    ListMenu.Items[ListMenu.Items.Count - 1].ImageKey = "Hata.png";
                            }
                        }
                    }
                    else ListMenu.Items.Clear();
                }
                else
                {
                    menuDoldur(); KategoriMenusu.Text = "Sayfa 1";
                }
            } catch { MessageBox.Show("Arama yaparken bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 308", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        ArrayList h = new ArrayList();
        ArrayList h2 = new ArrayList();
        string h3 = "";
        Dictionary<string, int> listeler = new Dictionary<string, int>();
        void listDoldur()
        {
            ListSiparis2.Items.Clear();

            string[] veri = bag.HashGet("Masalar", Genel.MasaNo).ToString().Split(';');
            string dbicerik = veri[3];
            if (dbicerik != "" && dbicerik.Contains("|"))
            {
                h.Clear();
                string[] kullanicilar = dbicerik.Split('&');
                foreach (string item in kullanicilar)
                { h.Add(item); }
                for (int i = 0; i < h.Count; i++)
                {
                    string[] ic = h[i].ToString().Split('|');
                    h2.Add(ic[1]);
                }
                for (int i = 0; i < h2.Count; i++)
                {
                    if (h3 != "") h3 += "," + h2[i];
                    else h3 = h2[i].ToString();
                }
                string[] urunler = h3.Split(',');
                for (int i = 0; i < urunler.Length; i++)
                {
                    string[] urun = urunler[i].Split('=');
                    if (urunler[i].Contains('='))
                    {
                        int adet = int.Parse(urun[0].Replace("x", ""));
                        int b = Array.IndexOf(listeler.Keys.ToArray(), urun[1]);
                        if (listeler.Keys.Contains(urun[1]))
                            listeler[urun[1]] = listeler.ElementAt(b).Value + adet;
                        else listeler.Add(urun[1], adet);
                    }
                    else
                    {
                        int b = Array.IndexOf(listeler.Keys.ToArray(), urunler[i]);
                        if (listeler.Keys.Contains(urunler[i]))
                            listeler[urunler[i]] = listeler.ElementAt(b).Value + 1;
                        else listeler.Add(urunler[i], 1);
                    }
                }
            }
        }

        float toplam = 0;
        private void HesabiOde_Click(object sender, EventArgs e)
        {
            //try {
                if (ListSepet.Items.Count > 0)
                {
                    panel1.Dock = DockStyle.None; panel1.Visible = false;
                    this.Size = new Size(576, 328); this.CenterToScreen();
                    panel2.Location = new Point(0, 0); panel2.Dock = DockStyle.Fill; panel2.Visible = true;
                    
                    listDoldur();
                    for (int i = 0; i < listeler.Count; i++)
                    {
                        float tFiyat = 0;
                    foreach (var item in bag.HashGetAll("Urunler"))
                    {
                        if (listeler.ElementAt(i).Key == item.Name)
                        {
                            if (item.Value.ToString().Split(';')[0] != "")
                                tFiyat = float.Parse(item.Value.ToString().Split(';')[0]) * listeler.ElementAt(i).Value;
                            break;
                        }
                    }
                        toplam += tFiyat;
                        ListSiparis2.Items.Add(listeler.ElementAt(i).Key + " (" + listeler.ElementAt(i).Value + " Adet) : " + tFiyat + "TL");
                    }
                    
                    if (Genel.MasaNo.Contains("Ortak Masa"))
                        HesapTutarı.Text = "Ortak Masa - Hesap Tutarı: " + toplam + "TL";
                    else HesapTutarı.Text = Genel.MasaNo + " - Hesap Tutarı: " + toplam + "TL";
                    Toplam.Text = toplam + "TL";
                }
            //} catch { MessageBox.Show("Hesap ödeme butonunda bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 310", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        string urunler, acilis;
        // Buraya bak
        private void OdemeYap_Click(object sender, EventArgs e)
        {
            //try {
            string[] veri = bag.HashGet("Masalar", Genel.MasaNo).ToString().Split(';');
            urunler = veri[3]; acilis = veri[0];
            /*conn.Open();
                cmd = new OleDbCommand("Select * From Masalar where MasaNo='" + Genel.MasaNo + "'", conn);
                dr = cmd.ExecuteReader();
            if (dr.Read()) { urunler = dr["Icerik"].ToString(); acilis = dr["AcilisZamani"].ToString(); }
                conn.Close();*/

            DateTime simdi = DateTime.Now;
            DateTime acls = Convert.ToDateTime(acilis);
            string zaman = (simdi - acls).Hours + ":" + (simdi - acls).Minutes + ":" + (simdi - acls).Seconds;

            string odeme = "0";
            if (KartIleOdeme.Checked == true) odeme = "1";
            string kayit = Genel.MasaNo + ";" + urunler + ";" + Genel.AdSoyad + ";" + AnaMenu.kul_id + ";" + toplam + ";" + zaman + ";" + DateTime.Now + ";" + odeme + ";";
            
            bag.ListInsertAfter("Rapor", bag.ListGetByIndex("Rapor", bag.ListLength("Rapor")-1), kayit);
            
            /*conn.Open();
                cmd = new OleDbCommand("Insert Into Rapor(MasaNo,Icerik,Kapatan,KapatanID,Kazanc,Oturum,Tarih) values(" +
                    "'"+Genel.MasaNo+"','"+ urunler + "', '" + Genel.AdSoyad + "', '" + AnaMenu.kul_id + "', '"+ toplam +"', '" + zaman + "', '" + DateTime.Now + "')", conn);
                cmd.ExecuteNonQuery();
                conn.Close();*/

                if (Genel.MasaNo.Contains("Ortak Masa"))
                {
                    conn.Open();
                    cmd = new OleDbCommand("Delete From Masalar where MasaNo='" + Genel.MasaNo + "'", conn);
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    string masa = Genel.MasaNo.Replace("Ortak Masa (", "");
                    masa = masa.Replace(")", "");
                    string[] masalar = masa.Split(',');
                    for (int i = 0; i < masalar.Length; i++)
                    {
                        masalar[i] = "Masa " + masalar[i];
                    }

                    conn.Open();
                    for (int i = 0; i <= masalar.Length - 1; i++)
                    {
                        cmd = new OleDbCommand("Insert Into Masalar(MasaNo,Icerik,AcilisZamani,SonSiparis) values('" + masalar[i] + "', NULL, NULL, NULL)", conn);
                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }
                else
                {
                    bag.HashSet("Masalar", Genel.MasaNo, ";;;");
                    /*conn.Open(); cmd = new OleDbCommand("Update Masalar set Icerik=NULL, AcilisZamani=NULL, SonSiparis=NULL where MasaNo='" + Genel.MasaNo + "'", conn);
                    cmd.ExecuteNonQuery(); conn.Close();*/
                }
                MessageBox.Show("Hesap ödendi ve masa kapatıldı!", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Information); this.Close();
                //Adisyona fiş gönderilicek..
            //} catch { MessageBox.Show("Ödeme yapılırken bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 311", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }
        
        private void ekranKlavyesi_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.Tag.ToString() == "Ac")
            {
                btn.Enabled = false;
                ekranKlavyesiKapat.Enabled = true;
                Process.Start("Ekran Klavyesi.exe"); AramaKutusu.Focus();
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

        private void Temizle_Click(object sender, EventArgs e)
        {
            AramaKutusu.Clear(); AramaKutusu.Focus();
        }
        ArrayList liste = new ArrayList();
        private void sepettenKaldir_Click(object sender, EventArgs e)
        {
            if (ListSepet.SelectedIndices.Count > 0)
            {
                string seciligrup = ListSepet.SelectedItems[0].Group.Header.ToString();
                int secim = ListSepet.SelectedItems[0].Index;
                liste.Clear();
                    string[] eski = bag.HashGet("Masalar", Genel.MasaNo).ToString().Split(';');
                    string[] icerik = eski[3].Split('&');

                    for (int i = 0; i < icerik.Length; i++)
                    {
                        if (icerik[i].Contains(seciligrup))
                        {
                            string[] urunlers = icerik[i].Split('|');
                            string[] urunliste = urunlers[1].Split(',');
                            foreach (string a in urunliste) { liste.Add(a); }

                            string[] urun = ListSepet.Items[ListSepet.SelectedItems[0].Index].Text.Split(';');
                            if (urun[0] == ListSepet.Items[ListSepet.SelectedItems[0].Index].Text)
                                liste.Remove(ListSepet.Items[ListSepet.SelectedItems[0].Index].Text);
                            else
                            {
                                int adet = int.Parse(urun[0].Replace("x", "")) - 1;
                                if (adet > 1) liste[liste.IndexOf(ListSepet.Items[ListSepet.SelectedItems[0].Index].Text)] = adet + "x=" + urun[1];
                                else if (adet == 1) liste[liste.IndexOf(ListSepet.Items[ListSepet.SelectedItems[0].Index].Text)] = urun[1];
                                else liste.Remove(ListSepet.Items[ListSepet.SelectedItems[0].Index].Text);
                            }


                            string urunler = null;
                            for (int k = 0; k < liste.Count; k++)
                            {
                                if (k < liste.Count - 1) urunler += liste[k] + ",";
                                else urunler += liste[k];
                            }
                            string son = urunlers[0] + "|" + urunler;
                            string degisen = "";
                            if (urunler != null)
                            {
                                degisen = eski[3].Replace(icerik[i], son);
                            }
                            else
                            {
                                for (int g = 0; g < icerik.Length; g++)
                                {
                                    if (!(icerik[g].Contains(urunlers[0])))
                                    {
                                        if (degisen != "") degisen = degisen + "&" + icerik[g];
                                        else degisen = icerik[g];
                                    }
                                }
                            }

                        if (degisen == "") bag.HashSet("Masalar", Genel.MasaNo, ";;" + eski[2] + ";");
                        else bag.HashSet("Masalar", Genel.MasaNo, eski[0] + ";" + eski[1] + ";" + eski[2] + ";" + degisen);
                    }
                }

                sepetDoldur();

                ListSepet.Focus();
                if (ListSepet.Items.Count > secim)
                {
                    ListSepet.Items[secim].Focused = true;
                    ListSepet.Items[secim].Selected = true;
                }
                else
                {
                    if (ListSepet.Items.Count >= 1)
                    {
                        ListSepet.Items[secim - 1].Focused = true;
                        ListSepet.Items[secim - 1].Selected = true;
                    }
                }
                
            }
        }

        private void adisyonBilgi_CheckedChanged(object sender, EventArgs e)
        {
            if (adisyonBilgi.Checked == false) { adisyonNot.Enabled = false; adisyonNot.Clear(); }
            else adisyonNot.Enabled = true;
        }

        private void AramaKutusu_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsSeparator(e.KeyChar);
        }

        private void adisyonNot_TextChanged(object sender, EventArgs e)
        {
            int krktr = adisyonNot.TextLength;
            int kalan = 1000 - krktr;
            label1.Text = "Not Ekle (" + kalan + "):";
        }

        private void Masa_FormClosed(object sender, FormClosedEventArgs e)
        {
        }

        private void Masa_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (var item in bag.HashGetAll("Masalar"))
            {
                string masaNo = item.Name;
                string[] veri = item.Value.ToString().Split(';');
                if (veri[2] == AnaMenu.kul_id)
                    bag.HashSet("Masalar", masaNo, veri[0] + ";" + veri[1] + ";;" + veri[3]);
            }
        }
    }
}
