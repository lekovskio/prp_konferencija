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
    public partial class FormUnosMesto : Form
    {
        public FormUnosMesto()
        {
            InitializeComponent();
        }

        public int IdMestoZaIzmenu { get; set; }
        public Mesto MestoZaIzmenu { get; set; }

        private void FormUnosMesto_Load(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuMesto(this);

            if (MestoZaIzmenu != null)
            {
                KontrolerForma.Instance.PopuniFormuZaIzmenuMesta(MestoZaIzmenu);
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (MestoZaIzmenu == null)
            {
                KontrolerForma.Instance.SacuvajMesto();
            }
            else
            {
                KontrolerForma.Instance.IzmeniMesto(MestoZaIzmenu);
            }
        }

        private void FormUnosMesto_FormClosed(object sender, FormClosedEventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuMesto(null);
        }
    }
}
