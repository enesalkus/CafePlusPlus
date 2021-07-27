using KafePlusPlus2019;
using KafePlusPlus2020.DB;
using StackExchange.Redis;
using System;
using System.Runtime.InteropServices;
using System.Diagnostics;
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
        Dictionary<string, double> kazancSkor = new Dictionary<string, double>();
        List<RaporDB> rapor = new List<RaporDB>();
        List<PersonelLogDB> personelLog = new List<PersonelLogDB>();

        string pisdesc = "Personellerinizin sipariş alma sıklıklarını bu listede görebilirsiniz.";
        string misdesc = "En çok kazanan masalarınızı bu listede görebilirsiniz.";

        void skorHesapla()
        {
            Dictionary<string, int> ss = new Dictionary<string, int>();
            Dictionary<string, double> ks = new Dictionary<string, double>();
            kazancSkor.Clear();
            siparisSkor.Clear();
            foreach (var item in rapor)
            {
                if (p1_ay.Secim)
                {
                    if (!item.masaNo.Contains("Ortak") && item.ID.Month == dateTimePicker1.Value.Month && item.ID.Year == dateTimePicker1.Value.Year)
                    {
                        misdesc = item.ID.Year + " yılı " + aylar[item.ID.Month - 1] + " ayındaki en çok kazanan masalarınızı bu listede görebilirsiniz.";
                        if (ks.ContainsKey(item.masaNo)) ks[item.masaNo] += item.masaTutar;
                        else ks.Add(item.masaNo, item.masaTutar);
                    }
                }
                else
                {
                    if (!item.masaNo.Contains("Ortak") && item.ID.Year == dateTimePicker1.Value.Year)
                    {
                        misdesc = item.ID.Year + " yılındaki en çok kazanan masalarınızı bu listede görebilirsiniz.";
                        if (ks.ContainsKey(item.masaNo)) ks[item.masaNo] += item.masaTutar;
                        else ks.Add(item.masaNo, item.masaTutar);
                    }
                }
            }
            int lngth = ks.Count;
            for (int i = 0; i < lngth; i++)
            {
                KeyValuePair<string, double> max = new KeyValuePair<string, double>("", 0);
                foreach (var item in ks)
                { if (max.Value < item.Value) max = item; }
                ks.Remove(max.Key);
                kazancSkor.Add(max.Key, max.Value);
            }
            foreach (var item in personelLog)
            {
                if (p1_ay.Secim)
                {
                    if ((item.Islem == "Sipariş Alındı" || item.Islem == "Masa Açıldı") && item.ID.Month == dateTimePicker1.Value.Month && item.ID.Year == dateTimePicker1.Value.Year)
                    {
                        pisdesc = item.ID.Year + " yılı " + aylar[item.ID.Month - 1] + " ayındaki personellerinizin sipariş alma sıklıklarını bu listede görebilirsiniz.";
                        if (ss.ContainsKey(item.Personel)) ss[item.Personel]++;
                        else ss.Add(item.Personel, 1);
                    }
                }
                else
                {
                    if ((item.Islem == "Sipariş Alındı" || item.Islem == "Masa Açıldı") && item.ID.Year == dateTimePicker1.Value.Year)
                    {
                        pisdesc = item.ID.Year + " yılındaki personellerinizin sipariş alma sıklıklarını bu listede görebilirsiniz.";
                        if (ss.ContainsKey(item.Personel)) ss[item.Personel]++;
                        else ss.Add(item.Personel, 1);
                    }
                }
            }
            lngth = ss.Count;
            for (int i = 0; i < lngth; i++)
            {
                KeyValuePair<string, int> max = new KeyValuePair<string, int>("", 0);
                foreach (var item in ss)
                { if (max.Value < item.Value) max = item; }
                ss.Remove(max.Key);
                siparisSkor.Add(max.Key, max.Value);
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
        double tops = 0;


        void masisYap(Dictionary<string, double> masalar)
        {
            panel17.Visible = false;
            label9.Text = misdesc;
            panel17.Controls.Clear();
            barlar.Clear();
            Panel panel = new Panel();
            panel.Dock = DockStyle.Bottom;
            panel.Size = new Size(398, 34);
            panel17.Controls.Add(panel);
            int i = 0, lbl1_Y = 0, pnl1_Y = 0;
            tops = 0;
            foreach (var item in masalar)
            { tops += item.Value; }
            foreach (var item in masalar)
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

                lbl2.BackColor = Color.Transparent;
                lbl2.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
                lbl2.ForeColor = Color.FromArgb(64, 64, 64);
                lbl2.Location = new Point(pnl1.Location.X + pnl1.Width + 5, pnl1_Y - 5);
                lbl2.Name = "per_lbl2_" + i;
                lbl2.Size = new Size(53, 14);
                float length = pnl1.Width;
                float barwidth = (length / float.Parse(tops.ToString()) * float.Parse(item.Value.ToString()));
                float yuzde = ((float)barwidth / (float)length * 100);
                lbl2.Text = Math.Round(yuzde, 1) + "%";
                lbl2.TextAlign = ContentAlignment.MiddleLeft;

                pnl2.BackColor = Color.FromArgb(255, 20, 59);
                pnl2.Dock = DockStyle.Left;
                pnl2.Location = new Point(0, 0);
                pnl2.Name = "per_pnl2_" + i;
                pnl2.Size = new Size((int)barwidth, 10);
                barlar.Add("per_pnl2_" + i, (int)barwidth);

                pnl1.Controls.Add(pnl2);
                panel17.Controls.Add(lbl1);
                panel17.Controls.Add(lbl2);
                panel17.Controls.Add(pnl1);
            }
            panel17.Visible = true;
        }

        void perisYap(Dictionary<string, int> personeller)
        {
            panel17.Visible = false;
            label9.Text = pisdesc;
            panel17.Controls.Clear();
            barlar.Clear();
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
                RedisValue rv = bag.HashGet("Yonetim", item.Key);
                if (rv.HasValue) lbl1.Text = rv.ToString().Split(';')[0];
                else lbl1.Text = "Bilinmeyen kullanıcı.";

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
                pnl2.Size = new Size((int)barwidth, 10);
                barlar.Add("per_pnl2_" + i, (int)barwidth);

                pnl1.Controls.Add(pnl2);
                panel17.Controls.Add(lbl1);
                panel17.Controls.Add(lbl2);
                panel17.Controls.Add(pnl1);
            }
            panel17.Visible = true;
        }
        private void Rapor_Load(object sender, EventArgs e)
        {
            page2.Visible = false;
            page1.Dock = DockStyle.Fill;
            page2.Dock = DockStyle.Fill;
            page1.BringToFront();
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
            chart2.Series.Clear();
            this.chart2.Series.Add(chartOlustur("grafik"));
            skorHesapla();
            perisYap(siparisSkor);
            timer1.Enabled = false;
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

        byte sp_stage = 0;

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
                    Dictionary<byte, double> itemler = ayHesapla(dateTimePicker1.Value.Year.ToString());
                    foreach (var item in itemler)
                    {
                        if (item.Key == i)
                        {
                            if (itemler.Count < 7)
                                chart2.Series["grafik"].Points.AddXY(aylar[item.Key - 1] + "\n" + dateTimePicker1.Value.Year.ToString(), item.Value);
                            else if (itemler.Count < 10)
                                chart2.Series["grafik"].Points.AddXY(aylar[item.Key - 1].Substring(0, 3) + "\n" + dateTimePicker1.Value.Year.ToString(), item.Value);
                            else if (itemler.Count < 12)
                                chart2.Series["grafik"].Points.AddXY(aylar[item.Key - 1].Substring(0, 3) + "\n" + dateTimePicker1.Value.Year.ToString().Substring(2), item.Value);
                            else
                                chart2.Series["grafik"].Points.AddXY(aylar[item.Key - 1].Substring(0, 2) + "\n" + dateTimePicker1.Value.Year.ToString().Substring(2), item.Value);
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
                    Dictionary<byte, double> itemler = gunHesapla(dateTimePicker1.Value.Year.ToString(), dateTimePicker1.Value.Month.ToString());
                    foreach (var item in itemler)
                    {
                        if (item.Key == i)
                        {
                            if (itemler.Count < 7)
                                chart2.Series["grafik"].Points.AddXY(item.Key + "\n" + aylar[int.Parse(dateTimePicker1.Value.Month.ToString()) - 1], item.Value);
                            else if (itemler.Count < 13)
                                chart2.Series["grafik"].Points.AddXY(item.Key + "\n" + aylar[int.Parse(dateTimePicker1.Value.Month.ToString()) - 1].Substring(0, 3), item.Value);
                            else chart2.Series["grafik"].Points.AddXY(item.Key + "\n" + aylar[int.Parse(dateTimePicker1.Value.Month.ToString()) - 1].Substring(0, 1), item.Value);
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
            skorHesapla();
            if (sp_stage == 0) perisYap(siparisSkor);
            else if (sp_stage == 1) masisYap(kazancSkor);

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
        void labelYap(Size s, Point p, string nm, string txt, ContentAlignment ca, Color color)
        {
            if (txt != "Masayı Aç")
            {
                Label lbl = new Label();
                lbl.Font = new Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
                lbl.ForeColor = color;
                lbl.Size = s;
                lbl.Location = p;
                lbl.Name = nm;
                lbl.Text = txt;
                lbl.TextAlign = ca;
                this.panel8.Controls.Add(lbl);
            }
            else
            {
                Button btn = new Button();
                btn.Font = new Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
                btn.ForeColor = color;
                btn.Size = s;
                btn.Location = p;
                btn.Name = nm;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.ImageList = ımageList1;
                btn.ImageKey = "prwicon.png";
                btn.Cursor = Cursors.Hand;
                btn.Click += new EventHandler(prw_Click);
                this.panel8.Controls.Add(btn);
            }
        }

        public static string MasaNo, Icerik = null, Tarih, Oturum, Not;

        private void OrtakMasa_Click(object sender, EventArgs e)
        {
            page1.BringToFront();
            page1.Dock = DockStyle.Fill;
            page1.Visible = true;
            page2.Dock = DockStyle.Fill;
            page2.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            page2.BringToFront();
            page1.Dock = DockStyle.Fill;
            page1.Visible = false;
            page2.Dock = DockStyle.Fill;
            page2.Visible = true;
            button1_Click(button1, new EventArgs());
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

        private void label8_Click(object sender, EventArgs e)
        {
            contextMenuStrip1.Show(GetCursorPosition());
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct PointInter
        {
            public int X;
            public int Y;
            public static explicit operator Point(PointInter point) => new Point(point.X, point.Y);
        }

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out PointInter lpPoint);

        // For your convenience
        public static Point GetCursorPosition()
        {
            PointInter lpPoint;
            GetCursorPos(out lpPoint);
            return (Point)lpPoint;
        }

        private void label3_Click(object sender, EventArgs e)
        {
            
        }

        private void masaİstatistikleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label8.Text = "Masa İstatistikleri";
            label9.Text = "En çok kazanan masalarınızı bu listede görebilirsiniz.";
            masisYap(kazancSkor);
            sp_stage = 1;
        }

        private void personelİstatistikleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label8.Text = "Personel İstatistikleri";
            label9.Text = "Personellerinizin sipariş alma sıklıklarını bu listede görebilirsiniz.";
            perisYap(siparisSkor);
            sp_stage = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void checkBoxUC1_Click(object sender, EventArgs e)
        {
        }


        void prw_Click(object sender, EventArgs e)
        {
            Button l = (Button)sender;
            RedisValue rv = bag.HashGet("Rapor", l.Name.Split('_')[1] + " " + l.Name.Split('_')[2]);
            MasaNo = rv.ToString().Split(';')[0];
            Icerik = rv.ToString().Split(';')[1];
            Tarih = l.Name.Split('_')[1];
            Oturum = rv.ToString().Split(';')[5];
            Not = rv.ToString().Split(';')[7];
            Preview p = new Preview();
            p.ShowDialog();
        }

        List<RaporDB> raporsayfalari = new List<RaporDB>();


        private void button1_Click(object sender, EventArgs e)
        {
            panel8.Visible = false;
            toplam = 0;
            rpr.Clear();
            raporsayfalari.Clear();
            rprsyf = 1;
            ilan_sayfa.Text = rprsyf.ToString();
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
                        raporsayfalari.Add(item);

                    }
                }
            }
            if (i < 1)
            {
                ilan_sayfaBilgi.Text = "Herhangi bir veri bulunmamaktadır";
                labelYap(new Size(617, 50), new Point(0, 35), "lbl_error", "Herhangi bir veri bulunmamaktadır", ContentAlignment.TopCenter, Color.Gray);
            }
            else listele(rprsyf, raporsayfalari);
            label6.Text = raporsayfalari.Count + " Sonuç";
            panel8.Visible = true;
        }
        byte rprsyf = 1;
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (rprsyf + 1 <= Math.Ceiling(decimal.Parse(((float)raporsayfalari.Count / 5).ToString())))
            {
                rprsyf++;
                ilan_sayfa.Text = rprsyf.ToString();
                listele(rprsyf, raporsayfalari);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (rprsyf - 1 > 0)
            {
                rprsyf--;
                ilan_sayfa.Text = rprsyf.ToString();
                listele(rprsyf, raporsayfalari);
            }
        }
        public void listele(byte sayfa, List<RaporDB> rdb)
        {
            ilan_sayfaBilgi.Text = "Toplam " + Math.Ceiling(decimal.Parse(((float)raporsayfalari.Count / 5).ToString())) + " sayfa içerisinde "+ sayfa + ". sayfayı görmektesiniz.";
            panel8.Visible = false;
            panel8.Controls.Clear(); lblY = 3;
            for (int i = (sayfa * 5 - 5); i < sayfa * 5 && i < rdb.Count; i++)
            {
                var item = rdb[i];
                string masaNo;
                string odeme = "Nakit";
                if (item.odemeTuru == 1) odeme = "Kart";
                if (item.masaNo.Contains("Ortak Masa"))
                    masaNo = "Ortak Masa";
                else masaNo = item.masaNo;
                string id = item.ID.ToString().Replace(" ", "_");
                Color c = Color.FromArgb(90, 90, 90);
                labelYap(new Size(164, 53), new Point(0, lblY), "lbl6_" + id, item.ID.ToString(), ContentAlignment.MiddleLeft, c);
                labelYap(new Size(100, 26), new Point(170, lblY), "lbl3_" + id, masaNo, ContentAlignment.BottomLeft, c);
                labelYap(new Size(100, 26), new Point(170, lblY + 27), "lbl33_" + id, (item.oturumSure.Hour > 0) ? item.oturumSure.Hour.ToString() + " saat" : item.oturumSure.Minute.ToString() + " dk", ContentAlignment.TopLeft, Color.Silver);
                labelYap(new Size(140, 53), new Point(276, lblY), "lbl4_" + id, item.kapatanIsim, ContentAlignment.MiddleLeft, c);
                labelYap(new Size(136, 26), new Point(422, lblY + 27), "lbl2_" + id, odeme, ContentAlignment.TopLeft, Color.Silver);
                labelYap(new Size(136, 26), new Point(422, lblY), "lbl5_" + id, "₺" + String.Format("{0:#,#.00}", item.masaTutar), ContentAlignment.BottomLeft, c);
                labelYap(new Size(53, 53), new Point(558, lblY), "lbl7_" + id, "Masayı Aç", ContentAlignment.MiddleLeft, Color.Red);
                lblY += 60;
                Panel cizgi = new Panel();
                //cizgi.BackColor = System.Drawing.ColorTranslator.FromHtml("#e81123");
                cizgi.BackColor = Color.Gainsboro;
                cizgi.Location = new Point(0, lblY - 4);
                cizgi.Name = "cizgi" + id;
                cizgi.Size = new Size(758, 1);
                this.panel8.Controls.Add(cizgi);
            }
            panel8.Visible = true;
        }
    }
}
