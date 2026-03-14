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
    public partial class FormStavkeAgende : Form
    {
        public FormStavkeAgende()
        {
            InitializeComponent();
        }

        private Predavanje izabranoPredavanje;

        private void FormStavkeAgende_Load(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuStavkeAgende(this);
            KontrolerForma.Instance.PopuniVrsteAgende();

            if (IzabranoPredavanje != null)
            {
                KontrolerForma.Instance.PostaviPredavanjeZaStavke(IzabranoPredavanje);
                KontrolerForma.Instance.PopuniStavkeAgende();
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.SacuvajStavkuAgende();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.IzmeniStavkuAgende();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ObrisiStavkuAgende();
        }

        private void dgvStavke_SelectionChanged(object sender, EventArgs e)
        {
            KontrolerForma.Instance.PopuniPoljaZaIzmenuStavke();
        }

        private void FormStavkeAgende_FormClosed(object sender, FormClosedEventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuStavkeAgende(null);
        }

        public Predavanje IzabranoPredavanje
        {
            get { return izabranoPredavanje; }
            set { izabranoPredavanje = value; }
        }
    }
}
