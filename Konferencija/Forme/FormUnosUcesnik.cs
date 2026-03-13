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
    public partial class FormUnosUcesnik : Form
    {


        public FormUnosUcesnik()
        {
            InitializeComponent();
        }

        private int? idUcesnikZaIzmenu = null;
        public int? IdUcesnikZaIzmenu
        {
            get { return idUcesnikZaIzmenu; }
            set { idUcesnikZaIzmenu = value; }
        }
        private object ucesnikZaIzmenu = null;
        public object UcesnikZaIzmenu
        {
            get { return ucesnikZaIzmenu; }
            set { ucesnikZaIzmenu = value; }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void rbFizicko_CheckedChanged(object sender, EventArgs e)
        {
            pnlFizicko.Visible = rbFizicko.Checked;
            pnlPravno.Visible = !rbFizicko.Checked;
        }

        private void rbPravno_CheckedChanged(object sender, EventArgs e)
        {
            pnlPravno.Visible = rbPravno.Checked;
            pnlFizicko.Visible = !rbPravno.Checked;
        }

        private void FormUnosUcesnik_Load(object sender, EventArgs e)
        {
            pnlFizicko.Visible = rbFizicko.Checked;
            pnlPravno.Visible = !rbFizicko.Checked;
            KontrolerForma.Instance.ZakaciFormuUcesnik(this);
            KontrolerForma.Instance.PopuniMesta();

            if (UcesnikZaIzmenu != null)
            {
                KontrolerForma.Instance.PopuniFormuZaIzmenu(UcesnikZaIzmenu);
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (IdUcesnikZaIzmenu == null)
            {
                KontrolerForma.Instance.SacuvajUcesnik();
            }
            else
            {
                KontrolerForma.Instance.IzmeniUcesnik(UcesnikZaIzmenu);
            }
        }

        private void FormUnosUcesnik_FormClosed(object sender, FormClosedEventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuUcesnik(null);

        }

        private void pnlPravno_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
