using Domen;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics;

namespace DbBroker
{
    public class Broker
    {
        DbConnection connection;

        // singleton
        private static Broker instance;

        private Broker()
        {
            connection = new DbConnection();
        }

        public static Broker Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Broker();
                }
                return instance;
            }
        }

        /*
        
        SALA

        */


        public List<Sala> VratiSveSale()
        {
            List<Sala> lista = new List<Sala>();

            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"SELECT ID, Naziv, Kapacitet 
                            FROM api_konferencija.SALA
                            ORDER BY Naziv";

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Sala
                    {
                        Id = (int)reader["ID"],
                        Naziv = reader["Naziv"].ToString(),
                        Kapacitet = (int)reader["Kapacitet"]
                    });
                }

                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        public void SacuvajSalu(Sala s)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.UbaciSalu";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Naziv", s.Naziv);
                cmd.Parameters.AddWithValue("@Kapacitet", s.Kapacitet);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        public void IzmeniSalu(Sala s)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.PromeniSalu";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", s.Id);
                cmd.Parameters.AddWithValue("@Naziv", s.Naziv);
                cmd.Parameters.AddWithValue("@Kapacitet", s.Kapacitet);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        public void ObrisiSalu(int id)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.IzbaciSalu";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", id);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        /*

        KARTE

        */

        public List<Karta> VratiSveKarte()
        {
            List<Karta> lista = new List<Karta>();

            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"SELECT ID, Vrsta, Cena
                    FROM api_konferencija.KARTA
                    ORDER BY ID";

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Karta
                    {
                        Id = (int)reader["ID"],
                        VrstaKarte = MapirajVrstuKarteIzBaze(reader["Vrsta"].ToString()),
                        Cena = (decimal)reader["Cena"]
                    });
                }

                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void SacuvajKartu(Karta k)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.UbaciKartu";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Vrsta", MapirajVrstuKarteZaBazu(k.VrstaKarte));
                cmd.Parameters.AddWithValue("@Cena", k.Cena);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void IzmeniKartu(Karta k)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.PromeniKartu";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", k.Id);
                cmd.Parameters.AddWithValue("@Vrsta", MapirajVrstuKarteZaBazu(k.VrstaKarte));
                cmd.Parameters.AddWithValue("@Cena", k.Cena);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void ObrisiKartu(int id)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.IzbaciKartu";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", id);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        private VrstaKarte MapirajVrstuKarteIzBaze(string vrsta)
        {
            return vrsta switch
            {
                "VIP" => VrstaKarte.VIP,
                "Стандардна" => VrstaKarte.Standardna,
                "Пакет" => VrstaKarte.Paket,
                _ => throw new Exception("Nepoznata vrsta karte u bazi.")
            };
        }
        private string MapirajVrstuKarteZaBazu(VrstaKarte vrsta)
        {
            return vrsta switch
            {
                VrstaKarte.VIP => "VIP",
                VrstaKarte.Standardna => "Стандардна",
                VrstaKarte.Paket => "Пакет",
                _ => throw new Exception("Nepoznata vrsta karte.")
            };
        }

        /*
         
         MESTO
         
         */

        public List<Mesto> VratiSvaMesta()
        {
            List<Mesto> lista = new List<Mesto>();

            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"SELECT ID, PTT, Naziv FROM api_konferencija.MESTO ORDER BY Naziv";

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Mesto
                    {
                        Id = (int)reader["ID"],
                        PTT = (int)reader["PTT"],
                        Naziv = reader["Naziv"].ToString()
                    });
                }

                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void SacuvajMesto(Mesto m)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.UbaciMesto";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@PTT", m.PTT);
                cmd.Parameters.AddWithValue("@Naziv", m.Naziv);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void IzmeniMesto(Mesto m)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.PromeniMesto";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", m.Id);
                cmd.Parameters.AddWithValue("@PTT", m.PTT);
                cmd.Parameters.AddWithValue("@Naziv", m.Naziv);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void ObrisiMesto(int id)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.IzbaciMesto";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", id);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        /*

         PREDAVANJE

        */

        public List<Predavanje> VratiSvaPredavanja()
        {
            List<Predavanje> lista = new List<Predavanje>();

            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"
            SELECT 
                [ID],
                [Назив],
                [Датум],
                [Време],
                [ID сале],
                [Сала],
                [Капацитет сале]
            FROM api_konferencija.PREDAVANJE
            ORDER BY [Датум], [Време], [ID]";

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Predavanje
                    {
                        Id = (int)reader["ID"],
                        Naziv = reader["Назив"].ToString(),
                        Datum = (DateTime)reader["Датум"],
                        Vreme = (TimeSpan)reader["Време"],
                        Sala = new Sala
                        {
                            Id = (int)reader["ID сале"],
                            Naziv = reader["Сала"].ToString(),
                            Kapacitet = (int)reader["Капацитет сале"]
                        }
                    });
                }

                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void SacuvajPredavanje(Predavanje p)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.UbaciPredavanje";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Naziv", p.Naziv);
                cmd.Parameters.AddWithValue("@Datum", p.Datum.Date);
                cmd.Parameters.AddWithValue("@Vreme", p.Vreme);
                cmd.Parameters.AddWithValue("@IDSala", p.Sala.Id);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void IzmeniPredavanje(Predavanje p)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.PromeniPredavanje";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", p.Id);
                cmd.Parameters.AddWithValue("@Naziv", p.Naziv);
                cmd.Parameters.AddWithValue("@Datum", p.Datum.Date);
                cmd.Parameters.AddWithValue("@Vreme", p.Vreme);
                cmd.Parameters.AddWithValue("@IDSala", p.Sala.Id);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void ObrisiPredavanje(int id)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.IzbaciPredavanje";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", id);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        /*
         
            STAVKA AGENDE 

         */

        private VrstaAgende MapirajVrstuAgendeIzBaze(string vrsta)
        {
            return vrsta switch
            {
                "Увод" => VrstaAgende.Uvod,
                "Предавање" => VrstaAgende.Predavanje,
                "Дискусија" => VrstaAgende.Diskusija,
                "Пауза" => VrstaAgende.Pauza,
                "Закључак" => VrstaAgende.Zakljucak,
                _ => throw new Exception("Nepoznata vrsta agende.")
            };
        }
        private string MapirajVrstuAgendeZaBazu(VrstaAgende vrsta)
        {
            return vrsta switch
            {
                VrstaAgende.Uvod => "Увод",
                VrstaAgende.Predavanje => "Предавање",
                VrstaAgende.Diskusija => "Дискусија",
                VrstaAgende.Pauza => "Пауза",
                VrstaAgende.Zakljucak => "Закључак",
                _ => throw new Exception("Nepoznata vrsta agende.")
            };
        }

        public List<StavkaAgende> VratiSveStavkeAgendeZaPredavanje(int idPredavanja)
        {
            List<StavkaAgende> lista = new List<StavkaAgende>();

            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"
            SELECT 
                [ID предавања],
                [Редни број],
                [Врста],
                [Трајање]
            FROM api_konferencija.STAVKA_AGENDE
            WHERE [ID предавања] = @IDPredavanja
            ORDER BY [Редни број]";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@IDPredavanja", idPredavanja);

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new StavkaAgende
                    {
                        IdPredavanja = (int)reader["ID предавања"],
                        Rb = (int)reader["Редни број"],
                        VrstaAgende = MapirajVrstuAgendeIzBaze(reader["Врста"].ToString()),
                        Trajanje = (int)reader["Трајање"]
                    });
                }

                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void SacuvajStavkuAgende(StavkaAgende sa)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.UbaciStavkuAgende";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@IDPredavanje", sa.IdPredavanja);
                cmd.Parameters.AddWithValue("@Rb", sa.Rb);
                cmd.Parameters.AddWithValue("@Vrsta", MapirajVrstuAgendeZaBazu(sa.VrstaAgende));
                cmd.Parameters.AddWithValue("@Trajanje", sa.Trajanje);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void IzmeniStavkuAgende(StavkaAgende sa)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.PromeniStavkuAgende";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@IDPredavanje", sa.IdPredavanja);
                cmd.Parameters.AddWithValue("@Rb", sa.Rb);
                cmd.Parameters.AddWithValue("@Vrsta", MapirajVrstuAgendeZaBazu(sa.VrstaAgende));
                cmd.Parameters.AddWithValue("@Trajanje", sa.Trajanje);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void ObrisiStavkuAgende(int idPredavanja, int rb)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.IzbaciStavkuAgende";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@IDPredavanje", idPredavanja);
                cmd.Parameters.AddWithValue("@Rb", rb);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        /*

            PRIJAVA

        */

        public List<Prijava> VratiSvePrijave()
        {
            List<Prijava> lista = new List<Prijava>();

            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"
            SELECT
                [ID учесника],
                [Учесник],
                [Имејл],
                [ID предавања],
                [Предавање],
                [Датум предавања],
                [Време предавања],
                [ID карте],
                [Врста карте],
                [Цена карте],
                [Датум пријаве]
            FROM api_konferencija.PRIJAVA
            ORDER BY [Датум пријаве] DESC";

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string vrstaKarte = reader["Врста карте"].ToString();

                    lista.Add(new Prijava
                    {
                        Ucesnik = new Ucesnik
                        {
                            Id = (int)reader["ID учесника"],
                            Email = reader["Имејл"].ToString()
                        },
                        Predavanje = new Predavanje
                        {
                            Id = (int)reader["ID предавања"],
                            Naziv = reader["Предавање"].ToString(),
                            Datum = (DateTime)reader["Датум предавања"],
                            Vreme = (TimeSpan)reader["Време предавања"]
                        },
                        Karta = new Karta
                        {
                            Id = (int)reader["ID карте"],
                            VrstaKarte = MapirajVrstuKarteIzBaze(vrstaKarte),
                            Cena = (decimal)reader["Цена карте"]
                        },
                        Datum = (DateTime)reader["Датум пријаве"]
                    });
                }

                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public List<Prijava> VratiPrijaveZaPredavanje(int idPredavanja)
        {
            List<Prijava> lista = new List<Prijava>();

            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"
        SELECT
            [ID учесника],
            [Учесник],
            [Имејл],
            [ID предавања],
            [Предавање],
            [Датум предавања],
            [Време предавања],
            [ID карте],
            [Врста карте],
            [Цена карте],
            [Датум пријаве]
        FROM api_konferencija.PRIJAVA
        WHERE [ID предавања] = @IDPredavanja
        ORDER BY [Датум пријаве] DESC";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@IDPredavanja", idPredavanja);

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string vrstaKarte = reader["Врста карте"].ToString();

                    lista.Add(new Prijava
                    {
                        Ucesnik = new Ucesnik
                        {
                            Id = (int)reader["ID учесника"],
                            Email = reader["Имејл"].ToString()
                        },
                        Predavanje = new Predavanje
                        {
                            Id = (int)reader["ID предавања"],
                            Naziv = reader["Предавање"].ToString(),
                            Datum = (DateTime)reader["Датум предавања"],
                            Vreme = (TimeSpan)reader["Време предавања"]
                        },
                        Karta = new Karta
                        {
                            Id = (int)reader["ID карте"],
                            VrstaKarte = MapirajVrstuKarteIzBaze(vrstaKarte),
                            Cena = (decimal)reader["Цена карте"]
                        },
                        Datum = (DateTime)reader["Датум пријаве"]
                    });
                }

                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void SacuvajPrijavu(Prijava p)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.UbaciPrijavu";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@IDUcesnik", p.Ucesnik.Id);
                cmd.Parameters.AddWithValue("@IDPredavanje", p.Predavanje.Id);
                cmd.Parameters.AddWithValue("@IDKarta", p.Karta.Id);
                cmd.Parameters.AddWithValue("@Datum", p.Datum);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void ObrisiPrijavu(int idUcesnik, int idPredavanje, DateTime datum)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.IzbaciPrijavu";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@IDUcesnik", idUcesnik);
                cmd.Parameters.AddWithValue("@IDPredavanje", idPredavanje);
                cmd.Parameters.AddWithValue("@Datum", datum);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }


        /*

            UCESNIK

        */

        public List<object> VratiSveUcesnike()
        {
            List<object> lista = new List<object>();

            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"
                                    SELECT 
                                    [ID],
                                    [Имејл],
                                    [Адреса],
                                    [Место],
                                    [Тип учесника],
                                    [Име],
                                    [Презиме],
                                    [ЈМБГ],
                                    [Назив правног лица],
                                    [ПИБ]
                                    FROM api_konferencija.UCESNIK
                                    ORDER BY [ID]";

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    bool fizicko = reader["ЈМБГ"] != DBNull.Value;

                    lista.Add(new
                    {
                        Id = (int)reader["ID"],
                        Email = reader["Имејл"].ToString(),
                        Adresa = reader["Адреса"].ToString(),
                        Mesto = reader["Место"].ToString(),
                        Identitet = fizicko
                            ? $"{reader["Име"]} {reader["Презиме"]}"
                            : reader["Назив правног лица"].ToString(),
                        Tip = reader["Тип учесника"].ToString(),
                        Pin = fizicko
                            ? reader["ЈМБГ"].ToString()
                            : reader["ПИБ"].ToString()
                    });
                }

                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void SacuvajFizickoLice(FizickoLice fl)
        {
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.UbaciFizickoLice";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Email", fl.Email);
                cmd.Parameters.AddWithValue("@Adresa", (object?)fl.Adresa ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IDMesto", fl.Mesto.Id);
                cmd.Parameters.AddWithValue("@Ime", fl.Ime);
                cmd.Parameters.AddWithValue("@Prezime", fl.Prezime);
                cmd.Parameters.AddWithValue("@JMBG", fl.JMBG);

                cmd.ExecuteNonQuery();

                connection.Commit();
            }
            catch (SqlException ex)
            {
                connection.Rollback();
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void SacuvajPravnoLice(PravnoLice pl)
        {
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.UbaciPravnoLice";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Email", pl.Email);
                cmd.Parameters.AddWithValue("@Adresa", pl.Adresa);
                cmd.Parameters.AddWithValue("@IDMesto", pl.Mesto.Id);
                cmd.Parameters.AddWithValue("@Naziv", pl.NazivFirme);
                cmd.Parameters.AddWithValue("@PIB", pl.PIB);

                cmd.ExecuteNonQuery();

                connection.Commit();
            }
            catch (SqlException ex)
            {
                connection.Rollback();
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void ObrisiUcesnika(int id)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.IzbaciUcesnika";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@IDUcesnik", id);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public object VratiUcesnikaPoId(int id)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"
            SELECT 
                [ID],
                [Имејл],
                [Адреса],
                [ID места],
                [ПТТ],
                [Место],
                [Тип учесника],
                [Име],
                [Презиме],
                [ЈМБГ],
                [Назив правног лица],
                [ПИБ]
            FROM api_konferencija.UCESNIK
            WHERE [ID] = @ID";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", id);

                using SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Mesto mesto = new Mesto
                    {
                        Id = (int)reader["ID места"],
                        PTT = (int)reader["ПТТ"],
                        Naziv = reader["Место"].ToString()
                    };

                    if (reader["ЈМБГ"] != DBNull.Value)
                    {
                        return new FizickoLice
                        {
                            Id = (int)reader["ID"],
                            Email = reader["Имејл"].ToString(),
                            Adresa = reader["Адреса"].ToString(),
                            Mesto = mesto,
                            Ime = reader["Име"].ToString(),
                            Prezime = reader["Презиме"].ToString(),
                            JMBG = reader["ЈМБГ"].ToString()
                        };
                    }
                    else
                    {
                        return new PravnoLice
                        {
                            Id = (int)reader["ID"],
                            Email = reader["Имејл"].ToString(),
                            Adresa = reader["Адреса"].ToString(),
                            Mesto = mesto,
                            NazivFirme = reader["Назив правног лица"].ToString(),
                            PIB = reader["ПИБ"].ToString()
                        };
                    }
                }

                throw new Exception("Učesnik nije pronađen.");
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void IzmeniFizickoLice(FizickoLice fl)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.PromeniFizickoLice";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@IDUcesnik", fl.Id);
                cmd.Parameters.AddWithValue("@Email", fl.Email);
                cmd.Parameters.AddWithValue("@Adresa", (object?)fl.Adresa ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IDMesto", fl.Mesto.Id);
                cmd.Parameters.AddWithValue("@Ime", fl.Ime);
                cmd.Parameters.AddWithValue("@Prezime", fl.Prezime);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void IzmeniPravnoLice(PravnoLice pl)
        {
            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "api_konferencija.PromeniPravnoLice";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@IDUcesnik", pl.Id);
                cmd.Parameters.AddWithValue("@Email", pl.Email);
                cmd.Parameters.AddWithValue("@Adresa", (object?)pl.Adresa ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IDMesto", pl.Mesto.Id);
                cmd.Parameters.AddWithValue("@Naziv", pl.NazivFirme);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public List<Ucesnik> VratiSveUcesnikeZaPrijavu()
        {
            List<Ucesnik> lista = new List<Ucesnik>();

            try
            {
                connection.OpenConnection();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"
            SELECT 
                [ID],
                [Имејл],
                [Адреса],
                [ID места],
                [ПТТ],
                [Место],
                [Име],
                [Презиме],
                [ЈМБГ],
                [Назив правног лица],
                [ПИБ]
            FROM api_konferencija.UCESNIK
            ORDER BY [ID]";

                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Mesto mesto = new Mesto
                    {
                        Id = (int)reader["ID места"],
                        PTT = (int)reader["ПТТ"],
                        Naziv = reader["Место"].ToString()
                    };

                    if (reader["ЈМБГ"] != DBNull.Value)
                    {
                        lista.Add(new FizickoLice
                        {
                            Id = (int)reader["ID"],
                            Email = reader["Имејл"].ToString(),
                            Adresa = reader["Адреса"] == DBNull.Value ? null : reader["Адреса"].ToString(),
                            Mesto = mesto,
                            Ime = reader["Име"].ToString(),
                            Prezime = reader["Презиме"].ToString(),
                            JMBG = reader["ЈМБГ"].ToString()
                        });
                    }
                    else
                    {
                        lista.Add(new PravnoLice
                        {
                            Id = (int)reader["ID"],
                            Email = reader["Имејл"].ToString(),
                            Adresa = reader["Адреса"] == DBNull.Value ? null : reader["Адреса"].ToString(),
                            Mesto = mesto,
                            NazivFirme = reader["Назив правног лица"].ToString(),
                            PIB = reader["ПИБ"].ToString()
                        });
                    }
                }

                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally
            {
                connection.CloseConnection();
            }
        }


    }
}
