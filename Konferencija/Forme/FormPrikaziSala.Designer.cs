namespace Konferencija.Forme
{
    partial class FormPrikaziSala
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
            dgvSale = new DataGridView();
            btnIzmeni = new Button();
            btnObrisi = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSale).BeginInit();
            SuspendLayout();
            // 
            // dgvSale
            // 
            dgvSale.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSale.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSale.Location = new Point(31, 26);
            dgvSale.MultiSelect = false;
            dgvSale.Name = "dgvSale";
            dgvSale.ReadOnly = true;
            dgvSale.RowHeadersVisible = false;
            dgvSale.RowHeadersWidth = 62;
            dgvSale.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSale.Size = new Size(396, 245);
            dgvSale.TabIndex = 0;
            // 
            // btnIzmeni
            // 
            btnIzmeni.Location = new Point(33, 300);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(176, 44);
            btnIzmeni.TabIndex = 1;
            btnIzmeni.Text = "Измени";
            btnIzmeni.UseVisualStyleBackColor = true;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(251, 300);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(176, 44);
            btnObrisi.TabIndex = 2;
            btnObrisi.Text = "Обриши";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // FormPrikaziSala
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(475, 378);
            Controls.Add(btnObrisi);
            Controls.Add(btnIzmeni);
            Controls.Add(dgvSale);
            Name = "FormPrikaziSala";
            Text = "FormPrikaziSala";
            FormClosed += FormPrikaziSala_FormClosed;
            Load += FormPrikaziSala_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSale).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvSale;
        private Button btnIzmeni;
        private Button btnObrisi;

        public DataGridView DgvSale { get => dgvSale; set => dgvSale = value; }
        public Button BtnIzmeni { get => btnIzmeni; set => btnIzmeni = value; }
        public Button BtnObrisi { get => btnObrisi; set => btnObrisi = value; }
    }
}