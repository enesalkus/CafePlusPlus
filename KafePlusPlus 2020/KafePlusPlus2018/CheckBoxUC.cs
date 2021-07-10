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
    public partial class CheckBoxUC : UserControl
    {
        public CheckBoxUC()
        {
            InitializeComponent();
        }

        bool chck = false;
        public bool Secim
        {
            get { return chck; }
            set
            { chck = value; if (value) pictureBox1.Image = ımageList1.Images[0]; else pictureBox1.Image = ımageList1.Images[1]; }
        }

        public string Yazi
        {
            get { return label1.Text; }
            set { label1.Text = value; }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            if (this.Secim) this.Secim = false;
            else this.Secim = true;
        }
    }
}
