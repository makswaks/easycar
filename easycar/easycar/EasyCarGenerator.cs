using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace easycar
{
    public class EasyCarGenerator : IDatenbestand
    {
        private IDatenbestand datenbestand;
            public EasyCarGenerator(IDatenbestand datenbestand)
            {
                this.datenbestand = datenbestand;
            }

            public List<string> GetStaedte()
            {
                return datenbestand.GetStaedte();
            }

            public List<Fahrzeug> SucheFahrzeuge(string stadt)
            {
                return datenbestand.SucheFahrzeuge(stadt);
            }

        public List<Buchung> GetBuchungenZuFahrzeug(int fahrzeugId)
        {
            return datenbestand.GetBuchungenZuFahrzeug(fahrzeugId);
        }

        public List<string> GetKundennamenZuFahrzeug(int fahrzeugId)
        {
            return datenbestand.GetKundennamenZuFahrzeug(fahrzeugId);
        }
    }

    }


