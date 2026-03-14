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
            FormPrikaziUcesnik formaZaPrikazUcesnika = new FormPrikaziUcesnik();
            formaZaPrikazUcesnika.ShowDialog();
        }

        private void prikažiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPrikaziPredavanje formaZaPrikazPredavanja = new FormPrikaziPredavanje();
            formaZaPrikazPredavanja.ShowDialog();
        }

        private void ubaciToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormUnosPredavanje formaZaUnosPredavanja = new FormUnosPredavanje();
            formaZaUnosPredavanja.ShowDialog();
        }

        private void ubaciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormUnosPrijave formaZaUnosPrijave = new FormUnosPrijave();
            formaZaUnosPrijave.ShowDialog();
        }

        private void убациToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormUnosMesto formaMesto = new FormUnosMesto();
            formaMesto.ShowDialog();
        }

        private void прикажиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPrikaziMesto formPrikaziMesto = new FormPrikaziMesto();
            formPrikaziMesto.ShowDialog();
        }

        private void убациToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormUnosSala formSala = new FormUnosSala();
            formSala.ShowDialog();
        }

        private void прикажиToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormPrikaziSala formPrikaziSala = new FormPrikaziSala();
            formPrikaziSala.ShowDialog();
        }

        private void измениToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPrikaziKartа formKara = new FormPrikaziKartа();
            formKara.ShowDialog();
        }
    }
}
