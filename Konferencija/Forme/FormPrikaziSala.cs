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
    public partial class FormPrikaziSala : Form
    {
        public FormPrikaziSala()
        {
            InitializeComponent();
        }

        private void FormPrikaziSala_Load(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuSalaPrikaz(this);
            KontrolerForma.Instance.PopuniSaleGrid();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.OtvoriFormuZaIzmenuSale();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ObrisiSalu();
        }

        private void FormPrikaziSala_FormClosed(object sender, FormClosedEventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuSalaPrikaz(null);
        }
    }
}
