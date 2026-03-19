using Domen;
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
    public partial class FormPrijave : Form
    {
        public FormPrijave()
        {
            InitializeComponent();
        }

        private Predavanje izabranoPredavanje;

        private void FormPrijave_Load(object sender, EventArgs e)
        {
            DtpDatum.Format = DateTimePickerFormat.Custom;
            DtpDatum.CustomFormat = "dd.MM.yyyy";

            KontrolerForma.Instance.ZakaciFormuPrijave(this);

            if (IzabranoPredavanje != null)
            {
                KontrolerForma.Instance.PostaviPredavanjeZaPrijave(IzabranoPredavanje);
                KontrolerForma.Instance.PopuniUcesnikeZaPrijave();
                KontrolerForma.Instance.PopuniPrijave();
                KontrolerForma.Instance.PopuniVrsteKarataZaPrijave();
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.SacuvajPrijavu();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ObrisiPrijavu();
        }

        private void FormPrijave_FormClosed(object sender, FormClosedEventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuPrijave(null);
        }

        public Predavanje IzabranoPredavanje
        {
            get { return izabranoPredavanje; }
            set { izabranoPredavanje = value; }
        }


    }
}
