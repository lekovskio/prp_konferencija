namespace Konferencija.Forme
{
    partial class FormPrijave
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
            lblPredavanje = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            cmbUcesnik = new ComboBox();
            cmbKarta = new ComboBox();
            dtpDatum = new DateTimePicker();
            btnDodaj = new Button();
            btnObrisi = new Button();
            dgvPrijave = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPrijave).BeginInit();
            SuspendLayout();
            // 
            // lblPredavanje
            // 
            lblPredavanje.AutoSize = true;
            lblPredavanje.Location = new Point(26, 23);
            lblPredavanje.Name = "lblPredavanje";
            lblPredavanje.Size = new Size(111, 25);
            lblPredavanje.TabIndex = 0;
            lblPredavanje.Text = "Предавање:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 79);
            label1.Name = "label1";
            label1.Size = new Size(82, 25);
            label1.TabIndex = 1;
            label1.Text = "Учесник:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 131);
            label2.Name = "label2";
            label2.Size = new Size(62, 25);
            label2.TabIndex = 2;
            label2.Text = "Карте:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 186);
            label3.Name = "label3";
            label3.Size = new Size(66, 25);
            label3.TabIndex = 3;
            label3.Text = "Датум:";
            // 
            // cmbUcesnik
            // 
            cmbUcesnik.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUcesnik.FormattingEnabled = true;
            cmbUcesnik.Location = new Point(114, 76);
            cmbUcesnik.Name = "cmbUcesnik";
            cmbUcesnik.Size = new Size(299, 33);
            cmbUcesnik.TabIndex = 4;
            // 
            // cmbKarta
            // 
            cmbKarta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKarta.FormattingEnabled = true;
            cmbKarta.Location = new Point(114, 131);
            cmbKarta.Name = "cmbKarta";
            cmbKarta.Size = new Size(299, 33);
            cmbKarta.TabIndex = 5;
            // 
            // dtpDatum
            // 
            dtpDatum.CustomFormat = "dd.MM.yyyy";
            dtpDatum.Format = DateTimePickerFormat.Short;
            dtpDatum.Location = new Point(114, 186);
            dtpDatum.Name = "dtpDatum";
            dtpDatum.Size = new Size(299, 31);
            dtpDatum.TabIndex = 6;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(30, 245);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(383, 51);
            btnDodaj.TabIndex = 7;
            btnDodaj.Text = "Додај";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(30, 302);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(383, 49);
            btnObrisi.TabIndex = 8;
            btnObrisi.Text = "Обриши";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // dgvPrijave
            // 
            dgvPrijave.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrijave.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrijave.Location = new Point(453, 71);
            dgvPrijave.MultiSelect = false;
            dgvPrijave.Name = "dgvPrijave";
            dgvPrijave.ReadOnly = true;
            dgvPrijave.RowHeadersVisible = false;
            dgvPrijave.RowHeadersWidth = 62;
            dgvPrijave.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrijave.Size = new Size(838, 280);
            dgvPrijave.TabIndex = 9;
            // 
            // FormPrijave
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1319, 380);
            Controls.Add(dgvPrijave);
            Controls.Add(btnObrisi);
            Controls.Add(btnDodaj);
            Controls.Add(dtpDatum);
            Controls.Add(cmbKarta);
            Controls.Add(cmbUcesnik);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblPredavanje);
            Name = "FormPrijave";
            Text = "FormPrijave";
            FormClosed += FormPrijave_FormClosed;
            Load += FormPrijave_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPrijave).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPredavanje;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cmbUcesnik;
        private ComboBox cmbKarta;
        private DateTimePicker dtpDatum;
        private Button btnDodaj;
        private Button btnObrisi;
        private DataGridView dgvPrijave;

        public Label LblPredavanje { get => lblPredavanje; set => lblPredavanje = value; }
        public Label Label1 { get => label1; set => label1 = value; }
        public Label Label2 { get => label2; set => label2 = value; }
        public Label Label3 { get => label3; set => label3 = value; }
        public ComboBox CmbUcesnik { get => cmbUcesnik; set => cmbUcesnik = value; }
        public ComboBox CmbKarta { get => cmbKarta; set => cmbKarta = value; }
        public DateTimePicker DtpDatum { get => dtpDatum; set => dtpDatum = value; }
        public Button BtnDodaj { get => btnDodaj; set => btnDodaj = value; }
        public Button BtnObrisi { get => btnObrisi; set => btnObrisi = value; }
        public DataGridView DgvPrijave { get => dgvPrijave; set => dgvPrijave = value; }
    }
}