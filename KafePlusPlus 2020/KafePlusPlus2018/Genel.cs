using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KafePlusPlus2019
{
    class Genel
    {
        public static string Isletme = "CafePlusPlus";
        public static string Sifre = "4444";
        public static string AdSoyad = "CafePlusPlus";
        public static string MasaNo = "Masa 1";
        public static string Prefix = "CafePlusPlus";
        public static string Web = "www.enesalkus.com";
        public static int AdisyonMM = 58;
        public static string Tel = "0 (539) 311 88 42";
        public static string Reklam = Prefix + "    ●    " + Web + "    ●    " + Tel;
        public static string Destek = "\nTeknik destek almanız önerilir.";
        public static string Baglanti = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=|DataDirectory|\\Veri.mdb";
        public static string Ayarlar = Application.StartupPath + "\\ayarlar.xml";
        //185.255.93.52 127.0.0.1
        public static string conString = "127.0.0.1:6379,password=";
        public static byte dbID = 1;
        public static string surum = "290721_cpp23423";
        public static bool surumBilgi = true;
    }
}
