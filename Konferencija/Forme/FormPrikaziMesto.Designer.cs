namespace Konferencija.Forme
{
    partial class FormPrikaziMesto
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
            dgvMesta = new DataGridView();
            btnIzmeni = new Button();
            btnObrisi = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMesta).BeginInit();
            SuspendLayout();
            // 
            // dgvMesta
            // 
            dgvMesta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMesta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMesta.Location = new Point(33, 12);
            dgvMesta.MultiSelect = false;
            dgvMesta.Name = "dgvMesta";
            dgvMesta.ReadOnly = true;
            dgvMesta.RowHeadersVisible = false;
            dgvMesta.RowHeadersWidth = 62;
            dgvMesta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMesta.Size = new Size(456, 327);
            dgvMesta.TabIndex = 0;
            // 
            // btnIzmeni
            // 
            btnIzmeni.Location = new Point(35, 357);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(230, 54);
            btnIzmeni.TabIndex = 1;
            btnIzmeni.Text = "Измени";
            btnIzmeni.UseVisualStyleBackColor = true;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(271, 357);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(224, 54);
            btnObrisi.TabIndex = 2;
            btnObrisi.Text = "Обриши";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // FormPrikaziMesto
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 450);
            Controls.Add(btnObrisi);
            Controls.Add(btnIzmeni);
            Controls.Add(dgvMesta);
            Name = "FormPrikaziMesto";
            Text = "FormPrikaziMesto";
            FormClosed += FormPrikaziMesto_FormClosed;
            Load += FormPrikaziMesto_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMesta).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvMesta;
        private Button btnIzmeni;
        private Button btnObrisi;

        public DataGridView DgvMesta { get => dgvMesta; set => dgvMesta = value; }
        public Button BtnIzmeni { get => btnIzmeni; set => btnIzmeni = value; }
        public Button BtnObrisi { get => btnObrisi; set => btnObrisi = value; }
    }
}