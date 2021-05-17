using KafePlusPlus2019;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KafePlusPlus2020
{
    public class Adisyon
    {

        public static Font printFont;

        private static string donustur(string icerik)
        {
            string[] veri = icerik.Split(';');
            int max = 27; string sonuc = veri[0];
            if (veri[0].Contains("@") && veri.Length == 1)
            {
                veri[0] = veri[0].Replace("@", "");
                int bas = (max / 2) - (veri[0].Length / 2);
                sonuc = string.Format("{0, " + bas * -1 + "}{1, " + bas * -1 + "}", "", veri[0]);
            }
            else if (veri[0] == "-" && veri.Length == 1)
            {
                sonuc = "";
                for (int i = 0; i < max; i++)
                { sonuc += "-"; }
            }
            else if (veri.Length == 3)
            {
                if (veri[0].Length > (max/2)-1)
                {
                    if (veri[0].Contains(" "))
                    {
                        string bir = veri[0].Split(' ')[0];
                        string iki = veri[0].Replace(bir + " ", "");
                        veri[0] = bir.Substring(0, 1) + ".";
                        if (iki.Length > 9)
                            veri[0] += " " + iki.Substring(0, 9) + ".";
                        else veri[0] += " " + iki;
                    }
                    else veri[0] = veri[0].Substring(0, 9) + ".";
                }
                int ik = max - (veri[0].Length + veri[1].Length);
                string bosluk = " ", bosluk2 = " ";
                for (int i = 0; i < ((max/2) - veri[0].Length); i++)
                {
                    bosluk2 += " ";
                }
                string isimadet = veri[0] + bosluk2 + veri[1];
                for (int i = 0; i < max - 1 - isimadet.Length - veri[2].Length; i++)
                { bosluk += " "; }
                string uzunluk = veri[0] + bosluk2 + veri[1] + bosluk + veri[2];
                if (uzunluk.Length > max+3) sonuc = "hata.";
                else sonuc = uzunluk;
            }
            return sonuc;
        }

        // The PrintPage event is raised for each page to be printed.
        public static void pd_PrintPage(object sender, PrintPageEventArgs ev)
        {
            float linesPerPage = 0;
            float yPos = 0;
            int count = 1;
            string line = null;

            // Calculate the number of lines per page.
            linesPerPage = ev.MarginBounds.Height / printFont.GetHeight(ev.Graphics);

            // Print each line of the file.
            //while (count < linesPerPage && (hesap.Keys != null))
            //{
            //    yPos = (count * printFont.GetHeight(ev.Graphics));
            //    ArrayList liste = new ArrayList();
            //    string[] yeni = line.Split('^');
            //    foreach (string item in yeni) { liste.Add(item); }
            //    ev.Graphics.DrawString(donustur(liste), printFont, Brushes.Black, 0, yPos, new StringFormat());
            //    count++;
            //}

            count++;
            ev.Graphics.DrawString(donustur("@CafePlusPlus"), printFont, Brushes.Black, 0, yPos, new StringFormat());
            yPos = (count * printFont.GetHeight(ev.Graphics));
            ev.Graphics.DrawString(donustur("@" + Genel.MasaNo), printFont, Brushes.Black, 0, yPos, new StringFormat());
            count++;
            yPos = (count * printFont.GetHeight(ev.Graphics));
            ev.Graphics.DrawString(donustur("-"), printFont, Brushes.Black, 0, yPos, new StringFormat());
            count++;
            foreach (var item in Masa.hesap)
            {
                yPos = (count * printFont.GetHeight(ev.Graphics));
                ev.Graphics.DrawString(donustur(item.ToString().Split(';')[0] + ";" + item.ToString().Split(';')[1] + ";" + String.Format("{0:#,#.00}", float.Parse(item.ToString().Split(';')[2])) + "₺"), printFont, Brushes.Black, 0, yPos, new StringFormat());
                count++;
            }
            yPos = (count * printFont.GetHeight(ev.Graphics));
            ev.Graphics.DrawString(donustur("-"), printFont, Brushes.Black, 0, yPos, new StringFormat());
            count++;
            yPos = (count * printFont.GetHeight(ev.Graphics));
            ev.Graphics.DrawString(" ", printFont, Brushes.Black, 0, yPos, new StringFormat());
            count++;
            yPos = (count * printFont.GetHeight(ev.Graphics));
            ev.Graphics.DrawString(" ", printFont, Brushes.Black, 0, yPos, new StringFormat());
            count++;
            yPos = (count * printFont.GetHeight(ev.Graphics));
            ev.Graphics.DrawString(donustur("@Yine bekleriz.."), printFont, Brushes.Black, 0, yPos, new StringFormat());
            // If more lines exist, print another page.
            if (line != null) ev.HasMorePages = true;
            else ev.HasMorePages = false;
        }

    }
}
