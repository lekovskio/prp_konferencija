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
    public partial class FormPrikaziPredavanje : Form
    {
        public FormPrikaziPredavanje()
        {
            InitializeComponent();
        }

        private void FormPrikaziPredavanje_Load_1(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuPredavanjePrikaz(this);
            KontrolerForma.Instance.PopuniPredavanja();
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            FormUnosPredavanje forma = new FormUnosPredavanje();
            forma.Text = "Унос предавања";
            forma.ShowDialog();

            KontrolerForma.Instance.PopuniPredavanja();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.OtvoriFormuZaIzmenuPredavanja();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            KontrolerForma.Instance.ObrisiPredavanje();
        }

        private void FormPrikaziPredavanje_FormClosed(object sender, FormClosedEventArgs e)
        {
            KontrolerForma.Instance.ZakaciFormuPredavanjePrikaz(null);
        }

        private void btnStavke_Click(object sender, EventArgs e)
        {
            try
            {
                if (DgvPredavanja.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Морате означити предавање!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Predavanje izabranoPredavanje =
                    (Predavanje)DgvPredavanja.SelectedRows[0].DataBoundItem;

                FormStavkeAgende forma = new FormStavkeAgende();
                forma.Text = "Ставке агенде";
                forma.IzabranoPredavanje = izabranoPredavanje;
                forma.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPredavanja_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
        }

        private void btnPrijave_Click(object sender, EventArgs e)
        {
            try
            {
                if (DgvPredavanja.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Морате означити предавање!",
                        "Обавештење", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Predavanje izabranoPredavanje =
                    (Predavanje)DgvPredavanja.SelectedRows[0].DataBoundItem;

                FormPrijave forma = new FormPrijave();
                forma.Text = "Пријаве";
                forma.IzabranoPredavanje = izabranoPredavanje;
                forma.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка: " + ex.Message,
                    "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
