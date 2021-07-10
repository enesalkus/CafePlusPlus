using KafePlusPlus2019;
using KafePlusPlus2020.DB;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace KafePlusPlus2020
{
    public partial class Rapor : Form
    {

        static readonly ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(Genel.conString);
        IDatabase bag = muxer.GetDatabase(Genel.dbID);

        Dictionary<string, int> siparisSkor = new Dictionary<string, int>();
        List<RaporDB> rapor = new List<RaporDB>();
        List<PersonelLogDB> personelLog = new List<PersonelLogDB>();

        void skorHesapla()
        {
            foreach (var item in personelLog)
            {
                if (item.Islem == "Sipariş Alındı")
                {
                    if (siparisSkor.ContainsKey(item.Personel)) siparisSkor[item.Personel]++;
                    else siparisSkor.Add(item.Personel, 1);
                }
            }
        }

        public Rapor()
        {
            InitializeComponent();
            double tg = 0;
            foreach (var item in bag.HashGetAll("Rapor"))
            {
                string[] veri = item.Value.ToString().Split(';');
                tg += double.Parse(veri[4]);
                rapor.Add(new RaporDB()
                {
                    ID = DateTime.Parse(item.Name),
                    masaNo = veri[0],
                    masaIcerik = veri[1],
                    kapatanIsim = veri[2],
                    kapatanID = int.Parse(veri[3]),
                    masaTutar = double.Parse(veri[4]),
                    oturumSure = DateTime.Parse(veri[5]),
                    odemeTuru = byte.Parse(veri[6])
                });
            }
            foreach (var item in bag.HashGetAll("PersonelLog"))
            {
                string[] veri = item.Value.ToString().Split(';');
                personelLog.Add(new PersonelLogDB()
                {
                    ID = DateTime.Parse(item.Name),
                    Personel = veri[0],
                    Masa = veri[1],
                    Islem = veri[2]
                });
            }
            if (tg > 0) label21.Text = "₺" + String.Format("{0:#,#.00}", tg);
        }

        Dictionary<string, int> barlar = new Dictionary<string, int>();
        float top = 0;
        void perisYap(Dictionary<string, int> personeller)
        {
            panel17.Controls.Clear();
            Panel panel = new Panel();
            panel.Dock = DockStyle.Bottom;
            panel.Size = new Size(398, 34);
            panel17.Controls.Add(panel);
            int i = 0, lbl1_Y = 0, pnl1_Y = 0;
            top = 0;
            foreach (var item in personeller)
            { top += item.Value; }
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
                lbl1.Text = bag.HashGet("Yonetim", item.Key).ToString().Split(';')[0];

                pnl1.Location = new Point(8, lbl1_Y + lbl1.Size.Height + 5);
                pnl1_Y = pnl1.Location.Y;
                pnl1.Name = "per_pnl1_" + i;
                pnl1.Size = new Size(310, 10);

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
                //pnl2.Size = new Size((int)barwidth, 10);
                barlar.Add("per_pnl2_" + i, (int)barwidth);

                pnl1.Controls.Add(pnl2);
                panel17.Controls.Add(lbl1);
                panel17.Controls.Add(lbl2);
                panel17.Controls.Add(pnl1);
            }
        }
        private void Rapor_Load(object sender, EventArgs e)
        {
            page1.Dock = DockStyle.Fill;
            page2.Dock = DockStyle.Fill;
            page1.BringToFront();
            dateTimePicker1.Value = DateTime.Now;
            chart2.Series.Clear();
            this.chart2.Series.Add(chartOlustur("grafik"));
            skorHesapla();
            perisYap(siparisSkor);
            timer1.Enabled = true;
            btn1_Click(btn1, new EventArgs());
        }

        int k = 0;
        bool bitir = true;
        private void timer1_Tick(object sender, EventArgs e)
        {
            bitir = true;
            foreach (var item in barlar)
            {
                k++;
                if (item.Value > k)
                {
                    bitir = false;
                    panel17.Controls[item.Key.Replace("pnl2", "pnl1")].Controls[item.Key].Size = new Size(k, 10);
                }
            }
            if (bitir == true) timer1.Enabled = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }


        Series chartOlustur(string yil)
        {
            var series1 = new Series
            {
                Name = yil,
                ChartArea = "ChartArea1",
                Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162))),
                LabelForeColor = Color.DimGray,
                IsVisibleInLegend = false,
                IsXValueIndexed = false,
                IsValueShownAsLabel = true,
                Legend = "Legend1",
                ChartType = SeriesChartType.Spline,
                Color = Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))))
            };
            return series1;
        }

        Dictionary<byte, double> ayHesapla(string yil)
        {
            Dictionary<byte, double> ay = new Dictionary<byte, double>();
            foreach (var item in rapor)
            {
                if (item.ID.Year.ToString() == yil)
                {
                    if (ay.ContainsKey(byte.Parse(item.ID.Month.ToString())))
                        ay[byte.Parse(item.ID.Month.ToString())] += item.masaTutar;
                    else ay.Add(byte.Parse(item.ID.Month.ToString()), item.masaTutar);
                }
            }
            return ay;
        }
        Dictionary<byte, double> gunHesapla(string yil, string ay)
        {
            Dictionary<byte, double> gun = new Dictionary<byte, double>();
            foreach (var item in rapor)
            {
                if (item.ID.Year.ToString() == yil && item.ID.Month.ToString() == ay)
                {
                    if (gun.ContainsKey(byte.Parse(item.ID.Day.ToString())))
                        gun[byte.Parse(item.ID.Day.ToString())] += item.masaTutar;
                    else gun.Add(byte.Parse(item.ID.Day.ToString()), item.masaTutar);
                }
            }
            return gun;
        }

        string[] aylar = { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" };
        private void btn1_Click(object sender, EventArgs e)
        {
            label19.Visible = true;
            chart2.Series["grafik"].Points.Clear();
            double mg = 0;
            if (p1_yil.Secim && !p1_ay.Secim)
            {
                for (int i = 1; i < 13; i++)
                {
                    foreach (var item in ayHesapla(dateTimePicker1.Value.Year.ToString()))
                    {
                        if (item.Key == i)
                        {
                            chart2.Series["grafik"].Points.AddXY(aylar[item.Key - 1] + "\n" + dateTimePicker1.Value.Year.ToString(), item.Value);
                            mg += item.Value;
                        }
                    }
                }
                if (mg == 0)
                {
                    label19.Visible = false;
                    chart2.Series["grafik"].Points.Clear();
                }
            }
            else if (p1_ay.Secim)
            {
                for (int i = 1; i < 32; i++)
                {
                    foreach (var item in gunHesapla(dateTimePicker1.Value.Year.ToString(), dateTimePicker1.Value.Month.ToString()))
                    {
                        if (item.Key == i)
                        {
                            chart2.Series["grafik"].Points.AddXY(item.Key + "\n" + aylar[int.Parse(dateTimePicker1.Value.Month.ToString()) - 1], item.Value);
                            mg += item.Value;
                        }
                    }
                }
                if (mg == 0)
                {
                    label19.Visible = false;
                    chart2.Series["grafik"].Points.Clear();
                }
            }
            else
            {
                label19.Visible = false;
                chart2.Series["grafik"].Points.Clear();
            }
            label19.Text = "₺" + String.Format("{0:#,#.00}", mg);

            //for (int i = 0; i < aylar.Length; i++)
            //{
            //    foreach (var item in rapor)
            //    {
            //        if (aylar[Convert.ToByte(item.ID.Month) - 1] == aylar[i])
            //        {
            //            string s1 = "", s2 = "";
            //            if (checkBox2.Checked)
            //            {
            //                s1 += "." + dateTimePicker1.Value.Month.ToString();
            //                s2 += "." + item.ID.Month;
            //            }
            //            if (checkBox3.Checked)
            //            {
            //                s1 += "." + dateTimePicker1.Value.Year.ToString();
            //                s2 += "." + item.ID.Year;
            //            }
            //            if (s1 == s2)
            //            {
            //                chart2.Series["grafik"].Points.AddXY(item.ID.Day + " " + aylar[Convert.ToByte(item.ID.Month) - 1] + " " + item.ID.Year, item.masaTutar);
            //            }
            //        }
            //    }
            //}
        }

        ArrayList rpr = new ArrayList();
        double toplam = 0;


        int lblY = 4;
        void labelYap(Size s, Point p, string nm, string txt, ContentAlignment ca)
        {
            Label lbl = new Label();
            lbl.Font = new Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            lbl.ForeColor = Color.Black;
            lbl.Size = s;
            lbl.Location = p;
            lbl.Name = nm;
            lbl.Text = txt;
            lbl.TextAlign = ca;
            if (txt == "Masayı Aç")
            {
                lbl.ForeColor = Color.DarkBlue;
                lbl.Cursor = Cursors.Hand;
                lbl.Click += new EventHandler(prw_Click);
            }
            this.panel8.Controls.Add(lbl);
        }

        public static string MasaNo, Icerik = null, Tarih, Oturum, Not;

        private void OrtakMasa_Click(object sender, EventArgs e)
        {
            page1.Dock = DockStyle.Fill;
            page2.Dock = DockStyle.Fill;
            page1.BringToFront();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            page1.Dock = DockStyle.Fill;
            page2.Dock = DockStyle.Fill;
            page2.BringToFront();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void page1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Rapor_FormClosed(object sender, FormClosedEventArgs e)
        {
            AnaMenu a = new AnaMenu(); a.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void checkBoxUC1_Click(object sender, EventArgs e)
        {
        }

        void prw_Click(object sender, EventArgs e)
        {
            Label l = (Label)sender;
            RedisValue rv = bag.HashGet("Rapor", l.Name.Split('_')[1] + " " + l.Name.Split('_')[2]);
            MasaNo = rv.ToString().Split(';')[0];
            Icerik = rv.ToString().Split(';')[1];
            Tarih = l.Name.Split('_')[1];
            Oturum = rv.ToString().Split(';')[5];
            Not = rv.ToString().Split(';')[7];
            Preview p = new Preview();
            p.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            toplam = 0;
            rpr.Clear();

            DateTime sTarih = dateTimePicker1.Value; int j = 0, i = 0;
            panel8.Controls.Clear(); lblY = 3;
            foreach (var item in rapor)
            {
                j++; string s1 = "", s2 = "";
                if (checkBox1.Secim)
                {
                    s1 += sTarih.Day + ".";
                    s2 += item.ID.Day + ".";
                }
                if (checkBox9.Secim)
                {
                    s1 += sTarih.Month + ".";
                    s2 += item.ID.Month + ".";
                }
                if (checkBox8.Secim)
                {
                    s1 += sTarih.Year;
                    s2 += item.ID.Year;
                }
                if (s1 == s2)
                {
                    string odeme = "Nakit";
                    if (item.odemeTuru == 1) odeme = "Kart";
                    if (!((checkBox7.Secim == false && odeme == "Nakit") || (checkBox6.Secim == false && odeme == "Kart")))
                    {
                        i++;
                        toplam += item.masaTutar;
                        string masaNo;
                        if (item.masaNo.Contains("Ortak Masa"))
                            masaNo = "Ortak Masa";
                        else masaNo = item.masaNo;
                        string id = item.ID.ToString().Replace(" ", "_");
                        labelYap(new Size(164, 32), new Point(0, lblY), "lbl6_" + id, item.ID.ToString(), ContentAlignment.MiddleLeft);
                        labelYap(new Size(92, 32), new Point(170, lblY), "lbl3_" + id, masaNo, ContentAlignment.MiddleCenter);
                        labelYap(new Size(86, 32), new Point(268, lblY), "lbl2_" + id, odeme, ContentAlignment.MiddleCenter);
                        labelYap(new Size(140, 32), new Point(360, lblY), "lbl4_" + id, item.kapatanIsim, ContentAlignment.MiddleLeft);
                        labelYap(new Size(136, 32), new Point(506, lblY), "lbl5_" + id, "₺" + String.Format("{0:#,#.00}", item.masaTutar), ContentAlignment.MiddleLeft);
                        labelYap(new Size(110, 32), new Point(648, lblY), "lbl7_" + id, "Masayı Aç", ContentAlignment.MiddleLeft);
                        lblY += 39;
                        Panel cizgi = new Panel();
                        cizgi.BackColor = System.Drawing.ColorTranslator.FromHtml("#e81123");
                        cizgi.Location = new Point(0, lblY - 4);
                        cizgi.Name = "cizgi" + id;
                        cizgi.Size = new Size(758, 1);
                        this.panel8.Controls.Add(cizgi);
                    }
                }
            }
            if (i < 1) labelYap(new Size(801, 265), new Point(0, 35), "lbl_error", "Herhangi bir veri bulunmamaktadır.", ContentAlignment.TopCenter);

            topKazanc.Text = "Toplam Sonuç : " + rpr.Count + "\nToplam Kazanç : ₺" + toplam;
        }
    }
}
