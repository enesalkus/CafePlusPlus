using KafePlusPlus2019;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KafePlusPlus2020
{
    public class Fonksiyon
    {
        static readonly ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(Genel.conString);
        public static IDatabase bag = muxer.GetDatabase(Genel.dbID);

        public static void omAyir(string masa)
        {
            bag.HashDelete("Masalar", Genel.MasaNo);
            string[] masalar = masa.Replace("Ortak Masa (", "").Replace(")", "").Split(',');
            for (int i = 0; i < masalar.Length; i++)
            {
                bag.HashSet("Masalar", "Masa " + masalar[i], ";;;");
            }
        }
    }
}
