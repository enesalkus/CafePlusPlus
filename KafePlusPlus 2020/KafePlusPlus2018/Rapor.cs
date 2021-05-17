using KafePlusPlus2019;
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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace KafePlusPlus2020
{
    public partial class Rapor : Form
    {
        public Rapor()
        {
            InitializeComponent();
            //secim = label1;

            //panel1.Size = new Size(873, 614);
            //panel1.Location = new Point(254, 18);
            //panel1.Visible = true;
            //panel7.Visible = false;
        }


        OleDbConnection conn = new OleDbConnection(Genel.Baglanti);
        OleDbCommand cmd = new OleDbCommand();
        OleDbDataReader dr;

        Control secim;
        private void lbl_MouseEnter(object sender, EventArgs e)
        {
            Label l = (Label)sender;
            if (l != secim)
            {
                l.Text = " " + l.Tag;
                l.ForeColor = Color.White;
            }
        }

        private void lbl_MouseLeave(object sender, EventArgs e)
        {
            Label l = (Label)sender;
            if (l != secim)
            {
                l.Text = l.Tag.ToString();
                l.ForeColor = Color.Gainsboro;
            }
        }

        private void lbl_Click(object sender, EventArgs e)
        {
            Label l = (Label)sender;
            if (l != secim)
            {
                secim.Text = secim.Tag.ToString();
                secim.ForeColor = Color.Gainsboro;
                l.Text = " " + l.Tag;
                l.ForeColor = System.Drawing.ColorTranslator.FromHtml("#e81123");
                secim = l;
                if (secim.Tag.ToString() == "Satış Raporu")
                {
                    panel1.Size = new Size(873, 614);
                    panel1.Location = new Point(254, 18);
                    panel1.Visible = true;
                    panel7.Visible = false;
                }
                else if (secim.Tag.ToString() == "Kullanıcı Raporu")
                {
                    panel7.Size = new Size(873, 614);
                    panel7.Location = new Point(254, 18);
                    panel7.Visible = true;
                    panel1.Visible = false;
                    for (int i = 0; i < bag.ListLength("Rapor"); i++)
                    {
                        raporliste.Add(bag.ListGetByIndex("Rapor", i));
                    }
                    this.InvokeOnClick(btn1, EventArgs.Empty);
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
        }

        ArrayList rpr = new ArrayList();
        ArrayList raporliste = new ArrayList();
        string[] aylar = { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık"};
        Dictionary<DateTime, float> rapor = new Dictionary<DateTime, float>();
        float toplam = 0;

        Series chartOlustur(string yil)
        {
            var series1 = new Series
            {
                Name = yil,
                ChartArea = "ChartArea1",
                Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162))),
                LabelForeColor = Color.DarkGray,
                IsVisibleInLegend = false,
                IsXValueIndexed = false,
                IsValueShownAsLabel = true,
                Legend = "Legend1",
                ChartType = SeriesChartType.Spline,
                Color = Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))))
            };
            return series1;
        }

        Dictionary<string, int> personeller = new Dictionary<string, int>();
        void personelHesapla()
        {
            foreach (var item in bag.HashGetAll("Yonetim"))
            {
                if (item.Value.ToString().Split(';')[1] == "Personel")
                    personeller.Add(item.Value.ToString().Split(';')[0], 0);
            }
            for (int i = 0; i < bag.ListLength("Rapor"); i++)
            {
                string[] veri = bag.ListGetByIndex("Rapor", i).ToString().Split(';');
                string[] kisiler = veri[1].Split('&');
                for (int j = 0; j < kisiler.Length; j++)
                {
                    string kisi = kisiler[j].Split('|')[0];
                    if (personeller.ContainsKey(kisi))
                    {
                        top++;
                        personeller[kisi] = personeller[kisi] + 1;
                    }
                }
            }
        }

        void perisYap(Dictionary<string, int> personeller)
        {
            panel17.Controls.Clear();
            Panel panel = new Panel();
            panel.Dock = DockStyle.Bottom;
            panel.Size = new Size(398, 34);
            panel17.Controls.Add(panel);
            int i = 0, lbl1_Y = 0, pnl1_Y = 0;
            foreach (var item in personeller)
            {
                Label lbl1 = new Label();
                Label lbl2 = new Label();
                Panel pnl1 = new Panel();
                Panel pnl2 = new Panel();
                i++;
                lbl1.AutoSize = true;
                lbl1.BackColor = Color.Transparent;
                lbl1.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
                lbl1.ForeColor = Color.FromArgb(20, 19, 19);
                if (i == 1) lbl1.Location = new Point(3, 2);
                else lbl1.Location = new Point(3, pnl1_Y + lbl1.Size.Height + 2);
                lbl1_Y = lbl1.Location.Y;
                lbl1.Name = "per_lbl1_" + i;
                lbl1.Size = new Size(53, 20);
                lbl1.Text = item.Key;

                pnl1.Location = new Point(8, lbl1_Y + lbl1.Size.Height + 5);
                pnl1_Y = pnl1.Location.Y;
                pnl1.Name = "per_pnl1_" + i;
                pnl1.Size = new Size(310, 10);
                pnl1.TabIndex = 3;


                lbl2.BackColor = Color.Transparent;
                lbl2.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
                lbl2.ForeColor = Color.FromArgb(64, 64, 64);
                lbl2.Location = new Point(pnl1.Location.X + pnl1.Width + 5, pnl1_Y - 5);
                lbl2.Name = "per_lbl2_" + i;
                lbl2.Size = new Size(53, 14);
                float length = pnl1.Width;
                float barwidth = (length / top * item.Value);
                float yuzde = ((float)barwidth / (float)length * 100);
                lbl2.Text = Math.Round(yuzde, 1) + "%";
                lbl2.TextAlign = ContentAlignment.MiddleLeft;

                pnl2.BackColor = Color.FromArgb(255, 20, 59);
                pnl2.Dock = DockStyle.Left;
                pnl2.Location = new Point(0, 0);
                pnl2.Name = "per_pnl2_" + i;
                pnl2.Size = new Size(0, 10);
                barlar.Add("per_pnl2_" + i, (int)barwidth);

                pnl1.Controls.Add(pnl2);
                panel17.Controls.Add(lbl1);
                panel17.Controls.Add(lbl2);
                panel17.Controls.Add(pnl1);
            }
        }
        Dictionary<string, int> barlar = new Dictionary<string, int>();
        float top = 0;

        private void Rapor_Load(object sender, EventArgs e)
        {
            panel7.Size = new Size(1085,497);
            panel7.Location = new Point(1085, 115);
            personelHesapla();
            perisYap(personeller);

            timer1.Enabled = true;

            chart2.Series.Clear();
            this.chart2.Series.Add(chartOlustur("grafik"));
            for (int i = 0; i < bag.ListLength("Rapor"); i++)
            {
                string[] veri = bag.ListGetByIndex("Rapor", i).ToString().Split(';');
                DateTime dt = Convert.ToDateTime(veri[6]).Date;
                if (rapor.ContainsKey(dt))
                    rapor[dt] = float.Parse(veri[4]) + rapor[dt];
                else rapor.Add(dt, float.Parse(veri[4]));
            }
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
        }

        int k = 0;
        private void timer1_Tick_1(object sender, EventArgs e)
        {
            foreach (var item in barlar)
            {
                k++;
                if (item.Value > k)
                    panel17.Controls[item.Key.Replace("pnl2", "pnl1")].Controls[item.Key].Size = new Size(k, 10);
            }
        }

        private void Rapor_FormClosed(object sender, FormClosedEventArgs e)
        {
            AnaMenu a = new AnaMenu();
            a.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        int lblY = 3;
        void labelYap(Size s, Point p, string nm, string txt, ContentAlignment ca)
        {
            Label lbl = new Label();
            lbl.Font = new Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            lbl.ForeColor = Color.Gainsboro;
            lbl.Size = s;
            lbl.Location = p;
            lbl.Name = nm;
            lbl.Text = txt;
            lbl.TextAlign = ca;
            if (txt == "Masayı Aç")
            {
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.Cursor = Cursors.Hand;
                lbl.Click += new EventHandler(prw_Click);
            }
            this.panel8.Controls.Add(lbl);
        }

        public static string MasaNo, Icerik = null, Tarih, Oturum, Not;

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            this.InvokeOnClick(btn1, EventArgs.Empty);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            chart2.Series["grafik"].Points.Clear();

            for (int i = 0; i < aylar.Length; i++)
            {
                foreach (var item in rapor)
                {
                    if (aylar[Convert.ToByte(item.Key.Month) - 1] == aylar[i])
                    {
                        string s1 = "", s2 = "";
                        if (checkBox6.Checked)
                        {
                            s1 += dateTimePicker2.Value.Day.ToString();
                            s2 += item.Key.Day;
                        }
                        if (checkBox7.Checked)
                        {
                            s1 += "." + dateTimePicker2.Value.Month.ToString();
                            s2 += "." + item.Key.Month;
                        }
                        if (checkBox8.Checked)
                        {
                            s1 += "." + dateTimePicker2.Value.Year.ToString();
                            s2 += "." + item.Key.Year;
                        }
                        if (s1 == s2)
                        {
                            chart2.Series["grafik"].Points.AddXY(item.Key.Day + " " + aylar[Convert.ToByte(item.Key.Month) - 1] + " " + item.Key.Year, item.Value);
                        }
                    }
                }
            }
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox6.Checked && !checkBox7.Checked && !checkBox8.Checked)
                checkBox8.Checked = true;
            this.InvokeOnClick(button1, EventArgs.Empty);
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            this.InvokeOnClick(button1, EventArgs.Empty);
        }

        private void pictureBox1_SizeChanged(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                MessageBox.Show(c.Name);
                //c.Visible = false;
                this.Controls[c.Name].Visible = false;
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            timer2.Enabled = true;
        }
        bool durum = false;
        private void timer2_Tick(object sender, EventArgs e)
        {
            if (durum == true && timer2.Enabled == true)
            {
                if (panel16.Location.X < 0)
                {
                    button2.Text = "true";
                    if (panel16.Location.X + 20 < 0)
                    {
                        panel16.Location = new Point(panel16.Location.X + 20, panel16.Location.Y);
                    }
                    else panel16.Location = new Point(0, panel16.Location.Y);
                    panel7.Location = new Point(panel7.Location.X + 20, panel7.Location.Y);
                }
                else { timer2.Enabled = false; durum = false; button2.Text = "false"; }
            }
            else if (durum == false && timer2.Enabled == true)
            {
                if (panel16.Location.X > panel16.Size.Width * -1)
                {
                    button2.Text = "true";
                    panel16.Location = new Point(panel16.Location.X - 20, panel16.Location.Y);
                    if (panel7.Location.X - 20 > 0)
                    {
                        panel7.Location = new Point(panel7.Location.X - 20, panel7.Location.Y);
                    }
                    else panel7.Location = new Point(0, panel7.Location.Y);
                }
                else { timer2.Enabled = false; durum = true; button2.Text = "false"; }
            }
        }

        void prw_Click(object sender, EventArgs e)
        {
            Label l = (Label)sender;

            string[] veri = bag.ListGetByIndex("Rapor", int.Parse(l.Name.Split('_')[1])).ToString().Split(';');
            MasaNo = veri[0];
            Icerik = veri[1];
            Tarih = veri[6];
            Oturum = veri[5];
            Not = veri[8];


            /*conn.Open();
            cmd = new OleDbCommand("Select * From Rapor where id=" + int.Parse(l.Name.Split('_')[1]), conn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
            }
            conn.Close();*/
            Preview p = new Preview();
            p.ShowDialog();
        }

        static readonly ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(Genel.conString);
        IDatabase bag = muxer.GetDatabase(Genel.dbID);
        private void button1_Click(object sender, EventArgs e)
        {
            toplam = 0;
            rpr.Clear();

            string sTarih = dateTimePicker1.Value.ToString().Split(' ')[0];
            for (int i = 0; i < raporliste.Count; i++)
            {
                string[] veri = raporliste[i].ToString().Split(';');
                string s1 = "", s2 = "";
                if (checkBox1.Checked)
                {
                    s1 += sTarih.Split('.')[0] + ".";
                    s2 += veri[6].Split(' ')[0].Split('.')[0] + ".";
                }
                if (checkBox2.Checked)
                {
                    s1 += sTarih.Split('.')[1] + ".";
                    s2 += veri[6].Split(' ')[0].Split('.')[1] + ".";
                }
                if (checkBox3.Checked)
                {
                    s1 += sTarih.Split('.')[2];
                    s2 += veri[6].Split(' ')[0].Split('.')[2];
                }
                if (s1 == s2)
                {
                    string odeme = "Nakit";
                    if (veri[7] == "1") odeme = "Kart";
                    if (!((checkBox4.Checked == false && odeme == "Nakit") || (checkBox5.Checked == false && odeme == "Kart")))
                    {
                        toplam += float.Parse(veri[4]);
                        string masaNo = null;
                        if (veri[0].Contains("Ortak Masa"))
                            masaNo = veri[0].Substring(12).Replace(")", "");
                        else masaNo = veri[0];
                        rpr.Add(i + ";" + masaNo + ";" + veri[1] + ";" + veri[2] + ";" + veri[4] + ";" + veri[6] + ";" + odeme);
                    }
                }
            }
            panel8.Controls.Clear(); lblY = 3;
            if (rpr.Count > 0)
            {
                for (int i = 0; i < rpr.Count; i++)
                {
                    labelYap(new Size(62, 32), new Point(0, lblY), "lbl1_" + rpr[i].ToString().Split(';')[0], rpr[i].ToString().Split(';')[0], ContentAlignment.MiddleCenter);
                    labelYap(new Size(86, 32), new Point(68, lblY), "lbl11_" + rpr[i].ToString().Split(';')[0], rpr[i].ToString().Split(';')[6], ContentAlignment.MiddleLeft);
                    labelYap(new Size(92, 32), new Point(160, lblY), "lbl2_" + rpr[i].ToString().Split(';')[0], rpr[i].ToString().Split(';')[1], ContentAlignment.MiddleLeft);
                    labelYap(new Size(140, 32), new Point(266, lblY), "lbl3_" + rpr[i].ToString().Split(';')[0], rpr[i].ToString().Split(';')[3], ContentAlignment.MiddleLeft);
                    labelYap(new Size(95, 32), new Point(412, lblY), "lbl4_" + rpr[i].ToString().Split(';')[0], "₺" + rpr[i].ToString().Split(';')[4], ContentAlignment.MiddleLeft);
                    labelYap(new Size(172, 32), new Point(513, lblY), "lbl5_" + rpr[i].ToString().Split(';')[0], rpr[i].ToString().Split(';')[5], ContentAlignment.MiddleLeft);
                    labelYap(new Size(110, 32), new Point(691, lblY), "lbl6_" + rpr[i].ToString().Split(';')[0], "Masayı Aç", ContentAlignment.MiddleCenter);
                    lblY += 39;
                    Panel cizgi = new Panel();
                    cizgi.BackColor = System.Drawing.ColorTranslator.FromHtml("#e81123");
                    cizgi.Location = new Point(0, lblY - 3);
                    cizgi.Name = "cizgi" + rpr[i].ToString().Split(';')[0];
                    cizgi.Size = new Size(801, 1);
                    this.panel8.Controls.Add(cizgi);
                }
            }
            else
            {
                labelYap(new Size(801, 265), new Point(0, 35), "lbl_error", "Herhangi bir veri bulunmamaktadır.", ContentAlignment.TopCenter);
            }
            topKazanc.Text = "Toplam Sonuç : " + rpr.Count + "\nToplam Kazanç : ₺" + toplam;
        }
    }
}
