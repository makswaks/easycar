using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace easycar
{
    public class Program
    {
        //die konsolenanwendung zeigt alle Buchungen eines Fahrzeugs 
        //mit kundenname, Start- und Enddatum

        //in winforms sollen dieselben Daten später in Steuerelementen wie dgv angezeigt werden
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            IDatenbestand datenbank = new Fahrzeugdatenbank();
            IDatenbestand easyCarGenerator = new EasyCarGenerator(datenbank);

            Console.WriteLine("\nBuchungen für Fahrzeug mit ID 3:");

            var buchungen = easyCarGenerator.GetBuchungenZuFahrzeug(3);
            var kundennamen = easyCarGenerator.GetKundennamenZuFahrzeug(3);

            for (int i = 0; i < buchungen.Count; i++)
            {
                var buchung = buchungen[i];
                var kundenname = kundennamen[i];

                Console.WriteLine($"Kunde: {kundenname}, Start: {buchung.StartDatum.ToShortDateString()}, Ende: {buchung.EndDatum.ToShortDateString()}");
            }
            Console.ReadKey();
        }

    }    }
