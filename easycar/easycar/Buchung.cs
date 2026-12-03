using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace easycar
{
    internal class Buchung
    {
        private int buchungId;
        private int fahrzeugId;
        private int kundenId;
        private DateTime startDatum;
        private DateTime endDatum;
        private double gesamtPreis;

        public Buchung(int buchungId, int fahrzeugId, int kundenId, DateTime startDatum, DateTime endDatum, double gesamtPreis)
        {
            this.BuchungId = buchungId;
            this.FahrzeugId = fahrzeugId;
            this.KundenId = kundenId;
            this.StartDatum = startDatum;
            this.EndDatum = endDatum;
            this.GesamtPreis = gesamtPreis;
        }

        public int BuchungId { get => buchungId; set => buchungId = value; }
        public int FahrzeugId { get => fahrzeugId; set => fahrzeugId = value; }
        public int KundenId { get => kundenId; set => kundenId = value; }
        public DateTime StartDatum { get => startDatum; set => startDatum = value; }
        public DateTime EndDatum { get => endDatum; set => endDatum = value; }
        public double GesamtPreis { get => gesamtPreis; set => gesamtPreis = value; }
    }
}
