using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KafePlusPlus2020.DB
{
    public class RaporDB
    {
        DateTime id, oturum_Sure;
        int kapatan_id;
        double masa_Tutar;
        byte odeme_Turu;
        string masa_No, masa_Icerik, kapatan_Isim;

        public DateTime ID
        {
            get { return id; }
            set { id = value; }
        }
        public string masaNo
        {
            get { return masa_No; }
            set { masa_No = value; }
        }
        public string masaIcerik
        {
            get { return masa_Icerik; }
            set { masa_Icerik = value; }
        }
        public string kapatanIsim
        {
            get { return kapatan_Isim; }
            set { kapatan_Isim = value; }
        }
        public int kapatanID
        {
            get { return kapatan_id; }
            set { kapatan_id = value; }
        }
        public double masaTutar
        {
            get { return masa_Tutar; }
            set { masa_Tutar = value; }
        }
        public DateTime oturumSure
        {
            get { return oturum_Sure; }
            set { oturum_Sure = value; }
        }
        public byte odemeTuru
        {
            get { return odeme_Turu; }
            set { odeme_Turu = value; }
        }

    }
}
