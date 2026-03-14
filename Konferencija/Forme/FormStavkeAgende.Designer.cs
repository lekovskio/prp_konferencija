namespace Konferencija.Forme
{
    partial class FormStavkeAgende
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnDodaj = new Button();
            txtRb = new TextBox();
            cmbVrsta = new ComboBox();
            txtTrajanje = new TextBox();
            btnIzmeni = new Button();
            btnObrisi = new Button();
            dgvStavke = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStavke).BeginInit();
            SuspendLayout();
            // 
            // lblPredavanje
            // 
            lblPredavanje.AutoSize = true;
            lblPredavanje.Location = new Point(36, 22);
            lblPredavanje.Name = "lblPredavanje";
            lblPredavanje.Size = new Size(111, 25);
            lblPredavanje.TabIndex = 0;
            lblPredavanje.Text = "Предавање:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 94);
            label2.Name = "label2";
            label2.Size = new Size(106, 25);
            label2.TabIndex = 1;
            label2.Text = "Редни број:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 145);
            label3.Name = "label3";
            label3.Size = new Size(130, 25);
            label3.TabIndex = 2;
            label3.Text = "Врста трајање:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(60, 197);
            label4.Name = "label4";
            label4.Size = new Size(82, 25);
            label4.TabIndex = 3;
            label4.Text = "Трајање:";
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(30, 265);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(309, 42);
            btnDodaj.TabIndex = 4;
            btnDodaj.Text = "Додај";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // txtRb
            // 
            txtRb.Location = new Point(157, 94);
            txtRb.Name = "txtRb";
            txtRb.Size = new Size(182, 31);
            txtRb.TabIndex = 5;
            // 
            // cmbVrsta
            // 
            cmbVrsta.FormattingEnabled = true;
            cmbVrsta.Location = new Point(157, 147);
            cmbVrsta.Name = "cmbVrsta";
            cmbVrsta.Size = new Size(182, 33);
            cmbVrsta.TabIndex = 6;
            // 
            // txtTrajanje
            // 
            txtTrajanje.Location = new Point(157, 197);
            txtTrajanje.Name = "txtTrajanje";
            txtTrajanje.Size = new Size(182, 31);
            txtTrajanje.TabIndex = 7;
            // 
            // btnIzmeni
            // 
            btnIzmeni.Location = new Point(30, 313);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(309, 42);
            btnIzmeni.TabIndex = 8;
            btnIzmeni.Text = "Измени";
            btnIzmeni.UseVisualStyleBackColor = true;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(30, 361);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(309, 42);
            btnObrisi.TabIndex = 9;
            btnObrisi.Text = "Обриши";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // dgvStavke
            // 
            dgvStavke.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStavke.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStavke.Location = new Point(354, 94);
            dgvStavke.MultiSelect = false;
            dgvStavke.Name = "dgvStavke";
            dgvStavke.ReadOnly = true;
            dgvStavke.RowHeadersVisible = false;
            dgvStavke.RowHeadersWidth = 62;
            dgvStavke.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStavke.Size = new Size(434, 309);
            dgvStavke.TabIndex = 10;
            dgvStavke.SelectionChanged += dgvStavke_SelectionChanged;
            // 
            // FormStavkeAgende
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 433);
            Controls.Add(dgvStavke);
            Controls.Add(btnObrisi);
            Controls.Add(btnIzmeni);
            Controls.Add(txtTrajanje);
            Controls.Add(cmbVrsta);
            Controls.Add(txtRb);
            Controls.Add(btnDodaj);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblPredavanje);
            Name = "FormStavkeAgende";
            Text = "FormStavkeAgende";
            FormClosed += FormStavkeAgende_FormClosed;
            Load += FormStavkeAgende_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStavke).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPredavanje;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnDodaj;
        private TextBox txtRb;
        private ComboBox cmbVrsta;
        private TextBox txtTrajanje;
        private Button btnIzmeni;
        private Button btnObrisi;
        private DataGridView dgvStavke;

        public Label LblPredavanje { get => lblPredavanje; set => lblPredavanje = value; }
        public Label Label2 { get => label2; set => label2 = value; }
        public Label Label3 { get => label3; set => label3 = value; }
        public Label Label4 { get => label4; set => label4 = value; }
        public Button BtnDodaj { get => btnDodaj; set => btnDodaj = value; }
        public TextBox TxtRb { get => txtRb; set => txtRb = value; }
        public ComboBox CmbVrsta { get => cmbVrsta; set => cmbVrsta = value; }
        public TextBox TxtTrajanje { get => txtTrajanje; set => txtTrajanje = value; }
        public Button BtnIzmeni { get => btnIzmeni; set => btnIzmeni = value; }
        public Button BtnObrisi { get => btnObrisi; set => btnObrisi = value; }
        public DataGridView DgvStavke { get => dgvStavke; set => dgvStavke = value; }
    }
}