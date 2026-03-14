namespace Konferencija.Forme
{
    partial class FormPrikaziPredavanje
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNaslov = new Label();
            dgvPredavanja = new DataGridView();
            btnDodaj = new Button();
            btnObrisi = new Button();
            btnIzmeni = new Button();
            btnStavke = new Button();
            btnPrijave = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPredavanja).BeginInit();
            SuspendLayout();
            // 
            // lblNaslov
            // 
            lblNaslov.AutoSize = true;
            lblNaslov.Location = new Point(53, 23);
            lblNaslov.Name = "lblNaslov";
            lblNaslov.Size = new Size(177, 25);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Преглед предавања";
            // 
            // dgvPredavanja
            // 
            dgvPredavanja.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPredavanja.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPredavanja.Location = new Point(25, 64);
            dgvPredavanja.MultiSelect = false;
            dgvPredavanja.Name = "dgvPredavanja";
            dgvPredavanja.ReadOnly = true;
            dgvPredavanja.RowHeadersVisible = false;
            dgvPredavanja.RowHeadersWidth = 62;
            dgvPredavanja.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPredavanja.Size = new Size(1188, 288);
            dgvPredavanja.TabIndex = 1;
            dgvPredavanja.CellFormatting += dgvPredavanja_CellFormatting;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(25, 368);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(237, 44);
            btnDodaj.TabIndex = 2;
            btnDodaj.Text = "Додај";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(268, 368);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(223, 44);
            btnObrisi.TabIndex = 3;
            btnObrisi.Text = "Обриши";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnIzmeni
            // 
            btnIzmeni.Location = new Point(497, 368);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(246, 44);
            btnIzmeni.TabIndex = 4;
            btnIzmeni.Text = "Измени";
            btnIzmeni.UseVisualStyleBackColor = true;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // btnStavke
            // 
            btnStavke.Location = new Point(749, 368);
            btnStavke.Name = "btnStavke";
            btnStavke.Size = new Size(229, 44);
            btnStavke.TabIndex = 5;
            btnStavke.Text = "Агенда";
            btnStavke.UseVisualStyleBackColor = true;
            btnStavke.Click += btnStavke_Click;
            // 
            // btnPrijave
            // 
            btnPrijave.Location = new Point(984, 368);
            btnPrijave.Name = "btnPrijave";
            btnPrijave.Size = new Size(229, 44);
            btnPrijave.TabIndex = 6;
            btnPrijave.Text = "Пријаве";
            btnPrijave.UseVisualStyleBackColor = true;
            btnPrijave.Click += btnPrijave_Click;
            // 
            // FormPrikaziPredavanje
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1239, 450);
            Controls.Add(btnPrijave);
            Controls.Add(btnStavke);
            Controls.Add(btnIzmeni);
            Controls.Add(btnObrisi);
            Controls.Add(btnDodaj);
            Controls.Add(dgvPredavanja);
            Controls.Add(lblNaslov);
            Name = "FormPrikaziPredavanje";
            Text = "FormPrikaziPredavanje";
            FormClosed += FormPrikaziPredavanje_FormClosed;
            Load += FormPrikaziPredavanje_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvPredavanja).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNaslov;
        private DataGridView dgvPredavanja;
        private Button btnDodaj;
        private Button btnObrisi;
        private Button btnIzmeni;
        private Button btnStavke;
        private Button btnPrijave;

        public Label LblNaslov { get => lblNaslov; set => lblNaslov = value; }
        public DataGridView DgvPredavanja { get => dgvPredavanja; set => dgvPredavanja = value; }
        public Button BtnDodaj { get => btnDodaj; set => btnDodaj = value; }
        public Button BtnObrisi { get => btnObrisi; set => btnObrisi = value; }
        public Button BtnIzmeni { get => btnIzmeni; set => btnIzmeni = value; }
        public Button BtnStavke { get => btnStavke; set => btnStavke = value; }
        public Button BtnPrijave { get => btnPrijave; set => btnPrijave = value; }
    }
}