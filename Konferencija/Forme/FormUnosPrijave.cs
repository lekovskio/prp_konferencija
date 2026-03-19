using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Konferencija.Forme
{
    public partial class FormUnosPrijave : Form
    {
        public FormUnosPrijave()
        {
            InitializeComponent();
        }

        private void FormUnosPrijave_Load(object sender, EventArgs e)
        {
            DtpDatum.Format = DateTimePickerFormat.Custom;
            DtpDatum.CustomFormat = "dd.MM.yyyy";

            KontrolerForma.Instance.ZakaciFormuUnosPrijave(this);
            KontrolerForma.Instance.PopuniVrsteKarataZaUnosPrijave();
            KontrolerForma.Instance.PopuniPredavanjaZaPrijave();
            KontrolerForma.Instance.PopuniUcesnikeZaUnosPrijave();

            if (cmbPredavanje.SelectedItem != null)
            {
                KontrolerForma.Instance.PostaviIzabranoPredavanjeIzCombo();
            }
        }

        private void cmbPredavanje_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPredavanje.SelectedItem != null)
            {
                KontrolerForma.Instance.PostaviIzabranoPredavanjeIzCombo();
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.SacuvajPrijavuSaPredavanjem();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ObrisiPrijavuSaUnosForme();
        }

        private void FormUnosPrijave_FormClosed(object sender, FormClosedEventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuUnosPrijave(null);
        }
    }
}
