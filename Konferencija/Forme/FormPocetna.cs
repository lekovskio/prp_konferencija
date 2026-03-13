using Konferencija.Forme;

namespace Konferencija
{
    public partial class FormPocetna : Form
    {
        public FormPocetna()
        {
            InitializeComponent();
        }

        private void prijavaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fizičkoLiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormUnosUcesnik formaZaUnos = new FormUnosUcesnik();
            formaZaUnos.ShowDialog();
        }

        private void prikažiToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormPrikaziUcesnik formaZaPrikaz = new FormPrikaziUcesnik();
            formaZaPrikaz.ShowDialog();
        }
    }
}
