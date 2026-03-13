namespace Konferencija.Forme
{
    partial class FormPrikaziUcesnik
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
            dgvUcesnici = new DataGridView();
            btnObrisi = new Button();
            btnIzmeni = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUcesnici).BeginInit();
            SuspendLayout();
            // 
            // dgvUcesnici
            // 
            dgvUcesnici.AllowUserToAddRows = false;
            dgvUcesnici.AllowUserToDeleteRows = false;
            dgvUcesnici.AllowUserToResizeColumns = false;
            dgvUcesnici.AllowUserToResizeRows = false;
            dgvUcesnici.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUcesnici.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUcesnici.Location = new Point(12, 12);
            dgvUcesnici.Name = "dgvUcesnici";
            dgvUcesnici.RowHeadersVisible = false;
            dgvUcesnici.RowHeadersWidth = 62;
            dgvUcesnici.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUcesnici.Size = new Size(1014, 268);
            dgvUcesnici.TabIndex = 0;
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(22, 300);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(332, 49);
            btnObrisi.TabIndex = 1;
            btnObrisi.Text = "Обриши";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnIzmeni
            // 
            btnIzmeni.Location = new Point(694, 300);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(332, 49);
            btnIzmeni.TabIndex = 2;
            btnIzmeni.Text = "Измени";
            btnIzmeni.UseVisualStyleBackColor = true;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // FormPrikaziUcesnik
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1038, 379);
            Controls.Add(btnIzmeni);
            Controls.Add(btnObrisi);
            Controls.Add(dgvUcesnici);
            Name = "FormPrikaziUcesnik";
            Text = "Учесник";
            Load += FormPrikaziUcesnik_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUcesnici).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvUcesnici;
        private Button btnObrisi;
        private Button btnIzmeni;

        public DataGridView DgvUcesnici { get => dgvUcesnici; set => dgvUcesnici = value; }
        public Button BtnObrisi { get => btnObrisi; set => btnObrisi = value; }
        public Button BtnIzmeni { get => btnIzmeni; set => btnIzmeni = value; }
    }
}