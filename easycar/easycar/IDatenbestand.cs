using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace easycar
{
    public interface IDatenbestand
    {
        List<string> GetStaedte();
        List<Fahrzeug> SucheFahrzeuge(string stadt);

        List<Buchung> GetBuchungenZuFahrzeug(int fahrzeugId);

        List<string> GetKundennamenZuFahrzeug(int fahrzeugId);
    }
}
