using KafePlusPlus2019;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KafePlusPlus2020
{
    public partial class Preview : Form
    {
        public Preview()
        {
            InitializeComponent();
        }

        OleDbConnection conn = new OleDbConnection(Genel.Baglanti);
        OleDbCommand cmd = new OleDbCommand();
        OleDbDataReader dr;
        ArrayList f = new ArrayList();
        void sepetDoldur()
        {
            if (Rapor.Icerik != null)
            {
                string dbicerik = Rapor.Icerik;
                if (dbicerik != "" && dbicerik.Contains("|"))
                {
                    f.Clear();
                    string[] kullanicilar = dbicerik.Split('&');
                    foreach (string item in kullanicilar)
                    { f.Add(item); }
                    ListSepet.Groups.Clear();
                    for (int k = 0; k < f.Count; k++)
                    {
                        string[] icerik = f[k].ToString().Split('|');
                        string[] liste = icerik[1].Split(',');
                        ListSepet.Groups.Add(new ListViewGroup(icerik[0], HorizontalAlignment.Left));

                        for (int i = 0; i < liste.Length; i++)
                        {
                            string[] isim = liste[i].Split('=');
                            if (isim[0] == liste[i])
                            {
                                RedisValue rv = bag.HashGet("Urunler", isim[0]);
                                if (rv.HasValue)
                                {
                                    string iconName = rv.ToString().Split(';')[1];
                                    ListSepet.Items.Add(isim[0]);
                                    if (ResimListesi2.Images.ContainsKey(iconName))
                                        ListSepet.Items[ListSepet.Items.Count - 1].ImageKey = iconName;
                                    else
                                        ListSepet.Items[ListSepet.Items.Count - 1].ImageKey = "Hata.png";
                                    ListSepet.Items[ListSepet.Items.Count - 1].EnsureVisible();
                                }
                            }
                            else
                            {
                                RedisValue rv = bag.HashGet("Urunler", isim[1]);
                                if (rv.HasValue)
                                {
                                    string iconName = rv.ToString().Split(';')[1];
                                    ListSepet.Items.Add(liste[i]);
                                    if (ResimListesi2.Images.ContainsKey(iconName))
                                        ListSepet.Items[ListSepet.Items.Count - 1].ImageKey = iconName;
                                    else
                                        ListSepet.Items[ListSepet.Items.Count - 1].ImageKey = "Hata.png";
                                    ListSepet.Items[ListSepet.Items.Count - 1].EnsureVisible();
                                }
                            }
                            ListSepet.Items[ListSepet.Items.Count - 1].Group = ListSepet.Groups[k];
                        }
                    }
                }
            }
        }

        static readonly ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(Genel.conString);
        IDatabase bag = muxer.GetDatabase(Genel.dbID);
        string masaNo = null;
        private void Preview_Load(object sender, EventArgs e)
        {
            if (Rapor.Not == "") linkLabel1.Enabled = false;
            if (Rapor.MasaNo.Contains("Ortak Masa"))
                masaNo = Rapor.MasaNo.Substring(12).Replace(")", "");
            else masaNo = Rapor.MasaNo;
            label1.Text = "Masa No : " + masaNo;
            if (Rapor.Oturum != "")
                label2.Text = "Oturum Süresi : " + Rapor.Oturum.Split(':')[0] + " saat " + Rapor.Oturum.Split(':')[1] + " dakika " + Rapor.Oturum.Split(':')[2] + " saniye";
            this.Text = Rapor.MasaNo + " - " + Rapor.Tarih.Split(' ')[0] + " (Preview)";

            foreach (var item in bag.HashGetAll("Resimler"))
            {
                try
                {
                    var img = Image.FromStream(new MemoryStream(Convert.FromBase64String(item.Value)));
                    ResimListesi2.Images.Add(item.Name, img);
                }
                catch { }
            }

            sepetDoldur();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (Rapor.Not != "")
                MessageBox.Show(Rapor.Not, this.Text + " - Not");
        }
    }
}
