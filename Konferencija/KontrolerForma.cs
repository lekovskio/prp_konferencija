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
                    MessageBox.Show("Ne postoje mesta!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne može da učita mesta: " + ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        internal void SacuvajUcesnik()
        {
            if (!ValidacijaUnosUcesnik())
            {
                MessageBox.Show("Molimo Vas da popunite sva polja!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                MessageBox.Show("Uspešno sačuvano!", "Obaveštenje",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message);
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

                    prikaziUcesnik.DgvUcesnici.Columns["Identitet"].HeaderText = "Ime i prezime / Naziv firme";
                    prikaziUcesnik.DgvUcesnici.Columns["Tip"].HeaderText = "Kategorija";
                    prikaziUcesnik.DgvUcesnici.Columns["Pin"].HeaderText = "JMBG / PIB";
                    prikaziUcesnik.DgvUcesnici.Columns["Id"].Visible = false;
                }
                else
                {
                    MessageBox.Show("Ne postoje učesnici!","Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne može da učita učesnike: " + ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        internal void ObrisiUcesnik()
        {
            try
            {
                if (prikaziUcesnik.DgvUcesnici.SelectedRows.Count > 0)
                {
                    int id = (int)prikaziUcesnik.DgvUcesnici.SelectedRows[0].Cells["Id"].Value;


                    if (MessageBox.Show("Obriši?", "Potvrda", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        Kontroler.Instance.ObrisiUcesnik(id);
                        MessageBox.Show("Uspešno obrisan učesnik!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        PopuniUcesnike();
                    }

                }
                else
                {
                    MessageBox.Show("Morati oznaciti učesnika za brisanje!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message);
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
                    forma.Text = "Izmena učesnika";
                    forma.IdUcesnikZaIzmenu = id;
                    forma.UcesnikZaIzmenu = ucesnik;

                    forma.ShowDialog();

                    PopuniUcesnike();
                }
                else
                {
                    MessageBox.Show("Morate označiti učesnika za izmenu!", "Obaveštenje",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message);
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
                MessageBox.Show("Molimo Vas da popunite sva polja!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                MessageBox.Show("Učesnik je uspešno izmenjen!", "Obaveštenje",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ubaciUcesnik.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message);
            }
        }
    }
}
