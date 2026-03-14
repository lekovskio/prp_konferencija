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
    public partial class FormPrikaziMesto : Form
    {
        public FormPrikaziMesto()
        {
            InitializeComponent();
        }



        private void FormPrikaziMesto_Load(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuMestoPrikaz(this);
            KontrolerForma.Instance.PopuniMestaGrid();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.OtvoriFormuZaIzmenuMesta();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ObrisiMesto();
        }

        private void FormPrikaziMesto_FormClosed(object sender, FormClosedEventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuMestoPrikaz(null);
        }
    }
}
