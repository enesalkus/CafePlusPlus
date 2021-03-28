using KafePlusPlus2019;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KafePlusPlus2020
{
    public partial class Sifre : Form
    {
        public Sifre()
        {
            InitializeComponent();
        }
        static readonly ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(Genel.conString);
        IDatabase bag = muxer.GetDatabase(Genel.dbID);
        private void kutu_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox p = (PictureBox)sender;
            if (p.Tag.ToString() == "Kutu1") Kutu1.Image = KutuResimleri.Images[1];
            else if (p.Tag.ToString() == "Kutu2") Kutu2.Image = KutuResimleri.Images[1];
            else if (p.Tag.ToString() == "Kutu3") Kutu3.Image = KutuResimleri.Images[1];
            else if (p.Tag.ToString() == "Kutu4") Kutu4.Image = KutuResimleri.Images[1];
        }
        private void kutu_MouseUp(object sender, MouseEventArgs e)
        {

            if (SifreOnizlemesi.Text.Length < 4)
            {
                PictureBox p = (PictureBox)sender;
                string numara = "";
                if (p.Tag.ToString() == "Kutu1") { Kutu1.Image = KutuResimleri.Images[0]; numara = "1"; }
                else if (p.Tag.ToString() == "Kutu2") { Kutu2.Image = KutuResimleri.Images[0]; numara = "2"; }
                else if (p.Tag.ToString() == "Kutu3") { Kutu3.Image = KutuResimleri.Images[0]; numara = "3"; }
                else if (p.Tag.ToString() == "Kutu4") { Kutu4.Image = KutuResimleri.Images[0]; numara = "4"; }
                SifreOnizlemesi.Text += numara;
                if (SifreOnizlemesi.Text.Length > 4)
                {
                    SifreOnizlemesi.Text = "";
                }
            }
            else SifreOnizlemesi.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            RedisValue rv = bag.HashGet("Yonetim", SifreOnizlemesi.Text);
            if (rv.HasValue)
            {
                AnaMenu.kul_id = SifreOnizlemesi.Text;
                AnaMenu.kul_isim = rv.ToString().Split(';')[0];
                this.Close();
            }
            else
                MessageBox.Show("Bu ID'ye kayıtlı herhangi bir kullanıcı bulunamadı.", this.Text,MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
