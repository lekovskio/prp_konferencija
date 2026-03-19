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
    public partial class FormUnosPredavanje : Form
    {
        private int? idPredavanjeZaIzmenu = null;
        public int? IdPredavanjeZaIzmenu
        {
            get { return idPredavanjeZaIzmenu; }
            set { idPredavanjeZaIzmenu = value; }
        }

        private Predavanje predavanjeZaIzmenu = null;
        public Predavanje PredavanjeZaIzmenu
        {
            get { return predavanjeZaIzmenu; }
            set { predavanjeZaIzmenu = value; }
        }
        public FormUnosPredavanje()
        {
            InitializeComponent();
        }

        private void FormUnosPredavanje_Load(object sender, EventArgs e)
        {
            DtpDatum.Format = DateTimePickerFormat.Custom;
            DtpDatum.CustomFormat = "dd.MM.yyyy";

            DtpVreme.Format = DateTimePickerFormat.Custom;
            DtpVreme.CustomFormat = "HH:mm";

            KontrolerForma.Instance.ZakaciFormuPredavanje(this);
            KontrolerForma.Instance.PopuniSale();

            if (PredavanjeZaIzmenu != null)
            {
                KontrolerForma.Instance.PopuniFormuZaIzmenuPredavanja(PredavanjeZaIzmenu);
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (IdPredavanjeZaIzmenu == null)
            {
                KontrolerForma.Instance.SacuvajPredavanje();
            }
            else
            {
                KontrolerForma.Instance.IzmeniPredavanje(PredavanjeZaIzmenu);
            }
        }

        private void FormUnosPredavanje_FormClosed(object sender, FormClosedEventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuPredavanje(null);
        }
    }
}
