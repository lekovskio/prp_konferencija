using DbBroker;
using Domen;
using System.Data.Common;

namespace KontrolerKorisnickogInterfejsa
{
    public class Kontroler
    {
        private static Kontroler instance;

        private Kontroler()
        {
        }

        public static Kontroler Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Kontroler();
                }
                return instance;
            }
        }

        /*
         
            MESTO
         
         */
        public List<Mesto>? VratiSvaMesta()
        {
            try
            {
                return Broker.Instance.VratiSvaMesta();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public void SacuvajMesto(Mesto m)
        {
            try
            {
                Broker.Instance.SacuvajMesto(m);
            }
            catch
            {
                throw;
            }
        }

        public void IzmeniMesto(Mesto m)
        {
            try
            {
                Broker.Instance.IzmeniMesto(m);
            }
            catch
            {
                throw;
            }
        }

        public void ObrisiMesto(int id)
        {
            try
            {
                Broker.Instance.ObrisiMesto(id);
            }
            catch
            {
                throw;
            }
        }

        /*
         
            SALA 

         */

        public List<Sala>? VratiSveSale()
        {
            try
            {
                return Broker.Instance.VratiSveSale();
            }
            catch
            {
                throw;
            }
        }

        public void SacuvajSalu(Sala s)
        {
            try
            {
                Broker.Instance.SacuvajSalu(s);
            }
            catch
            {
                throw;
            }
        }

        public void IzmeniSalu(Sala s)
        {
            try
            {
                Broker.Instance.IzmeniSalu(s);
            }
            catch
            {
                throw;
            }
        }

        public void ObrisiSalu(int id)
        {
            try
            {
                Broker.Instance.ObrisiSalu(id);
            }
            catch
            {
                throw;
            }
        }

        /*
         
            KARTA 

         */

        public List<Karta>? VratiSveKarte()
        {
            try
            {
                return Broker.Instance.VratiSveKarte();
            }
            catch
            {
                throw;
            }
        }

        public void SacuvajKartu(Karta k)
        {
            try
            {
                Broker.Instance.SacuvajKartu(k);
            }
            catch
            {
                throw;
            }
        }

        public void IzmeniKartu(Karta k)
        {
            try
            {
                Broker.Instance.IzmeniKartu(k);
            }
            catch
            {
                throw;
            }
        }

        public void ObrisiKartu(int id)
        {
            try
            {
                Broker.Instance.ObrisiKartu(id);
            }
            catch
            {
                throw;
            }
        }

        /*
         
            PREDAVANJE
         
         */

        public List<Predavanje>? VratiSvaPredavanja()
        {
            try
            {
                return Broker.Instance.VratiSvaPredavanja();
            }
            catch
            {
                throw;
            }
        }

        public void SacuvajPredavanje(Predavanje p)
        {
            try
            {
                Broker.Instance.SacuvajPredavanje(p);
            }
            catch
            {
                throw;
            }
        }

        public void IzmeniPredavanje(Predavanje p)
        {
            try
            {
                Broker.Instance.IzmeniPredavanje(p);
            }
            catch
            {
                throw;
            }
        }

        public void ObrisiPredavanje(int id)
        {
            try
            {
                Broker.Instance.ObrisiPredavanje(id);
            }
            catch
            {
                throw;
            }
        }

        /*
         
            STAVKA AGENDE 

         */

        public List<StavkaAgende>? VratiSveStavkeAgendeZaPredavanje(int idPredavanja)
        {
            try
            {
                return Broker.Instance.VratiSveStavkeAgendeZaPredavanje(idPredavanja);
            }
            catch
            {
                throw;
            }
        }

        public void SacuvajStavkuAgende(StavkaAgende sa)
        {
            try
            {
                Broker.Instance.SacuvajStavkuAgende(sa);
            }
            catch
            {
                throw;
            }
        }

        public void IzmeniStavkuAgende(StavkaAgende sa)
        {
            try
            {
                Broker.Instance.IzmeniStavkuAgende(sa);
            }
            catch
            {
                throw;
            }
        }

        public void ObrisiStavkuAgende(int idPredavanja, int rb)
        {
            try
            {
                Broker.Instance.ObrisiStavkuAgende(idPredavanja, rb);
            }
            catch
            {
                throw;
            }
        }

        /*
        
            PRIJAVA

        */

        public List<Prijava>? VratiSvePrijave()
        {
            try
            {
                return Broker.Instance.VratiSvePrijave();
            }
            catch
            {
                throw;
            }
        }
        public List<Prijava> VratiPrijaveZaPredavanje(int idPredavanja)
        {
            try
            {
                return Broker.Instance.VratiPrijaveZaPredavanje(idPredavanja);
            }
            catch
            {
                throw;
            }
        }
        public List<Ucesnik> VratiSveUcesnikeZaPrijavu()
        {
            return Broker.Instance.VratiSveUcesnikeZaPrijavu();
        }

        public void SacuvajPrijavu(Prijava p)
        {
            try
            {
                Broker.Instance.SacuvajPrijavu(p);
            }
            catch
            {
                throw;
            }
        }

        public void ObrisiPrijavu(int idUcesnik, int idPredavanje, DateTime datum)
        {
            try
            {
                Broker.Instance.ObrisiPrijavu(idUcesnik, idPredavanje, datum);
            }
            catch
            {
                throw;
            }
        }

        /*
         
            UCESNIK    

         */

        public void SacuvajFizickoLice(FizickoLice fl)
        {
            try
            {
                Broker.Instance.SacuvajFizickoLice(fl);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public void SacuvajPravnoLice(PravnoLice pl)
        {
            try
            {
                Broker.Instance.SacuvajPravnoLice(pl);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public List<object>? VratiSveUcesnike()
        {
            try
            {
                return Broker.Instance.VratiSveUcesnike();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public void ObrisiUcesnik(int id)
        {
            try
            {
                Broker.Instance.ObrisiUcesnika(id);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public object VratiUcesnikaPoId(int id)
        {
            try
            {
                return Broker.Instance.VratiUcesnikaPoId(id);
            }
            catch
            {
                throw;
            }
        }
        public void IzmeniFizickoLice(FizickoLice fl)
        {
            try
            {
                Broker.Instance.IzmeniFizickoLice(fl);
            }
            catch
            {
                throw;
            }
        }
        public void IzmeniPravnoLice(PravnoLice pl)
        {
            try
            {
                Broker.Instance.IzmeniPravnoLice(pl);
            }
            catch
            {
                throw;
            }
        }
    }
}
