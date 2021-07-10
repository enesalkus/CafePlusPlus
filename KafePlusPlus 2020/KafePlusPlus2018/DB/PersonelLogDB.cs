using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KafePlusPlus2020.DB
{
    class PersonelLogDB
    {
        DateTime id;
        string personel, masa, islem;

        public DateTime ID
        {
            get { return id; }
            set { id = value; }
        }
        public string Personel
        {
            get { return personel; }
            set { personel = value; }
        }
        public string Masa
        {
            get { return masa; }
            set { masa = value; }
        }
        public string Islem
        {
            get { return islem; }
            set { islem = value; }
        }
    }
}
