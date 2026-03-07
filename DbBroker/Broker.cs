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

        public List<Mesto> VratiSvaMesta()
        {
            List<Mesto> lista = new List<Mesto>();
            try
            {
                connection.OpenConnection();
                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT * FROM Mesto";

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Mesto
                    {
                        PTT = (int)reader["PTT"],
                        Naziv = (string)reader["Naziv"]
                    });
                }

                return lista;
            }
            catch (Exception ex)
            {
                connection.Rollback();
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally { connection.CloseConnection(); }
        }

        public List<Predavanje> VratiSvaPredavanja()
        {
            List<Predavanje> lista = new List<Predavanje>();
            try
            {
                connection.OpenConnection();
                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT p.IdPredavanje,p.Naziv as NazivPredavanja,p.Datum,p.Vreme,s.IdSala,s.Naziv as NazivSala,s.Kapacitet" +
                                 " FROM Predavanje p JOIN Sala s ON p.IdSala=s.IdSala;";

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Predavanje
                    {
                        IdPredavanje = (int)reader["PTT"],
                        Naziv = (string)reader["Naziv"],
                        Datum = (DateTime)reader["Datum"],
                        Vreme = (TimeSpan)reader["Vreme"],
                        Sala = new Sala
                        {
                            IdSala = (int)reader["IdSala"],
                            Naziv= (string)reader["NazivSala"],
                            Kapacitet = (int)reader["Kapacitet"]
                        }
                    });
                }

                return lista;
            }
            catch (Exception ex)
            {
                connection.Rollback();
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally { connection.CloseConnection(); }
        }

        public void SacuvajFizickoLice(FizickoLice fl)
        {
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();

                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "sp_UnesiFizickoLice";

                command.Parameters.Clear();
                command.Parameters.AddWithValue("@Email", fl.Email);
                command.Parameters.AddWithValue("@Adresa", fl.Adresa);
                command.Parameters.AddWithValue("@IdMesto", fl.Mesto.PTT);
                command.Parameters.AddWithValue("@Ime", fl.Ime);
                command.Parameters.AddWithValue("@Prezime", fl.Prezime);
                command.Parameters.AddWithValue("@JMBG", fl.JMBG);

                command.ExecuteNonQuery();

                connection.Commit();
                Console.WriteLine("Učesnik je uspešno sačuvan.");
            }
            catch (Exception ex)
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
                cmd.CommandText = "sp_UnesiPravnoLice";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Email", pl.Email);
                cmd.Parameters.AddWithValue("@Adresa", pl.Adresa);
                cmd.Parameters.AddWithValue("@IdMesto", pl.Mesto.PTT);
                cmd.Parameters.AddWithValue("@Naziv", pl.NazivFirme);
                cmd.Parameters.AddWithValue("@PIB", pl.PIB);

                cmd.ExecuteNonQuery();
                connection.Commit();
            }
            catch (Exception ex) {
                connection.Rollback();
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally { connection.CloseConnection(); }
        }

        public void IzmeniPredavanje(Predavanje p)
        {
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_IzmeniPredavanje";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Id", p.IdPredavanje);
                cmd.Parameters.AddWithValue("@Naziv", p.Naziv);
                cmd.Parameters.AddWithValue("@Datum", p.Datum);
                cmd.Parameters.AddWithValue("@Vreme", p.Vreme);
                cmd.Parameters.AddWithValue("@IdSala", p.Sala.IdSala);

                cmd.ExecuteNonQuery();
                connection.Commit();
            }
            catch (Exception ex) { 
                connection.Rollback();
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw; }
            finally { connection.CloseConnection(); }
        }

        public void ObrisiUcesnika(int idUcesnika)
        {
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();

                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_ObrisiUcesnika";

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Id", idUcesnika);

                cmd.ExecuteNonQuery();
                connection.Commit();
            }
            catch (Exception ex) { 
                connection.Rollback();
                Debug.WriteLine(">>> GRESKA: " + ex.Message);
                throw;
            }
            finally { connection.CloseConnection(); }
        }

    }
}
