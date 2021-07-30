using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace KafePlusPlus2019
{
    public class Kontrol
    {
        public static XmlDocument veri = new XmlDocument();

        public static void xmlOlustur()
        {
            XmlTextWriter ayarlar = new XmlTextWriter(Genel.Ayarlar, System.Text.UTF8Encoding.UTF8);
            ayarlar.Formatting = Formatting.Indented;
            ayarlar.WriteStartDocument();
            ayarlar.WriteComment("CafePlusPlus by Enes Alkuş");
            ayarlar.WriteStartElement("Ayarlar"); ayarlar.WriteStartElement("GenelAyarlar");
            ayarlar.WriteElementString("KafeAdi", "CafePlusPlus");
            ayarlar.WriteElementString("KafeIsim", "CafePlusPlus");
            ayarlar.WriteElementString("KafeLogo", "");
            ayarlar.WriteElementString("KafeLogoYol", @"C:\");
            ayarlar.WriteElementString("MasaBoyutlari", "x72");
            ayarlar.WriteElementString("AracCubugu", "On");
            ayarlar.WriteElementString("SifresizMasa", "Off");
            ayarlar.WriteElementString("EkranKlavyesi", "On");
            ayarlar.WriteElementString("UrunIkonlari", "On");
            ayarlar.WriteElementString("UyariSuresi", "20 dakika");
            ayarlar.WriteElementString("RedisIP", "127.0.0.1:6379");
            ayarlar.WriteElementString("RedisSifre", "enes123");
            ayarlar.WriteElementString("RedisID", "1");
            ayarlar.WriteElementString("Surum", "29072021_cpp");
            ayarlar.WriteEndElement(); ayarlar.WriteEndElement();
            ayarlar.WriteEndDocument(); ayarlar.Close();
        }

        public static bool ekranKlavyesiKontrol()
        {
            bool durum = false;
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try { veri.Load(Genel.Ayarlar);
                XmlNodeList liste = veri.GetElementsByTagName("EkranKlavyesi");
                if (liste[0].InnerXml == "Off") durum = false;
                else durum = true;
            } catch { xmlOlustur(); }
            return durum;
        }

        public static string surumKontrol()
        {
            string bilgi = "";
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try
            {
                veri.Load(Genel.Ayarlar);
                XmlNodeList liste = veri.GetElementsByTagName("Surum");
                bilgi = liste[0].InnerXml;
            }
            catch { xmlOlustur(); }
            return bilgi;
        }

        public static string redisBilgiKontrol()
        {
            string bilgi = "";
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try
            {
                veri.Load(Genel.Ayarlar);
                XmlNodeList liste = veri.GetElementsByTagName("RedisIP");
                XmlNodeList liste2 = veri.GetElementsByTagName("RedisSifre");
                XmlNodeList liste3 = veri.GetElementsByTagName("RedisID");
                bilgi = liste[0].InnerXml + ";" + liste2[0].InnerXml + ";" + liste3[0].InnerXml;
            }
            catch { xmlOlustur(); }
            return bilgi;
        }

        public static bool urunIkonlariKontrol()
        {
            bool durum = false;
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try
            {
                veri.Load(Genel.Ayarlar);
                XmlNodeList liste = veri.GetElementsByTagName("UrunIkonlari");
                if (liste[0].InnerXml == "Off") durum = false;
                else durum = true;
            }
            catch { xmlOlustur(); }
            return durum;
        }
        public static bool aracCubuguKontrol()
        {
            bool durum = false;
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur(); try {
                veri.Load(Genel.Ayarlar);
                XmlNodeList liste = veri.GetElementsByTagName("AracCubugu");
                if (liste[0].InnerXml == "Off") durum = false;
                else durum = true;
            } catch { xmlOlustur(); }
            return durum;
        }
        public static bool sifresizMasaKontrol()
        {
            bool durum = false;
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur(); try
            {
                veri.Load(Genel.Ayarlar);
                XmlNodeList liste = veri.GetElementsByTagName("SifresizMasa");
                if (liste[0].InnerXml == "Off") durum = false;
                else durum = true;
            }
            catch { xmlOlustur(); }
            return durum;
        }
        public static string kafeIsimKontrol()
        {
            string isim = null;
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try { veri.Load(Genel.Ayarlar);
                XmlNodeList liste = veri.GetElementsByTagName("KafeAdi");
                if (liste[0].InnerXml != "") isim = liste[0].InnerXml;
            } catch { xmlOlustur(); }
            return isim;
        }
        public static string kafeLogoKontrol()
        {
            string logo = null; if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try { veri.Load(Genel.Ayarlar);
                XmlNodeList liste = veri.GetElementsByTagName("KafeLogo");
                if (liste[0].InnerXml != "") logo = liste[0].InnerXml;
            } catch { xmlOlustur(); }
            return logo;
        }
        public static string masaBoyutKontrol()
        {
            string boyut = "x72"; if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try { veri.Load(Genel.Ayarlar);
                XmlNodeList liste = veri.GetElementsByTagName("MasaBoyutlari");
                if (liste[0].InnerXml != "") boyut = liste[0].InnerXml;
            } catch { xmlOlustur(); }
            return boyut;
        }
        public static string uyariSuresiKontrol()
        {
            string sure = "20 dakika"; if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try { veri.Load(Genel.Ayarlar);
                XmlNodeList liste = veri.GetElementsByTagName("UyariSuresi");
                if (liste[0].InnerXml != "") sure = liste[0].InnerXml;
            } catch { xmlOlustur(); }
            return sure;
        }
        public static void aracCubugu(bool durum)
        {
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try {
                XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar")) {
                    if (durum == true)
                        cell.Element("AracCubugu").Value = "On";
                    else if (durum == false)
                        cell.Element("AracCubugu").Value = "Off";
                } doc.Save(Genel.Ayarlar);
            } catch { xmlOlustur(); }
        }
        public static void sifresizMasa(bool durum)
        {
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try
            {
                XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar"))
                {
                    if (durum == true)
                        cell.Element("SifresizMasa").Value = "On";
                    else if (durum == false)
                        cell.Element("SifresizMasa").Value = "Off";
                }
                doc.Save(Genel.Ayarlar);
            }
            catch { xmlOlustur(); }
        }
        public static void ekranKlavyesi(bool durum)
        {
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur(); try {
                XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar")) {
                    if (durum == true)
                        cell.Element("EkranKlavyesi").Value = "On";
                    else if (durum == false)
                        cell.Element("EkranKlavyesi").Value = "Off";
                } doc.Save(Genel.Ayarlar);
            } catch { xmlOlustur(); }
        }

        public static void redisBilgi(string ip, string sifre, string dbid)
        {
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur(); try
            {
                XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar"))
                {
                    cell.Element("RedisIP").Value = ip;
                    cell.Element("RedisSifre").Value = sifre;
                    cell.Element("RedisID").Value = dbid;
                }
                doc.Save(Genel.Ayarlar);
            }
            catch { xmlOlustur(); }
        }

        public static void surumBilgi(string surum)
        {
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur(); try
            {
                XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar"))
                {
                    cell.Element("RedisIP").Value = surum;
                }
                doc.Save(Genel.Ayarlar);
            }
            catch { xmlOlustur(); }
        }

        public static void urunIkonlari(bool durum)
        {
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try
            {
                XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar"))
                {
                    if (durum == true)
                        cell.Element("UrunIkonlari").Value = "On";
                    else if (durum == false)
                        cell.Element("UrunIkonlari").Value = "Off";
                }
                doc.Save(Genel.Ayarlar);
            }
            catch { xmlOlustur(); }
        }
        public static void kafeIsim(bool durum)
        {
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try {
                XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar")) {
                    if (durum == true)
                        cell.Element("KafeAdi").Value = cell.Element("KafeIsim").Value;
                    else if (durum == false)
                        cell.Element("KafeAdi").Value = "";
                } doc.Save(Genel.Ayarlar);
            } catch { xmlOlustur(); }
        }
        public static void kafeLogo(bool durum)
        {
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur(); try {
                XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar")) {
                    if (durum == true)
                        cell.Element("KafeLogo").Value = cell.Element("KafeLogoYol").Value;
                    else if (durum == false)
                        cell.Element("KafeLogo").Value = "";
                } doc.Save(Genel.Ayarlar);
            } catch { xmlOlustur(); }
        }
        public static void masaBoyut(string boyut)
        {
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try { XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar"))
                { cell.Element("MasaBoyutlari").Value = boyut; }
                doc.Save(Genel.Ayarlar);
            } catch { xmlOlustur(); }
        }
        public static void uyariSuresi(string sure)
        {
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try { XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar"))
                { cell.Element("UyariSuresi").Value = sure; }
                doc.Save(Genel.Ayarlar);
            } catch { xmlOlustur(); }
        }
        public static void kafeLogoYolSec(string yol)
        {
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur(); try {
                XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar")) {
                    cell.Element("KafeLogoYol").Value = yol;
                } doc.Save(Genel.Ayarlar);
            } catch { xmlOlustur(); }
        }
        public static void kafeIsimSec(string isim)
        {
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur(); try {
                XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar")) {
                    cell.Element("KafeIsim").Value = isim;
                } doc.Save(Genel.Ayarlar);
            } catch { xmlOlustur(); }
        }

        public static string kafeIsimCek()
        {
            string durum = "KafePlusPlus";
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur();
            try {
                XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar")) {
                    durum = cell.Element("KafeIsim").Value;
                } doc.Save(Genel.Ayarlar);
            } catch { xmlOlustur(); }
            return durum;
        }
        public static string kafeLogoYolCek()
        {
            string durum = @"C:\";
            if (!(File.Exists(Genel.Ayarlar))) xmlOlustur(); try {
                XDocument doc = XDocument.Load(Genel.Ayarlar);
                foreach (XElement cell in doc.Element("Ayarlar").Elements("GenelAyarlar")) {
                    durum = cell.Element("KafeLogoYol").Value;
                } doc.Save(Genel.Ayarlar);
            } catch { xmlOlustur(); }
            return durum;
        }
    }
}
