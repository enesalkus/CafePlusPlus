using KafePlusPlus2019;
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
    public partial class Baglanti : Form
    {
        public Baglanti()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Genel.conString = textBox1.Text + ",password=" + textBox2.Text;
            Genel.dbID = byte.Parse(numericUpDown1.Value.ToString());
            Kontrol.redisBilgi(textBox1.Text, textBox2.Text, numericUpDown1.Value.ToString());
            MessageBox.Show("Redis bağlantı bilgileriniz başarıyla tanımlandı.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void Baglanti_Load(object sender, EventArgs e)
        {
            textBox1.Text = Kontrol.redisBilgiKontrol().Split(';')[0];
            textBox2.Text = Kontrol.redisBilgiKontrol().Split(';')[1];
            numericUpDown1.Value = byte.Parse(Kontrol.redisBilgiKontrol().Split(';')[2]);
        }
    }
}
