namespace Konferencija.Forme
{
    partial class FormUnosPrijave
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
            dgvPrijave = new DataGridView();
            btnObrisi = new Button();
            btnDodaj = new Button();
            dtpDatum = new DateTimePicker();
            cmbKarta = new ComboBox();
            cmbUcesnik = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lblPredavanje = new Label();
            cmbPredavanje = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvPrijave).BeginInit();
            SuspendLayout();
            // 
            // dgvPrijave
            // 
            dgvPrijave.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrijave.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrijave.Location = new Point(454, 84);
            dgvPrijave.MultiSelect = false;
            dgvPrijave.Name = "dgvPrijave";
            dgvPrijave.ReadOnly = true;
            dgvPrijave.RowHeadersVisible = false;
            dgvPrijave.RowHeadersWidth = 62;
            dgvPrijave.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrijave.Size = new Size(838, 280);
            dgvPrijave.TabIndex = 19;
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(31, 315);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(383, 49);
            btnObrisi.TabIndex = 18;
            btnObrisi.Text = "Обриши";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(31, 258);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(383, 51);
            btnDodaj.TabIndex = 17;
            btnDodaj.Text = "Додај";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // dtpDatum
            // 
            dtpDatum.CustomFormat = "dd.MM.yyyy";
            dtpDatum.Format = DateTimePickerFormat.Short;
            dtpDatum.Location = new Point(115, 199);
            dtpDatum.Name = "dtpDatum";
            dtpDatum.Size = new Size(299, 31);
            dtpDatum.TabIndex = 16;
            // 
            // cmbKarta
            // 
            cmbKarta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKarta.FormattingEnabled = true;
            cmbKarta.Location = new Point(115, 144);
            cmbKarta.Name = "cmbKarta";
            cmbKarta.Size = new Size(299, 33);
            cmbKarta.TabIndex = 15;
            // 
            // cmbUcesnik
            // 
            cmbUcesnik.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUcesnik.FormattingEnabled = true;
            cmbUcesnik.Location = new Point(115, 89);
            cmbUcesnik.Name = "cmbUcesnik";
            cmbUcesnik.Size = new Size(299, 33);
            cmbUcesnik.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 199);
            label3.Name = "label3";
            label3.Size = new Size(66, 25);
            label3.TabIndex = 13;
            label3.Text = "Датум:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 144);
            label2.Name = "label2";
            label2.Size = new Size(62, 25);
            label2.TabIndex = 12;
            label2.Text = "Карте:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 92);
            label1.Name = "label1";
            label1.Size = new Size(82, 25);
            label1.TabIndex = 11;
            label1.Text = "Учесник:";
            // 
            // lblPredavanje
            // 
            lblPredavanje.AutoSize = true;
            lblPredavanje.Location = new Point(27, 22);
            lblPredavanje.Name = "lblPredavanje";
            lblPredavanje.Size = new Size(111, 25);
            lblPredavanje.TabIndex = 10;
            lblPredavanje.Text = "Предавање:";
            // 
            // cmbPredavanje
            // 
            cmbPredavanje.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPredavanje.FormattingEnabled = true;
            cmbPredavanje.Location = new Point(144, 19);
            cmbPredavanje.Name = "cmbPredavanje";
            cmbPredavanje.Size = new Size(581, 33);
            cmbPredavanje.TabIndex = 20;
            cmbPredavanje.SelectedIndexChanged += cmbPredavanje_SelectedIndexChanged;
            // 
            // FormUnosPrijave
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1321, 397);
            Controls.Add(cmbPredavanje);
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
            Name = "FormUnosPrijave";
            Text = "FormUnosPrijave";
            FormClosed += FormUnosPrijave_FormClosed;
            Load += FormUnosPrijave_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPrijave).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPrijave;
        private Button btnObrisi;
        private Button btnDodaj;
        private DateTimePicker dtpDatum;
        private ComboBox cmbKarta;
        private ComboBox cmbUcesnik;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label lblPredavanje;
        private ComboBox cmbPredavanje;

        public DataGridView DgvPrijave { get => dgvPrijave; set => dgvPrijave = value; }
        public Button BtnObrisi { get => btnObrisi; set => btnObrisi = value; }
        public Button BtnDodaj { get => btnDodaj; set => btnDodaj = value; }
        public DateTimePicker DtpDatum { get => dtpDatum; set => dtpDatum = value; }
        public ComboBox CmbKarta { get => cmbKarta; set => cmbKarta = value; }
        public ComboBox CmbUcesnik { get => cmbUcesnik; set => cmbUcesnik = value; }
        public Label Label3 { get => label3; set => label3 = value; }
        public Label Label2 { get => label2; set => label2 = value; }
        public Label Label1 { get => label1; set => label1 = value; }
        public Label LblPredavanje { get => lblPredavanje; set => lblPredavanje = value; }
        public ComboBox CmbPredavanje { get => cmbPredavanje; set => cmbPredavanje = value; }
    }
}