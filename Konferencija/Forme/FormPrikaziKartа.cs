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
    public partial class FormPrikaziKartа : Form
    {
        public FormPrikaziKartа()
        {
            InitializeComponent();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.OtvoriFormuZaIzmenuKarte();
        }

        private void FormPrikaziKartа_Load(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuKartaPrikaz(this);
            KontrolerForma.Instance.PopuniKarteGrid();
        }

        private void FormPrikaziKartа_FormClosed(object sender, FormClosedEventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuKartaPrikaz(null);
        }
    }
}
