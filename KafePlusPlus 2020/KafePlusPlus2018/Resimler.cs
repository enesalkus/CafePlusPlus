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
    public partial class Resimler : Form
    {
        public Resimler()
        {
            InitializeComponent();
        }

        static readonly ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(Genel.conString);
        IDatabase bag = muxer.GetDatabase(Genel.dbID);
        private void Resimler_Load(object sender, EventArgs e)
        {
            foreach (var item in bag.HashGetAll("Resimler"))
            {
                try
                {
                    var img = Image.FromStream(new MemoryStream(Convert.FromBase64String(item.Value)));
                    ResimListesi1.Images.Add(item.Name, img);
                }
                catch { }
            }
            ArrayList s = new ArrayList();
            foreach (var item in bag.HashGetAll("Resimler"))
            { s.Add(item.Name); }
            s.Sort();
            for (int i = 0; i < s.Count; i++)
            {
                listView1.Items.Add(s[i].ToString());
                listView1.Items[listView1.Items.Count - 1].ImageKey = s[i].ToString();
            }
        }

        private void Resimler_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
                secilenResim = "";
            this.Close();
        }
        public static string secilenResim = "";
        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            secilenResim = listView1.FocusedItem.Text;
            this.Close();
        }
    }
}
