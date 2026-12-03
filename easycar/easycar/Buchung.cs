using System;

public class Buchung
{
    private int buchungId;
    private int fahrzeugId;
    private int kundeId;
    private DateTime startDatum;
    private DateTime endDatum;
    private double? gesamtPreis;                                   // ? hier

    public Buchung(int buchungId, int fahrzeugId, int kundeId, DateTime startDatum, DateTime endDatum, double? gesamtPreis = null)                     // = null hier
    {
        this.BuchungId = buchungId;
        this.FahrzeugId = fahrzeugId;
        this.KundeId = kundeId;
        this.StartDatum = startDatum;
        this.EndDatum = endDatum;
        this.GesamtPreis = gesamtPreis;
    }

    public int BuchungId { get => buchungId; set => buchungId = value; }
    public int FahrzeugId { get => fahrzeugId; set => fahrzeugId = value; }
    public int KundeId { get => kundeId; set => kundeId = value; }
    public DateTime StartDatum { get => startDatum; set => startDatum = value; }
    public DateTime EndDatum { get => endDatum; set => endDatum = value; }
    public double? GesamtPreis { get => gesamtPreis; set => gesamtPreis = value; }   // ? hier
}