using KafePlusPlus2020;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KafePlusPlus2019
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 

        static void baslat()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Giris());
        }

        [STAThread]
        static void Main()
        {
            try
            {
                WebClient client = new WebClient();
                Uri url = new Uri("http://enesalkus.com/cpp_conn.html");
                string[] data = client.DownloadString(url).Split(';');
                if (Genel.surum != data[0])
                {
                    Genel.surumBilgi = false;
                    DialogResult dr = MessageBox.Show("CafePlusPlus için yeni bir güncelleme mevcut.\nGüncelleme yapmak ister misiniz?", "CafePlusPlus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr == DialogResult.Yes)
                    {
                        Process.Start(@"C:\Users\NS\source\repos\CafePlusPlus_Updater\CafePlusPlus_Updater\bin\Debug\CafePlusPlus_Updater.exe");
                        Application.Exit();
                    }
                    else
                    {
                        baslat();
                    }
                }
                else { Genel.surumBilgi = true; baslat(); }
            }
            catch { baslat(); }


        }
    }
}
