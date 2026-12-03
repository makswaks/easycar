using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace easycar
{
    public class Fahrzeug
    {
        public int FahrzeugId { get; set; }
        public string Marke { get; set; }
        public string Modell { get; set; }
        public double MietpreisProTag { get; set; }
        public string Standort { get; set; }
        public string Beschreibung { get; set; }
    }
}
