using KafePlusPlus2020;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KafePlusPlus2019
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            /*bool izin = false;
            MySqlConnection cnn = new MySqlConnection(MySQL.conString);
            cnn.Open();
            MySqlCommand cmd = new MySqlCommand("Select * From kafeizin", cnn);
            MySqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr["izin"].ToString() == "kafe" && dr["sorgu"].ToString() == "1")
                {
                    izin = true;
                }
            }
            cnn.Close();
            if (izin == true)
            {*/
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Giris());
            /*}
            else
            {
                MessageBox.Show("Demo süreniz dolmuştur, devam edebilmek için iletişime geçiniz.", Genel.Prefix, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }*/
        }
    }
}
