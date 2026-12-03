using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace easycar
{

    public class Fahrzeugdatenbank : IDatenbestand
    {
        private string connectionString = "server=localhost;port=3306;user=root;database=easycar_db";

        public List<string> GetStaedte()
        {
            List<string> staedte = new List<string>();
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                var query = "SELECT DISTINCT standort FROM fahrzeuge";
                using (var command = new MySqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        staedte.Add(reader.GetString("standort"));
                    }
                }
            }
            return staedte;
        }

        public List<Fahrzeug> SucheFahrzeuge(string stadt)
        {
            List<Fahrzeug> fahrzeuge = new List<Fahrzeug>();
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                var query = "SELECT * FROM fahrzeuge WHERE standort = @stadt";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@stadt", stadt);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            fahrzeuge.Add(new Fahrzeug
                            {
                                FahrzeugId = reader.GetInt32("fahrzeug_id"),
                                Marke = reader.GetString("marke"),
                                Modell = reader.GetString("modell"),
                                MietpreisProTag = reader.GetDouble("mietpreis_pro_tag"), 
                                Standort = reader.GetString("standort"),
                                Beschreibung = reader.GetString("beschreibung")
                            });
                        }
                    }
                }
            }

            return fahrzeuge;
        }

        public List<string> GetKundennamenZuFahrzeug(int fahrzeugId)
        {
            var kundennamen = new List<string>();

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                var query = @"
            SELECT k.name
            FROM Buchungen b
            JOIN Kunden k ON b.kunde_id = k.kunde_id
            WHERE b.fahrzeug_id = @fahrzeugId";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@fahrzeugId", fahrzeugId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            kundennamen.Add(reader.GetString("name"));
                        }
                    }
                }
            }

            return kundennamen;
        }
        public List<Buchung> GetBuchungenZuFahrzeug(int fahrzeugId)
        {
            var buchungen = new List<Buchung>();

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                var query = @"
        SELECT buchung_id, fahrzeug_id, start_datum, end_datum, kunde_id
        FROM Buchungen
        WHERE fahrzeug_id = @fahrzeugId";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@fahrzeugId", fahrzeugId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var buchung = new Buchung
                            {
                                BuchungId = reader.GetInt32("buchung_id"),
                                FahrzeugId = reader.GetInt32("fahrzeug_id"),
                                StartDatum = reader.GetDateTime("start_datum"),
                                EndDatum = reader.GetDateTime("end_datum"),
                                KundeID = reader.GetInt32("kunde_id")
                            };

                            buchungen.Add(buchung);
                        }
                    }
                }
            }

            return buchungen;
        }
    }
}
