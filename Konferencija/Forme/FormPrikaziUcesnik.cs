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
    public partial class FormPrikaziUcesnik : Form
    {
        public FormPrikaziUcesnik()
        {
            InitializeComponent();
        }

        private void FormPrikaziUcesnik_Load(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuUcesnikPrikaz(this);
            KontrolerForma.Instance.PopuniUcesnike();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ObrisiUcesnik();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.OtvoriFormuZaIzmenuUcesnika();
        }
    }
}
