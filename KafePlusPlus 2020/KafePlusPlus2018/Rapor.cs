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

        float length = 0;
        int k = 0;
        static float user1 = 200;
        static float user2 = 200;
        static float user3 = 3200;
        static float user4 = 3200;
        float top = user1 + user2 + user3 + user4;

        float barwidth = 0, yuzde = 0;
        float barwidth2 = 0, yuzde2 = 0;
        float barwidth3 = 0, yuzde3 = 0;
        float barwidth4 = 0, yuzde4 = 0;
        private void Rapor_Load(object sender, EventArgs e)
        {

            length = panel3.Width;
            barwidth = (length / top * user1);
            yuzde = ((float)barwidth / (float)length * 100);

            barwidth2 = (length / top * user2);
            yuzde2 = ((float)barwidth2 / (float)length * 100);

            barwidth3 = (length / top * user3);
            yuzde3 = ((float)barwidth3 / (float)length * 100);

            barwidth4 = (length / top * user4);
            yuzde4 = ((float)barwidth4 / (float)length * 100);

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

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            k++;
            label11.Text = (int)yuzde + "%";
            label13.Text = (int)yuzde2 + "%";
            label16.Text = (int)yuzde3 + "%";
            label18.Text = (int)yuzde4 + "%";
            if (k < barwidth)
                panel4.Size = new Size(k, panel4.Height);
            if (k < barwidth2)
                panel6.Size = new Size(k, panel6.Height);
            if (k < barwidth3)
                panel11.Size = new Size(k, panel11.Height);
            if (k < barwidth4)
                panel14.Size = new Size(k, panel14.Height);
            else if(k > barwidth4 && k > barwidth3 && k > barwidth2 && k > barwidth) timer1.Enabled = false;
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



            foreach (var item in rapor)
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
