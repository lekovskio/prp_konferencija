using DbBroker;
using Domen;
using Konferencija.Forme;
using KontrolerKorisnickogInterfejsa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Konferencija
{
    public class KontrolerForma
    {
        private static KontrolerForma _instance;
        public static KontrolerForma Instance
        {
            get
            {
                if (_instance == null) _instance = new KontrolerForma();
                return _instance;
            }
        }

        private FormUnosUcesnik ubaciUcesnik;
        private FormPrikaziUcesnik prikaziUcesnik;

        public void ZakaciFormuUcesnik(FormUnosUcesnik forma) { this.ubaciUcesnik = forma; }
        public void ZakaciFormuUcesnikPrikaz(FormPrikaziUcesnik forma) { this.prikaziUcesnik = forma; }


        private FormUnosPredavanje unosPredavanje;
        private FormPrikaziPredavanje prikaziPredavanje;

        public void ZakaciFormuPredavanje(FormUnosPredavanje forma)
        {
            this.unosPredavanje = forma;
        }
        public void ZakaciFormuPredavanjePrikaz(FormPrikaziPredavanje forma)
        {
            this.prikaziPredavanje = forma;
        }

        private FormStavkeAgende formaStavkeAgende;
        private Predavanje trenutnoPredavanjeZaStavke;

        public void ZakaciFormuStavkeAgende(FormStavkeAgende forma)
        {
            this.formaStavkeAgende = forma;
        }

        private FormPrijave formaPrijave;
        private Predavanje trenutnoPredavanjeZaPrijave;

        public void ZakaciFormuPrijave(FormPrijave forma)
        {
            this.formaPrijave = forma;
        }


        private FormUnosPrijave formaUnosPrijave;
        public void ZakaciFormuUnosPrijave(FormUnosPrijave forma)
        {
            this.formaUnosPrijave = forma;
        }

        private FormUnosMesto unosMesto;
        private FormPrikaziMesto prikaziMesto;

        public void ZakaciFormuMesto(FormUnosMesto forma)
        {
            this.unosMesto = forma;
        }
        public void ZakaciFormuMestoPrikaz(FormPrikaziMesto forma)
        {
            this.prikaziMesto = forma;
        }

        private FormUnosSala unosSala;
        private FormPrikaziSala prikaziSala;

        public void ZakaciFormuSala(FormUnosSala forma)
        {
            this.unosSala = forma;
        }
        public void ZakaciFormuSalaPrikaz(FormPrikaziSala forma)
        {
            this.prikaziSala = forma;
        }

        private FormUnosKarta unosKarta;
        private FormPrikaziKartа prikaziKarta;

        public void ZakaciFormuKarta(FormUnosKarta forma)
        {
            this.unosKarta = forma;
        }
        public void ZakaciFormuKartaPrikaz(FormPrikaziKartа forma)
        {
            this.prikaziKarta = forma;
        }


        /*
         
        UBACI/IZMENI/PRIKAZI/OBRISI UCESNIK

         */

        internal void PopuniMesta()
        {
            try
            {
                List<Mesto>? lista = Kontroler.Instance.VratiSvaMesta();

                if (lista != null)
                {
                    ubaciUcesnik.CmbMesto.DataSource = null;
                    ubaciUcesnik.CmbMesto.DisplayMember = "";
                    ubaciUcesnik.CmbMesto.ValueMember = "";

                    ubaciUcesnik.CmbMesto.DataSource = lista;
                    ubaciUcesnik.CmbMesto.DisplayMember = "Naziv";
                    ubaciUcesnik.CmbMesto.ValueMember = "Id";
                }
                else
                {
                    MessageBox.Show("Не постоје места!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да врати места: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        internal void SacuvajUcesnik()
        {
            if (!ValidacijaUnosUcesnik())
            {
                MessageBox.Show("Молимо Вас да попуните сва поља!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string email = ubaciUcesnik.TxtEmail.Text;
                string adresa = ubaciUcesnik.TxtAdresa.Text;
                Mesto mesto = (Mesto)ubaciUcesnik.CmbMesto.SelectedItem;

                if (ubaciUcesnik.RbFizicko.Checked)
                {
                    FizickoLice fl = new FizickoLice
                    {
                        Email = email,
                        Adresa = adresa,
                        Mesto = mesto,
                        Ime = ubaciUcesnik.TxtIme.Text,
                        Prezime = ubaciUcesnik.TxtPrezime.Text,
                        JMBG = ubaciUcesnik.TxtJMBG.Text
                    };

                    Kontroler.Instance.SacuvajFizickoLice(fl);
                }
                else
                {
                    PravnoLice pl = new PravnoLice
                    {
                        Email = email,
                        Adresa = adresa,
                        Mesto = mesto,
                        NazivFirme = ubaciUcesnik.TxtNaziv.Text,
                        PIB = ubaciUcesnik.TxtPIB.Text
                    };

                    Kontroler.Instance.SacuvajPravnoLice(pl);
                }

                MessageBox.Show("Успешно сачувано!", "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка: " + ex.Message);
            }
        }
        private bool ValidacijaUnosUcesnik()
        {
            bool val = true;

            ubaciUcesnik.TxtEmail.BackColor = Color.White;
            ubaciUcesnik.TxtAdresa.BackColor = Color.White;

            if (ubaciUcesnik.PnlFizicko.Visible)
            {

                ubaciUcesnik.TxtIme.BackColor = Color.White;
                ubaciUcesnik.TxtPrezime.BackColor = Color.White;
                ubaciUcesnik.TxtJMBG.BackColor = Color.White;

                if (string.IsNullOrEmpty(ubaciUcesnik.TxtIme.Text))
                {
                    val = false;
                    ubaciUcesnik.TxtIme.BackColor = Color.LightCoral;
                    ubaciUcesnik.TxtIme.Focus();
                }
                if (string.IsNullOrEmpty(ubaciUcesnik.TxtPrezime.Text))
                {
                    val = false;
                    ubaciUcesnik.TxtPrezime.BackColor = Color.LightCoral;
                    ubaciUcesnik.TxtPrezime.Focus();
                }
                if (string.IsNullOrEmpty(ubaciUcesnik.TxtJMBG.Text))
                {
                    val = false;
                    ubaciUcesnik.TxtJMBG.BackColor = Color.LightCoral;
                    ubaciUcesnik.TxtJMBG.Focus();
                }
            }

            if (ubaciUcesnik.PnlPravno.Visible)
            {
                ubaciUcesnik.TxtPIB.BackColor = Color.White;
                ubaciUcesnik.TxtNaziv.BackColor = Color.White;

                if (string.IsNullOrEmpty(ubaciUcesnik.TxtNaziv.Text))
                {
                    val = false;
                    ubaciUcesnik.TxtNaziv.BackColor = Color.LightCoral;
                    ubaciUcesnik.TxtNaziv.Focus();
                }
                if (string.IsNullOrEmpty(ubaciUcesnik.TxtPIB.Text))
                {
                    val = false;
                    ubaciUcesnik.TxtPIB.BackColor = Color.LightCoral;
                    ubaciUcesnik.TxtPIB.Focus();
                }
            }


            if (string.IsNullOrEmpty(ubaciUcesnik.TxtEmail.Text))
            {
                val = false;
                ubaciUcesnik.TxtEmail.BackColor = Color.LightCoral;
                ubaciUcesnik.TxtEmail.Focus();
            }
            if (string.IsNullOrEmpty(ubaciUcesnik.TxtAdresa.Text))
            {
                val = false;
                ubaciUcesnik.TxtAdresa.BackColor = Color.LightCoral;
                ubaciUcesnik.TxtAdresa.Focus();
            }

            return val;
        }
        internal void PopuniUcesnike()
        {
            try
            {
                List<object>? lista = Kontroler.Instance.VratiSveUcesnike();

                if (lista != null)
                {
                    prikaziUcesnik.DgvUcesnici.DataSource = lista;

                    prikaziUcesnik.DgvUcesnici.Columns["Identitet"].HeaderText = "Име и презиме / Назив фирме";
                    prikaziUcesnik.DgvUcesnici.Columns["Tip"].HeaderText = "Категорија";
                    prikaziUcesnik.DgvUcesnici.Columns["Pin"].HeaderText = "ЈМБГ / ПИБ";
                    prikaziUcesnik.DgvUcesnici.Columns["Id"].Visible = false;
                }
                else
                {
                    MessageBox.Show("Не постоје учесници!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита учеснике: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        internal void ObrisiUcesnik()
        {
            try
            {
                if (prikaziUcesnik.DgvUcesnici.SelectedRows.Count > 0)
                {
                    int id = (int)prikaziUcesnik.DgvUcesnici.SelectedRows[0].Cells["Id"].Value;


                    if (MessageBox.Show("Обриши?", "Потврда", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        Kontroler.Instance.ObrisiUcesnik(id);
                        MessageBox.Show("Успешно обрисан учесник!", "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        PopuniUcesnike();
                    }

                }
                else
                {
                    MessageBox.Show("Морате означити учесника за брисање!", "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка: " + ex.Message);
            }
        }
        internal void OtvoriFormuZaIzmenuUcesnika()
        {
            try
            {
                if (prikaziUcesnik.DgvUcesnici.SelectedRows.Count > 0)
                {
                    int id = (int)prikaziUcesnik.DgvUcesnici.SelectedRows[0].Cells["Id"].Value;

                    object ucesnik = Kontroler.Instance.VratiUcesnikaPoId(id);

                    FormUnosUcesnik forma = new FormUnosUcesnik();
                    forma.Text = "Измена учесника";
                    forma.IdUcesnikZaIzmenu = id;
                    forma.UcesnikZaIzmenu = ucesnik;

                    forma.ShowDialog();

                    PopuniUcesnike();
                }
                else
                {
                    MessageBox.Show("Морате означити учесника за измену!", "Обавештење",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка: " + ex.Message);
            }
        }
        internal void PopuniFormuZaIzmenu(object ucesnik)
        {
            try
            {
                ubaciUcesnik.RbFizicko.Enabled = false;
                ubaciUcesnik.RbPravno.Enabled = false;
                ubaciUcesnik.BtnSacuvaj.Text = "Измени";

                if (ucesnik is FizickoLice fl)
                {
                    ubaciUcesnik.RbFizicko.Checked = true;
                    ubaciUcesnik.PnlFizicko.Visible = true;
                    ubaciUcesnik.PnlPravno.Visible = false;

                    ubaciUcesnik.TxtEmail.Text = fl.Email;
                    ubaciUcesnik.TxtAdresa.Text = fl.Adresa;
                    ubaciUcesnik.TxtIme.Text = fl.Ime;
                    ubaciUcesnik.TxtPrezime.Text = fl.Prezime;
                    ubaciUcesnik.TxtJMBG.Text = fl.JMBG;

                    ubaciUcesnik.TxtJMBG.ReadOnly = true;
                    ubaciUcesnik.CmbMesto.SelectedValue = fl.Mesto.Id;
                }
                else if (ucesnik is PravnoLice pl)
                {
                    ubaciUcesnik.RbPravno.Checked = true;
                    ubaciUcesnik.PnlPravno.Visible = true;
                    ubaciUcesnik.PnlFizicko.Visible = false;

                    ubaciUcesnik.TxtEmail.Text = pl.Email;
                    ubaciUcesnik.TxtAdresa.Text = pl.Adresa;
                    ubaciUcesnik.TxtNaziv.Text = pl.NazivFirme;
                    ubaciUcesnik.TxtPIB.Text = pl.PIB;

                    ubaciUcesnik.TxtPIB.ReadOnly = true;
                    ubaciUcesnik.CmbMesto.SelectedValue = pl.Mesto.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при попуњавању форме: " + ex.Message);
            }
        }
        internal void IzmeniUcesnik(object ucesnik)
        {
            if (!ValidacijaUnosUcesnik())
            {
                MessageBox.Show("Молимо Вас да попуните сва поља!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string email = ubaciUcesnik.TxtEmail.Text;
                string adresa = ubaciUcesnik.TxtAdresa.Text;
                Mesto mesto = (Mesto)ubaciUcesnik.CmbMesto.SelectedItem;

                if (ucesnik is FizickoLice fl)
                {
                    fl.Email = email;
                    fl.Adresa = adresa;
                    fl.Mesto = mesto;
                    fl.Ime = ubaciUcesnik.TxtIme.Text;
                    fl.Prezime = ubaciUcesnik.TxtPrezime.Text;

                    Kontroler.Instance.IzmeniFizickoLice(fl);
                }
                else if (ucesnik is PravnoLice pl)
                {
                    pl.Email = email;
                    pl.Adresa = adresa;
                    pl.Mesto = mesto;
                    pl.NazivFirme = ubaciUcesnik.TxtNaziv.Text;

                    Kontroler.Instance.IzmeniPravnoLice(pl);
                }

                MessageBox.Show("Учесник је успешно измењен!", "Обавештење",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ubaciUcesnik.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка: " + ex.Message);
            }
        }


        /*
         
        UBACI/IZMENI/PRIKAZI/OBRISI PREDAVANJE

         */


        internal void PopuniSale()
        {
            try
            {
                List<Sala>? lista = Kontroler.Instance.VratiSveSale();

                if (lista != null && lista.Count > 0)
                {
                    unosPredavanje.CmbSala.DataSource = null;
                    unosPredavanje.CmbSala.DisplayMember = "";
                    unosPredavanje.CmbSala.ValueMember = "";

                    unosPredavanje.CmbSala.DataSource = lista;
                    unosPredavanje.CmbSala.DisplayMember = "Naziv";
                    unosPredavanje.CmbSala.ValueMember = "Id";
                }
                else
                {
                    MessageBox.Show("Не постоје сале!", "Грешка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита сале: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        internal void PopuniPredavanja()
        {
            try
            {
                List<Predavanje>? lista = Kontroler.Instance.VratiSvaPredavanja();

                if (lista != null && lista.Count > 0)
                {
                    prikaziPredavanje.DgvPredavanja.DataSource = null;
                    prikaziPredavanje.DgvPredavanja.DataSource = lista;

                    prikaziPredavanje.DgvPredavanja.Columns["Id"].Visible = false;

                    prikaziPredavanje.DgvPredavanja.Columns["Naziv"].HeaderText = "Назив";
                    prikaziPredavanje.DgvPredavanja.Columns["Datum"].HeaderText = "Датум";
                    prikaziPredavanje.DgvPredavanja.Columns["Vreme"].HeaderText = "Време";
                    prikaziPredavanje.DgvPredavanja.Columns["Sala"].HeaderText = "Сала";

                    if (prikaziPredavanje.DgvPredavanja.Columns["StavkeAgende"] != null)
                    {
                        prikaziPredavanje.DgvPredavanja.Columns["StavkeAgende"].Visible = false;
                    }
                }
                else
                {
                    prikaziPredavanje.DgvPredavanja.DataSource = null;
                    MessageBox.Show("Не постоје обавештења!", "Грешка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита предавања: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private bool ValidacijaUnosPredavanje()
        {
            bool validno = true;

            unosPredavanje.TxtNaziv.BackColor = Color.White;
            unosPredavanje.CmbSala.BackColor = Color.White;

            if (string.IsNullOrWhiteSpace(unosPredavanje.TxtNaziv.Text))
            {
                validno = false;
                unosPredavanje.TxtNaziv.BackColor = Color.LightCoral;
                unosPredavanje.TxtNaziv.Focus();
            }

            if (unosPredavanje.CmbSala.SelectedItem == null)
            {
                validno = false;
                unosPredavanje.CmbSala.BackColor = Color.LightCoral;
                unosPredavanje.CmbSala.Focus();
            }

            return validno;
        }
        internal void SacuvajPredavanje()
        {
            if (!ValidacijaUnosPredavanje())
            {
                MessageBox.Show("Молимо Вас да попуните сва поља!",
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Predavanje p = new Predavanje
                {
                    Naziv = unosPredavanje.TxtNaziv.Text.Trim(),
                    Datum = unosPredavanje.DtpDatum.Value.Date,
                    Vreme = new TimeSpan(
                            unosPredavanje.DtpVreme.Value.Hour,
                            unosPredavanje.DtpVreme.Value.Minute,
                            0),
                    Sala = (Sala)unosPredavanje.CmbSala.SelectedItem
                };

                Kontroler.Instance.SacuvajPredavanje(p);

                MessageBox.Show("Предавање је успешно сачувано!",
                    "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                unosPredavanje.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да сачува предавање: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void OtvoriFormuZaIzmenuPredavanja()
        {
            try
            {
                if (prikaziPredavanje.DgvPredavanja.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Морате означити предавање за измену!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Predavanje izabranoPredavanje =
                    (Predavanje)prikaziPredavanje.DgvPredavanja.SelectedRows[0].DataBoundItem;

                FormUnosPredavanje forma = new FormUnosPredavanje();
                forma.Text = "Измена предавања";
                forma.IdPredavanjeZaIzmenu = izabranoPredavanje.Id;
                forma.PredavanjeZaIzmenu = izabranoPredavanje;

                forma.ShowDialog();

                PopuniPredavanja();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniFormuZaIzmenuPredavanja(Predavanje p)
        {
            try
            {
                unosPredavanje.BtnSacuvaj.Text = "Измени";

                unosPredavanje.TxtNaziv.Text = p.Naziv;
                unosPredavanje.DtpDatum.Value = p.Datum;

                DateTime bazniDatum = DateTime.Today.Add(p.Vreme);
                unosPredavanje.DtpVreme.Value = bazniDatum;

                unosPredavanje.CmbSala.SelectedValue = p.Sala.Id;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при попуњавању форме: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void IzmeniPredavanje(Predavanje p)
        {
            if (!ValidacijaUnosPredavanje())
            {
                MessageBox.Show("Молимо Вас да попуните сва поља!",
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                p.Naziv = unosPredavanje.TxtNaziv.Text.Trim();
                p.Datum = unosPredavanje.DtpDatum.Value.Date;
                p.Vreme = new TimeSpan(
                                unosPredavanje.DtpVreme.Value.Hour,
                                unosPredavanje.DtpVreme.Value.Minute,
                                0);
                p.Sala = (Sala)unosPredavanje.CmbSala.SelectedItem;

                Kontroler.Instance.IzmeniPredavanje(p);

                MessageBox.Show("Предавање је успешно измењено!",
                    "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                unosPredavanje.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да измени предавање: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void ObrisiPredavanje()
        {
            try
            {
                if (prikaziPredavanje.DgvPredavanja.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Морате означити предавање за брисање!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Predavanje izabranoPredavanje =
                    (Predavanje)prikaziPredavanje.DgvPredavanja.SelectedRows[0].DataBoundItem;

                DialogResult rezultat = MessageBox.Show(
                    "Да ли сте сигурни да желите да обришете изабрано предавање?",
                    "Потврда брисања",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rezultat == DialogResult.Yes)
                {
                    Kontroler.Instance.ObrisiPredavanje(izabranoPredavanje.Id);

                    MessageBox.Show("Предавање је успешно обрисано!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    PopuniPredavanja();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да обрише предавање: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /*

       UBACI/IZMENI/PRIKAZI/OBRISI STAVKA AGENDE

        */

        internal void PostaviPredavanjeZaStavke(Predavanje predavanje)
        {
            trenutnoPredavanjeZaStavke = predavanje;

            if (formaStavkeAgende != null)
            {
                formaStavkeAgende.LblPredavanje.Text = $"Предавање: {predavanje.Naziv}";
            }
        }
        internal void PopuniVrsteAgende()
        {
            try
            {
                formaStavkeAgende.CmbVrsta.DataSource = null;
                formaStavkeAgende.CmbVrsta.DataSource = Enum.GetValues(typeof(VrstaAgende));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита врсте агенде: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniStavkeAgende()
        {
            try
            {
                if (trenutnoPredavanjeZaStavke == null)
                    return;

                List<StavkaAgende>? lista =
                    Kontroler.Instance.VratiSveStavkeAgendeZaPredavanje(trenutnoPredavanjeZaStavke.Id);

                formaStavkeAgende.DgvStavke.DataSource = null;
                formaStavkeAgende.DgvStavke.DataSource = lista;

                if (formaStavkeAgende.DgvStavke.Columns["IdPredavanja"] != null)
                    formaStavkeAgende.DgvStavke.Columns["IdPredavanja"].Visible = false;

                if (formaStavkeAgende.DgvStavke.Columns["Rb"] != null)
                    formaStavkeAgende.DgvStavke.Columns["Rb"].HeaderText = "Редни број";

                if (formaStavkeAgende.DgvStavke.Columns["VrstaAgende"] != null)
                    formaStavkeAgende.DgvStavke.Columns["VrstaAgende"].HeaderText = "Врста";

                if (formaStavkeAgende.DgvStavke.Columns["Trajanje"] != null)
                    formaStavkeAgende.DgvStavke.Columns["Trajanje"].HeaderText = "Трајање";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита ставке агенде: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool ValidacijaUnosStavkeAgende()
        {
            bool validno = true;

            formaStavkeAgende.TxtRb.BackColor = Color.White;
            formaStavkeAgende.TxtTrajanje.BackColor = Color.White;
            formaStavkeAgende.CmbVrsta.BackColor = Color.White;

            if (string.IsNullOrWhiteSpace(formaStavkeAgende.TxtRb.Text) ||
                !int.TryParse(formaStavkeAgende.TxtRb.Text, out int rb) || rb <= 0)
            {
                validno = false;
                formaStavkeAgende.TxtRb.BackColor = Color.LightCoral;
                formaStavkeAgende.TxtRb.Focus();
            }

            if (string.IsNullOrWhiteSpace(formaStavkeAgende.TxtTrajanje.Text) ||
                !int.TryParse(formaStavkeAgende.TxtTrajanje.Text, out int trajanje) || trajanje <= 0)
            {
                validno = false;
                formaStavkeAgende.TxtTrajanje.BackColor = Color.LightCoral;
                formaStavkeAgende.TxtTrajanje.Focus();
            }

            if (formaStavkeAgende.CmbVrsta.SelectedItem == null)
            {
                validno = false;
                formaStavkeAgende.CmbVrsta.BackColor = Color.LightCoral;
                formaStavkeAgende.CmbVrsta.Focus();
            }

            return validno;
        }
        internal void SacuvajStavkuAgende()
        {
            if (!ValidacijaUnosStavkeAgende())
            {
                MessageBox.Show("Молимо Вас да исправно попуните сва поља!",
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                StavkaAgende sa = new StavkaAgende
                {
                    IdPredavanja = trenutnoPredavanjeZaStavke.Id,
                    Rb = int.Parse(formaStavkeAgende.TxtRb.Text),
                    VrstaAgende = (VrstaAgende)formaStavkeAgende.CmbVrsta.SelectedItem,
                    Trajanje = int.Parse(formaStavkeAgende.TxtTrajanje.Text)
                };

                Kontroler.Instance.SacuvajStavkuAgende(sa);

                MessageBox.Show("Ставка агенде је успешно сачувана!",
                    "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                OcistiPoljaStavkeAgende();
                PopuniStavkeAgende();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да сачува ставку агенде: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniPoljaZaIzmenuStavke()
        {
            try
            {
                if (formaStavkeAgende.DgvStavke.SelectedRows.Count == 0)
                    return;

                StavkaAgende sa =
                    (StavkaAgende)formaStavkeAgende.DgvStavke.SelectedRows[0].DataBoundItem;

                formaStavkeAgende.TxtRb.Text = sa.Rb.ToString();
                formaStavkeAgende.TxtTrajanje.Text = sa.Trajanje.ToString();
                formaStavkeAgende.CmbVrsta.SelectedItem = sa.VrstaAgende;
            }
            catch
            {
            }
        }
        internal void IzmeniStavkuAgende()
        {
            if (!ValidacijaUnosStavkeAgende())
            {
                MessageBox.Show("Молимо Вас да исправно попуните сва поља!",
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (formaStavkeAgende.DgvStavke.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Морате означити ставку агенде за измену!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                StavkaAgende selektovana =
                    (StavkaAgende)formaStavkeAgende.DgvStavke.SelectedRows[0].DataBoundItem;

                StavkaAgende sa = new StavkaAgende
                {
                    IdPredavanja = selektovana.IdPredavanja,
                    Rb = selektovana.Rb,
                    VrstaAgende = (VrstaAgende)formaStavkeAgende.CmbVrsta.SelectedItem,
                    Trajanje = int.Parse(formaStavkeAgende.TxtTrajanje.Text)
                };

                Kontroler.Instance.IzmeniStavkuAgende(sa);

                MessageBox.Show("Ставка агенде је успешно измењена!",
                    "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                OcistiPoljaStavkeAgende();
                PopuniStavkeAgende();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да измени ставку агенде: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void ObrisiStavkuAgende()
        {
            try
            {
                if (formaStavkeAgende.DgvStavke.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Морате означити ставку агенде за брисање!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                StavkaAgende sa =
                    (StavkaAgende)formaStavkeAgende.DgvStavke.SelectedRows[0].DataBoundItem;

                DialogResult rezultat = MessageBox.Show(
                    "Да ли сте сигурни да желите да обришете изабрану ставку агенде?",
                    "Потврда брисања",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rezultat == DialogResult.Yes)
                {
                    Kontroler.Instance.ObrisiStavkuAgende(sa.IdPredavanja, sa.Rb);

                    MessageBox.Show("Ставка агенде је успешно обрисана!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    OcistiPoljaStavkeAgende();
                    PopuniStavkeAgende();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да обрише ставку агенде: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void OcistiPoljaStavkeAgende()
        {
            formaStavkeAgende.TxtRb.Text = "";
            formaStavkeAgende.TxtTrajanje.Text = "";
            formaStavkeAgende.CmbVrsta.SelectedIndex = -1;

            formaStavkeAgende.TxtRb.BackColor = Color.White;
            formaStavkeAgende.TxtTrajanje.BackColor = Color.White;
            formaStavkeAgende.CmbVrsta.BackColor = Color.White;
        }

        /*

      UBACI/IZMENI/PRIKAZI/OBRISI PRIJAVA

       */

        public List<Ucesnik>? VratiSveUcesnikeZaPrijavu()
        {
            try
            {
                return Broker.Instance.VratiSveUcesnikeZaPrijavu();
            }
            catch
            {
                throw;
            }
        }
        internal void PostaviPredavanjeZaPrijave(Predavanje predavanje)
        {
            trenutnoPredavanjeZaPrijave = predavanje;

            if (formaPrijave != null)
            {
                formaPrijave.LblPredavanje.Text = $"Предавање: {predavanje.Naziv}";
            }
        }
        internal void PopuniKarteZaPrijave()
        {
            try
            {
                List<Karta>? lista = Kontroler.Instance.VratiSveKarte();

                if (lista != null && lista.Count > 0)
                {
                    formaPrijave.CmbKarta.DataSource = null;
                    formaPrijave.CmbKarta.DataSource = lista;
                }
                else
                {
                    MessageBox.Show("Не постоје карте!",
                        "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита карте: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniPrijave()
        {
            try
            {
                if (trenutnoPredavanjeZaPrijave == null)
                    return;

                List<Prijava>? lista = Kontroler.Instance.VratiPrijaveZaPredavanje(trenutnoPredavanjeZaPrijave.Id);

                var prikaz = lista?
                    .Select(p => new
                    {
                        IDUcesnik = p.Ucesnik.Id,
                        Email = p.Ucesnik.Email,
                        IDPredavanje = p.Predavanje.Id,
                        IDKarta = p.Karta.Id,
                        VrstaKarte = p.Karta.VrstaKarte.ToString(),
                        Cena = p.Karta.Cena,
                        Datum = p.Datum
                    })
                    .ToList();

                formaPrijave.DgvPrijave.DataSource = null;
                formaPrijave.DgvPrijave.DataSource = prikaz;

                if (formaPrijave.DgvPrijave.Columns["IDUcesnik"] != null)
                    formaPrijave.DgvPrijave.Columns["IDUcesnik"].Visible = false;

                if (formaPrijave.DgvPrijave.Columns["IDPredavanje"] != null)
                    formaPrijave.DgvPrijave.Columns["IDPredavanje"].Visible = false;

                if (formaPrijave.DgvPrijave.Columns["IDKarta"] != null)
                    formaPrijave.DgvPrijave.Columns["IDKarta"].Visible = false;

                if (formaPrijave.DgvPrijave.Columns["Email"] != null)
                    formaPrijave.DgvPrijave.Columns["Email"].HeaderText = "Имејл учесника";

                if (formaPrijave.DgvPrijave.Columns["VrstaKarte"] != null)
                    formaPrijave.DgvPrijave.Columns["VrstaKarte"].HeaderText = "Врста карте";

                if (formaPrijave.DgvPrijave.Columns["Cena"] != null)
                    formaPrijave.DgvPrijave.Columns["Cena"].HeaderText = "Цена";

                if (formaPrijave.DgvPrijave.Columns["Datum"] != null)
                    formaPrijave.DgvPrijave.Columns["Datum"].HeaderText = "Датум пријаве";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита пријаве: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool ValidacijaUnosPrijave()
        {
            bool validno = true;

            formaPrijave.CmbUcesnik.BackColor = Color.White;
            formaPrijave.CmbKarta.BackColor = Color.White;

            if (formaPrijave.CmbUcesnik.SelectedItem == null)
            {
                validno = false;
                formaPrijave.CmbUcesnik.BackColor = Color.LightCoral;
                formaPrijave.CmbUcesnik.Focus();
            }

            if (formaPrijave.CmbKarta.SelectedItem == null)
            {
                validno = false;
                formaPrijave.CmbKarta.BackColor = Color.LightCoral;
                formaPrijave.CmbKarta.Focus();
            }

            return validno;
        }
        internal void SacuvajPrijavu()
        {
            if (!ValidacijaUnosPrijave())
            {
                MessageBox.Show("Молимо Вас да исправно попуните сва поља!",
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Ucesnik u = (Ucesnik)formaPrijave.CmbUcesnik.SelectedItem;
                Karta k = (Karta)formaPrijave.CmbKarta.SelectedItem;

                Prijava p = new Prijava
                {
                    Ucesnik = u,
                    Predavanje = trenutnoPredavanjeZaPrijave,
                    Karta = k,
                    Datum = formaPrijave.DtpDatum.Value.Date
                };

                Kontroler.Instance.SacuvajPrijavu(p);

                MessageBox.Show("Пријава је успешно сачувана!",
                    "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                PopuniPrijave();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да сачува пријаву: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void ObrisiPrijavu()
        {
            try
            {
                if (formaPrijave.DgvPrijave.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Морате означити пријаву за брисање!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult rezultat = MessageBox.Show(
                    "Да ли сте сигурни да желите да обришете изабрану пријаву?",
                    "Потврда брисања",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rezultat == DialogResult.Yes)
                {
                    int idUcesnik = (int)formaPrijave.DgvPrijave.SelectedRows[0].Cells["IDUcesnik"].Value;
                    int idPredavanje = (int)formaPrijave.DgvPrijave.SelectedRows[0].Cells["IDPredavanje"].Value;
                    DateTime datum = (DateTime)formaPrijave.DgvPrijave.SelectedRows[0].Cells["Datum"].Value;

                    Kontroler.Instance.ObrisiPrijavu(idUcesnik, idPredavanje, datum);

                    MessageBox.Show("Пријава је успешно обрисана!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    PopuniPrijave();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да обрише пријаву: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniUcesnikeZaPrijave()
        {
            try
            {
                List<Ucesnik>? lista = VratiSveUcesnikeZaPrijavu();

                if (lista != null && lista.Count > 0)
                {
                    formaPrijave.CmbUcesnik.DataSource = null;
                    formaPrijave.CmbUcesnik.DisplayMember = "";
                    formaPrijave.CmbUcesnik.ValueMember = "";

                    formaPrijave.CmbUcesnik.DataSource = lista;
                }
                else
                {
                    MessageBox.Show("Не постоје учесници!",
                        "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита учеснике: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniPredavanjaZaPrijave()
        {
            try
            {
                List<Predavanje>? lista = Kontroler.Instance.VratiSvaPredavanja();

                if (lista != null && lista.Count > 0)
                {
                    formaUnosPrijave.CmbPredavanje.DataSource = null;
                    formaUnosPrijave.CmbPredavanje.DisplayMember = "";
                    formaUnosPrijave.CmbPredavanje.ValueMember = "";

                    formaUnosPrijave.CmbPredavanje.DataSource = lista;
                    formaUnosPrijave.CmbPredavanje.DisplayMember = "Naziv";
                    formaUnosPrijave.CmbPredavanje.ValueMember = "Id";
                }
                else
                {
                    MessageBox.Show("Не постоје предавања!",
                        "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита предавања: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PostaviIzabranoPredavanjeIzCombo()
        {
            try
            {
                if (formaUnosPrijave.CmbPredavanje.SelectedItem is Predavanje p)
                {
                    trenutnoPredavanjeZaPrijave = p;
                    PopuniPrijaveZaUnosFormu();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да постави предавање: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniKarteZaUnosPrijave()
        {
            try
            {
                List<Karta>? lista = Kontroler.Instance.VratiSveKarte();

                if (lista != null && lista.Count > 0)
                {
                    formaUnosPrijave.CmbKarta.DataSource = null;
                    formaUnosPrijave.CmbKarta.DataSource = lista;
                }
                else
                {
                    MessageBox.Show("Не постоје карте!",
                        "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита карте: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniPrijaveZaUnosFormu()
        {
            try
            {
                if (trenutnoPredavanjeZaPrijave == null)
                    return;

                List<Prijava>? lista = Kontroler.Instance.VratiPrijaveZaPredavanje(trenutnoPredavanjeZaPrijave.Id);

                var prikaz = lista?
                    .Select(p => new
                    {
                        IDUcesnik = p.Ucesnik.Id,
                        Email = p.Ucesnik.Email,
                        IDPredavanje = p.Predavanje.Id,
                        IDKarta = p.Karta.Id,
                        VrstaKarte = p.Karta.VrstaKarte.ToString(),
                        Cena = p.Karta.Cena,
                        Datum = p.Datum
                    })
                    .ToList();

                formaUnosPrijave.DgvPrijave.DataSource = null;
                formaUnosPrijave.DgvPrijave.DataSource = prikaz;

                if (formaUnosPrijave.DgvPrijave.Columns["IDUcesnik"] != null)
                    formaUnosPrijave.DgvPrijave.Columns["IDUcesnik"].Visible = false;

                if (formaUnosPrijave.DgvPrijave.Columns["IDPredavanje"] != null)
                    formaUnosPrijave.DgvPrijave.Columns["IDPredavanje"].Visible = false;

                if (formaUnosPrijave.DgvPrijave.Columns["IDKarta"] != null)
                    formaUnosPrijave.DgvPrijave.Columns["IDKarta"].Visible = false;

                if (formaUnosPrijave.DgvPrijave.Columns["Email"] != null)
                    formaUnosPrijave.DgvPrijave.Columns["Email"].HeaderText = "Имејл учесника";

                if (formaUnosPrijave.DgvPrijave.Columns["VrstaKarte"] != null)
                    formaUnosPrijave.DgvPrijave.Columns["VrstaKarte"].HeaderText = "Врста карте";

                if (formaUnosPrijave.DgvPrijave.Columns["Cena"] != null)
                    formaUnosPrijave.DgvPrijave.Columns["Cena"].HeaderText = "Цена";

                if (formaUnosPrijave.DgvPrijave.Columns["Datum"] != null)
                    formaUnosPrijave.DgvPrijave.Columns["Datum"].HeaderText = "Датум пријаве";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита пријаве: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool ValidacijaUnosPrijaveSaPredavanjem()
        {
            bool validno = true;

            formaUnosPrijave.CmbPredavanje.BackColor = Color.White;
            formaUnosPrijave.CmbUcesnik.BackColor = Color.White;
            formaUnosPrijave.CmbKarta.BackColor = Color.White;

            if (formaUnosPrijave.CmbPredavanje.SelectedItem == null)
            {
                validno = false;
                formaUnosPrijave.CmbPredavanje.BackColor = Color.LightCoral;
                formaUnosPrijave.CmbPredavanje.Focus();
            }

            if (formaUnosPrijave.CmbUcesnik.SelectedItem == null)
            {
                validno = false;
                formaUnosPrijave.CmbUcesnik.BackColor = Color.LightCoral;
                formaUnosPrijave.CmbUcesnik.Focus();
            }

            if (formaUnosPrijave.CmbKarta.SelectedItem == null)
            {
                validno = false;
                formaUnosPrijave.CmbKarta.BackColor = Color.LightCoral;
                formaUnosPrijave.CmbKarta.Focus();
            }

            return validno;
        }
        internal void SacuvajPrijavuSaPredavanjem()
        {
            if (!ValidacijaUnosPrijaveSaPredavanjem())
            {
                MessageBox.Show("Молимо Вас да исправно попуните сва поља!",
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Predavanje predavanje = (Predavanje)formaUnosPrijave.CmbPredavanje.SelectedItem;
                Ucesnik u = (Ucesnik)formaUnosPrijave.CmbUcesnik.SelectedItem;
                Karta k = (Karta)formaUnosPrijave.CmbKarta.SelectedItem;

                Prijava p = new Prijava
                {
                    Ucesnik = u,
                    Predavanje = predavanje,
                    Karta = k,
                    Datum = formaUnosPrijave.DtpDatum.Value
                };

                Kontroler.Instance.SacuvajPrijavu(p);

                MessageBox.Show("Пријава је успешно сачувана!",
                    "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                trenutnoPredavanjeZaPrijave = predavanje;
                PopuniPrijaveZaUnosFormu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да сачува пријаву: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void ObrisiPrijavuSaUnosForme()
        {
            try
            {
                if (formaUnosPrijave.DgvPrijave.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Морате означити пријаву за брисање!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult rezultat = MessageBox.Show(
                    "Да ли сте сигурни да желите да обришете изабрану пријаву?",
                    "Потврда брисања",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rezultat == DialogResult.Yes)
                {
                    int idUcesnik = (int)formaUnosPrijave.DgvPrijave.SelectedRows[0].Cells["IDUcesnik"].Value;
                    int idPredavanje = (int)formaUnosPrijave.DgvPrijave.SelectedRows[0].Cells["IDPredavanje"].Value;
                    DateTime datum = (DateTime)formaUnosPrijave.DgvPrijave.SelectedRows[0].Cells["Datum"].Value;

                    Kontroler.Instance.ObrisiPrijavu(idUcesnik, idPredavanje, datum);

                    MessageBox.Show("Пријава је успешно обрисана!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    PopuniPrijaveZaUnosFormu();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да обрише пријаву: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniUcesnikeZaUnosPrijave()
        {
            try
            {
                List<Ucesnik>? lista = Kontroler.Instance.VratiSveUcesnikeZaPrijavu();

                if (lista != null && lista.Count > 0)
                {
                    formaUnosPrijave.CmbUcesnik.DataSource = null;
                    formaUnosPrijave.CmbUcesnik.DisplayMember = "";
                    formaUnosPrijave.CmbUcesnik.ValueMember = "";

                    formaUnosPrijave.CmbUcesnik.DataSource = lista;
                }
                else
                {
                    MessageBox.Show(
                        "Не постоје учесници!",
                        "Грешка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Систем не може да учита учеснике: " + ex.Message,
                    "Грешка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /*

            UBACI/IZMENI/PRIKAZI/OBRISI MESTO

     */

        private bool ValidacijaUnosMesta()
        {
            bool validno = true;

            unosMesto.TxtPTT.BackColor = Color.White;
            unosMesto.TxtNaziv.BackColor = Color.White;

            if (string.IsNullOrWhiteSpace(unosMesto.TxtPTT.Text) ||
                !int.TryParse(unosMesto.TxtPTT.Text, out int ptt))
            {
                validno = false;
                unosMesto.TxtPTT.BackColor = Color.LightCoral;
                unosMesto.TxtPTT.Focus();
            }

            if (string.IsNullOrWhiteSpace(unosMesto.TxtNaziv.Text))
            {
                validno = false;
                unosMesto.TxtNaziv.BackColor = Color.LightCoral;
                unosMesto.TxtNaziv.Focus();
            }

            return validno;
        }
        internal void SacuvajMesto()
        {
            if (!ValidacijaUnosMesta())
            {
                MessageBox.Show("Молимо Вас да попуните сва поља!",
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Mesto m = new Mesto
                {
                    PTT = int.Parse(unosMesto.TxtPTT.Text),
                    Naziv = unosMesto.TxtNaziv.Text.Trim()
                };

                Kontroler.Instance.SacuvajMesto(m);

                MessageBox.Show("Место је успешно сачувано!",
                    "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                unosMesto.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да сачува место: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniMestaGrid()
        {
            try
            {
                List<Mesto>? lista = Kontroler.Instance.VratiSvaMesta();

                if (lista != null && lista.Count > 0)
                {
                    prikaziMesto.DgvMesta.DataSource = null;
                    prikaziMesto.DgvMesta.DataSource = lista;

                    if (prikaziMesto.DgvMesta.Columns["Id"] != null)
                        prikaziMesto.DgvMesta.Columns["Id"].Visible = false;

                    if (prikaziMesto.DgvMesta.Columns["PTT"] != null)
                        prikaziMesto.DgvMesta.Columns["PTT"].HeaderText = "ПТТ";

                    if (prikaziMesto.DgvMesta.Columns["Naziv"] != null)
                        prikaziMesto.DgvMesta.Columns["Naziv"].HeaderText = "Назив";
                }
                else
                {
                    prikaziMesto.DgvMesta.DataSource = null;
                    MessageBox.Show("Не постоје места!",
                        "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита места: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void OtvoriFormuZaIzmenuMesta()
        {
            try
            {
                if (prikaziMesto.DgvMesta.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Морате означити место за измену!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Mesto izabranoMesto = (Mesto)prikaziMesto.DgvMesta.SelectedRows[0].DataBoundItem;

                FormUnosMesto forma = new FormUnosMesto();
                forma.Text = "Измена места";
                forma.IdMestoZaIzmenu = izabranoMesto.Id;
                forma.MestoZaIzmenu = izabranoMesto;

                forma.ShowDialog();

                PopuniMestaGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniFormuZaIzmenuMesta(Mesto m)
        {
            try
            {
                unosMesto.BtnSacuvaj.Text = "Измени";
                unosMesto.TxtPTT.Text = m.PTT.ToString();
                unosMesto.TxtNaziv.Text = m.Naziv;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при попуњавању форме: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void IzmeniMesto(Mesto m)
        {
            if (!ValidacijaUnosMesta())
            {
                MessageBox.Show("Молимо Вас да попуните сва поља!",
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                m.PTT = int.Parse(unosMesto.TxtPTT.Text);
                m.Naziv = unosMesto.TxtNaziv.Text.Trim();

                Kontroler.Instance.IzmeniMesto(m);

                MessageBox.Show("Место је успешно измењено!",
                    "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                unosMesto.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да измени место: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void ObrisiMesto()
        {
            try
            {
                if (prikaziMesto.DgvMesta.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Морате означити место за брисање!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Mesto izabranoMesto = (Mesto)prikaziMesto.DgvMesta.SelectedRows[0].DataBoundItem;

                DialogResult rezultat = MessageBox.Show(
                    "Да ли сте сигурни да желите да обришете изабрано место?",
                    "Потврда брисања",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rezultat == DialogResult.Yes)
                {
                    Kontroler.Instance.ObrisiMesto(izabranoMesto.Id);

                    MessageBox.Show("Место је успешно обрисано!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    PopuniMestaGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да обрише место: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /*

          UBACI/IZMENI/PRIKAZI/OBRISI SALA

        */
        private bool ValidacijaUnosSale()
        {
            bool validno = true;

            unosSala.TxtNaziv.BackColor = Color.White;
            unosSala.TxtKapacitet.BackColor = Color.White;

            if (string.IsNullOrWhiteSpace(unosSala.TxtNaziv.Text))
            {
                validno = false;
                unosSala.TxtNaziv.BackColor = Color.LightCoral;
                unosSala.TxtNaziv.Focus();
            }

            if (string.IsNullOrWhiteSpace(unosSala.TxtKapacitet.Text) ||
                !int.TryParse(unosSala.TxtKapacitet.Text, out int kapacitet) || kapacitet <= 0)
            {
                validno = false;
                unosSala.TxtKapacitet.BackColor = Color.LightCoral;
                unosSala.TxtKapacitet.Focus();
            }

            return validno;
        }
        internal void SacuvajSalu()
        {
            if (!ValidacijaUnosSale())
            {
                MessageBox.Show("Молимо Вас да попуните сва поља!",
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Sala s = new Sala
                {
                    Naziv = unosSala.TxtNaziv.Text.Trim(),
                    Kapacitet = int.Parse(unosSala.TxtKapacitet.Text)
                };

                Kontroler.Instance.SacuvajSalu(s);

                MessageBox.Show("Сала је успешно сачувана!",
                    "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                unosSala.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да сачува салу: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniSaleGrid()
        {
            try
            {
                List<Sala>? lista = Kontroler.Instance.VratiSveSale();

                if (lista != null && lista.Count > 0)
                {
                    prikaziSala.DgvSale.DataSource = null;
                    prikaziSala.DgvSale.DataSource = lista;

                    if (prikaziSala.DgvSale.Columns["Id"] != null)
                        prikaziSala.DgvSale.Columns["Id"].Visible = false;

                    if (prikaziSala.DgvSale.Columns["Naziv"] != null)
                        prikaziSala.DgvSale.Columns["Naziv"].HeaderText = "Назив";

                    if (prikaziSala.DgvSale.Columns["Kapacitet"] != null)
                        prikaziSala.DgvSale.Columns["Kapacitet"].HeaderText = "Капацитет";
                }
                else
                {
                    prikaziSala.DgvSale.DataSource = null;
                    MessageBox.Show("Не постоје сале!",
                        "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита сале: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void OtvoriFormuZaIzmenuSale()
        {
            try
            {
                if (prikaziSala.DgvSale.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Морате означити салу за измену!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Sala izabranaSala = (Sala)prikaziSala.DgvSale.SelectedRows[0].DataBoundItem;

                FormUnosSala forma = new FormUnosSala();
                forma.Text = "Измени сале";
                forma.IdSalaZaIzmenu = izabranaSala.Id;
                forma.SalaZaIzmenu = izabranaSala;

                forma.ShowDialog();

                PopuniSaleGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniFormuZaIzmenuSale(Sala s)
        {
            try
            {
                unosSala.BtnSacuvaj.Text = "Измени";
                unosSala.TxtNaziv.Text = s.Naziv;
                unosSala.TxtKapacitet.Text = s.Kapacitet.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при попуњавању форме: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void IzmeniSalu(Sala s)
        {
            if (!ValidacijaUnosSale())
            {
                MessageBox.Show("Молимо Вас да попуните сва поља!",
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                s.Naziv = unosSala.TxtNaziv.Text.Trim();
                s.Kapacitet = int.Parse(unosSala.TxtKapacitet.Text);

                Kontroler.Instance.IzmeniSalu(s);

                MessageBox.Show("Сала је успешно измењена!",
                    "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                unosSala.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да измени салу: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void ObrisiSalu()
        {
            try
            {
                if (prikaziSala.DgvSale.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Морате означити салу за брисање!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Sala izabranaSala = (Sala)prikaziSala.DgvSale.SelectedRows[0].DataBoundItem;

                DialogResult rezultat = MessageBox.Show(
                    "Да ли сте сигурни да желите да обришете изабрану салу?",
                    "Потврда брисања",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rezultat == DialogResult.Yes)
                {
                    Kontroler.Instance.ObrisiSalu(izabranaSala.Id);

                    MessageBox.Show("Сала је успешно обрисана!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    PopuniSaleGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да обрише салу: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /*

          UBACI/IZMENI/PRIKAZI/OBRISI KARTA

        */

        internal void PopuniVrsteKarata()
        {
            try
            {
                unosKarta.CmbVrsta.DataSource = null;
                unosKarta.CmbVrsta.DataSource = Enum.GetValues(typeof(VrstaKarte));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита врсте карата: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool ValidacijaUnosKarte()
        {
            bool validno = true;

            unosKarta.TxtCena.BackColor = Color.White;

            if (string.IsNullOrWhiteSpace(unosKarta.TxtCena.Text) ||
                !decimal.TryParse(unosKarta.TxtCena.Text, out decimal cena) || cena <= 0)
            {
                validno = false;
                unosKarta.TxtCena.BackColor = Color.LightCoral;
                unosKarta.TxtCena.Focus();
            }

            return validno;
        }
        internal void PopuniFormuZaIzmenuKarte(Karta k)
        {
            try
            {
                unosKarta.BtnSacuvaj.Text = "Измени";
                unosKarta.CmbVrsta.SelectedItem = k.VrstaKarte;
                unosKarta.CmbVrsta.Enabled = false;
                unosKarta.TxtCena.Text = k.Cena.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при попуњавању форме: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void IzmeniKartu(Karta k)
        {
            if (!ValidacijaUnosKarte())
            {
                MessageBox.Show("Молимо Вас да попуните сва поља!",
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                k.Cena = decimal.Parse(unosKarta.TxtCena.Text);

                Kontroler.Instance.IzmeniKartu(k);

                MessageBox.Show("Карта је успешно измењена!",
                    "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Information);

                unosKarta.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да измени карту: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void OtvoriFormuZaIzmenuKarte()
        {
            try
            {
                if (prikaziKarta.DgvKarte.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Морате означити карту за измену!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Karta izabranaKarta = (Karta)prikaziKarta.DgvKarte.SelectedRows[0].DataBoundItem;

                FormUnosKarta forma = new FormUnosKarta();
                forma.Text = "Измена карте";
                forma.IdKartaZaIzmenu = izabranaKarta.Id;
                forma.KartaZaIzmenu = izabranaKarta;

                forma.ShowDialog();

                PopuniKarteGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PopuniKarteGrid()
        {
            try
            {
                List<Karta>? lista = Kontroler.Instance.VratiSveKarte();

                if (lista != null && lista.Count > 0)
                {
                    var prikaz = lista.Select(k => new
                    {
                        Vrsta = k.VrstaKarte.ToString() == "Standardna" ? "Стандардна" : k.VrstaKarte.ToString() == "Paket" ? "Пакет" : "VIP",
                        Cena = k.Cena
                    }).ToList();

                    prikaziKarta.DgvKarte.DataSource = null;
                    prikaziKarta.DgvKarte.DataSource = prikaz;

                    if (prikaziKarta.DgvKarte.Columns["Id"] != null)
                        prikaziKarta.DgvKarte.Columns["Id"].Visible = false;

                    if (prikaziKarta.DgvKarte.Columns["Vrsta"] != null)
                        prikaziKarta.DgvKarte.Columns["Vrsta"].HeaderText = "Врста";

                    if (prikaziKarta.DgvKarte.Columns["Cena"] != null)
                        prikaziKarta.DgvKarte.Columns["Cena"].HeaderText = "Цена";
                }
                else
                {
                    prikaziKarta.DgvKarte.DataSource = null;
                    MessageBox.Show("Не постоје карте!",
                        "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Систем не може да учита карте: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
