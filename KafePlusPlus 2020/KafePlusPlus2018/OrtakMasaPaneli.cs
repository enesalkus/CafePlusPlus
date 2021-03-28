using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Threading;
using System.Collections;
using StackExchange.Redis;

namespace KafePlusPlus2019
{
    public partial class OrtakMasaPaneli : Form
    {
        public OrtakMasaPaneli() { InitializeComponent(); this.Text += Genel.Prefix; }

        static readonly ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(Genel.conString);
        IDatabase bag = muxer.GetDatabase(Genel.dbID);

        ArrayList masaKontrolListesi = new ArrayList();
        ArrayList masaKontrolListesi2 = new ArrayList();
        ArrayList masaKontrolListesi3 = new ArrayList();
        void renkGetir()
        {
            masaKontrolListesi3.Clear();
            bool kontrol = false, kontrol2 = false;
            foreach (var item in bag.HashGetAll("Masalar"))
            {
                string masaNo = item.Name.ToString();
                string icerik = item.Value.ToString().Split(';')[3];
                for (int i = 0; i < listView1.Items.Count; i++)
                {
                    if (listView1.Items[i].Text == masaNo)
                    {
                        if (icerik != "") listView1.Items[i].ImageKey = "KapaliMasa.png";
                        else listView1.Items[i].ImageKey = "AcikMasa.png";
                    }
                }
                for (int i = 0; i < listView2.Items.Count; i++)
                {
                    if (("Ortak Masa " + listView2.Items[i].Text) == masaNo)
                    {
                        if (icerik != "") listView2.Items[i].ImageKey = "KapaliMasa.png";
                        else listView2.Items[i].ImageKey = "AcikMasa.png";
                    }
                }

                if (!(masaKontrolListesi.Contains(masaNo)))
                {
                    if (!(masaNo.Contains("Ortak Masa")))
                    {
                        kontrol = true;
                    }
                }
                if (!(masaKontrolListesi2.Contains(masaNo)))
                {
                    if (masaNo.Contains("Ortak Masa"))
                    {
                        kontrol2 = true;
                    }
                }
                masaKontrolListesi3.Add(masaNo);
            }
            if (kontrol == false)
            {
                for (int i = 0; i < masaKontrolListesi.Count; i++)
                {
                    if (!(masaKontrolListesi3.Contains(masaKontrolListesi[i].ToString())))
                    {
                        kontrol = true;
                        break;
                    }
                }
            }
            if (kontrol == false)
            {
                for (int i = 0; i < masaKontrolListesi2.Count; i++)
                {
                    if (!(masaKontrolListesi3.Contains(masaKontrolListesi2[i].ToString())))
                    {
                        kontrol = true;
                        break;
                    }
                }
            }
            if ((kontrol == true || kontrol2 == true) && listBox2.Items.Count < 1) { doldur(); }

        }

        void doldur()
        {
            MasaSayaci.Enabled = false;
            ArrayList Masalar = new ArrayList();
            listView1.Items.Clear(); listView2.Items.Clear();

            foreach (var item in bag.HashGetAll("Masalar"))
            {
                string masaNo = item.Name;
                if (!(masaNo.Contains("Ortak"))) Masalar.Add(masaNo);
                else listView2.Items.Add(masaNo.Replace("Ortak Masa ", ""));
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
                if (!(listBox2.Items.Contains("Masa " + s[i])))
                {
                    listView1.Items.Add("Masa " + s[i]);
                }
            }


            masaKontrolListesi.Clear();
            for (int i = 0; i < listView1.Items.Count; i++)
            {
                masaKontrolListesi.Add(listView1.Items[i].Text);
            }
            masaKontrolListesi2.Clear();
            for (int i = 0; i < listView2.Items.Count; i++)
            {
                masaKontrolListesi2.Add("Ortak Masa " + listView2.Items[i].Text);
            }

            renkGetir();
            MasaSayaci.Enabled = true;
        }

        private void OrtakMasaPaneli_Load(object sender, EventArgs e)
        {
            MasaSayaci.Enabled = true;
            doldur();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedIndices.Count > 0)
            {
                if (listBox2.Items.Count < 10)
                {
                    int seciliNumara = listView1.SelectedItems[0].Index;
                    listBox2.Items.Add(listView1.Items[listView1.SelectedItems[0].Index].Text);
                    listView1.Items.RemoveAt(seciliNumara);
                    listView1.Focus();
                    if (listView1.Items.Count > seciliNumara)
                        listView1.Items[seciliNumara].Selected = true;
                    else
                    {
                        if (listView1.Items.Count > 0)
                            listView1.Items[listView1.Items.Count - 1].Selected = true;
                    }
                }
                else
                {
                    MessageBox.Show("10 Masadan fazla ortak masa oluşturulamaz!");
                }
            }
        }
        
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (listBox2.Items.Count > 0)
            {
                listBox2.Items.RemoveAt(listBox2.Items.Count - 1);
                doldur();
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedIndex > -1)
            {
                listBox2.Items.RemoveAt(listBox2.SelectedIndex);
                doldur();
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (listBox2.Items.Count > 0)
            {
                listBox2.Items.Clear();
                doldur();
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            try
            {
                ArrayList kullanicilar = new ArrayList();
                Dictionary<string, string> omasa = new Dictionary<string, string>();
                if (listBox2.Items.Count > 1)
                {
                    string icerik = null;
                    string isim = "";
                    for (int i = 0; i < listBox2.Items.Count; i++)
                    {
                        if (isim != "")
                            isim += "," + listBox2.Items[i].ToString().Replace("Masa ", "");
                        else isim += listBox2.Items[i].ToString().Replace("Masa ", "");
                        string[] veri = bag.HashGet("Masalar", listBox2.Items[i].ToString()).ToString().Split(';');
                        if (veri[3] != "")
                        {
                            icerik = veri[3];
                            string[] k = icerik.Split('&');
                            foreach (var item in k)
                            { kullanicilar.Add(item); }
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


                    for (int i = 0; i < listBox2.Items.Count; i++)
                    {
                        bag.HashDelete("Masalar", listBox2.Items[i].ToString());
                    }
                    listBox2.Items.Clear();
                    doldur();
                }
            }
            catch { }
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            string icerik = null, acilisZamani = null, sonsiparis = null;
            if (listView2.SelectedIndices.Count > 0)
            {
                string[] masalar = null;
                string masa = listView2.SelectedItems[0].Text.Substring(1, listView2.SelectedItems[0].Text.Length - 2);
                masalar = masa.Split(',');
                for (int i = 0; i < masalar.Length; i++) { masalar[i] = "Masa " + masalar[i]; }

                string[] veri = bag.HashGet("Masalar", "Ortak Masa " + listView2.SelectedItems[0].Text).ToString().Split(';');


                icerik = veri[3];
                acilisZamani = veri[0];
                sonsiparis = veri[1];

                bag.HashDelete("Masalar", "Ortak Masa " + listView2.SelectedItems[0].Text);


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
                doldur();
                if (icerik != "") MessageBox.Show("Ortak masa ayırma işlemi başarıyla tamamlandı.\n\nMasa verileri " + masalar[0].Replace("Masa ", "") + " numaralı masaya aktarıldı.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                else MessageBox.Show("Ortak masa ayırma işlemi başarıyla tamamlandı.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MasaSayaci_Tick(object sender, EventArgs e)
        {
            try { renkGetir(); } catch { MasaSayaci.Enabled = false; MessageBox.Show("Masa kontrolünde bir sorun oluştu!" + Genel.Destek + "\n\nHata Kodu: 400", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Warning); this.Close(); }
        }

        private void OrtakMasaPaneli_FormClosed(object sender, FormClosedEventArgs e)
        {
            MasaSayaci.Enabled = false;
        }

    }
}
