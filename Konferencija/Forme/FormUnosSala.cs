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
    public partial class FormUnosSala : Form
    {
        public FormUnosSala()
        {
            InitializeComponent();
        }

        public int IdSalaZaIzmenu { get; set; }
        public Sala SalaZaIzmenu { get; set; }


        private void FormUnosSala_Load(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuSala(this);

            if (SalaZaIzmenu != null)
            {
                KontrolerForma.Instance.PopuniFormuZaIzmenuSale(SalaZaIzmenu);
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (SalaZaIzmenu == null)
            {
                KontrolerForma.Instance.SacuvajSalu();
            }
            else
            {
                KontrolerForma.Instance.IzmeniSalu(SalaZaIzmenu);
            }
        }

        private void FormUnosSala_FormClosed(object sender, FormClosedEventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuSala(null);
        }
    }
}
