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
    public partial class FormUnosKarta : Form
    {
        public FormUnosKarta()
        {
            InitializeComponent();
        }

        public int IdKartaZaIzmenu { get; set; }
        public Karta KartaZaIzmenu { get; set; }

        private void FormUnosKarta_Load(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuKarta(this);
            KontrolerForma.Instance.PopuniVrsteKarata();

            if (KartaZaIzmenu != null)
            {
                KontrolerForma.Instance.PopuniFormuZaIzmenuKarte(KartaZaIzmenu);
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (KartaZaIzmenu == null)
            {
                //KontrolerForma.Instance.SacuvajKartu();
            }
            else
            {
                KontrolerForma.Instance.IzmeniKartu(KartaZaIzmenu);
            }
        }

        private void FormUnosKarta_FormClosed(object sender, FormClosedEventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuKarta(null);
        }
    }
}
