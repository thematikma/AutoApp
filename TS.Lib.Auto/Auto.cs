using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TS.AutoLib
{
    [Serializable()]
    public class Auto : DomainObject
    {
        public enum enumPolsterung
        {
            Leder,
            Alcantara,
            Stoff
        }

        public string Marke { get; set; }
        public string Modell { get; set; }
        public double Preis { get; set; }
        public double Provision { get; set; }
        public int Alter { get; set; }
        public enumPolsterung Polsterung { get; set; }
        public bool Ganzjahresreifen { get; set; }
        
    }
}
