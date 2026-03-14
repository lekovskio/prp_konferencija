namespace Konferencija.Forme
{
    partial class FormPrikaziKartа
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
            dgvKarte = new DataGridView();
            btnIzmeni = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKarte).BeginInit();
            SuspendLayout();
            // 
            // dgvKarte
            // 
            dgvKarte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKarte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKarte.Location = new Point(40, 24);
            dgvKarte.MultiSelect = false;
            dgvKarte.Name = "dgvKarte";
            dgvKarte.ReadOnly = true;
            dgvKarte.RowHeadersVisible = false;
            dgvKarte.RowHeadersWidth = 62;
            dgvKarte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKarte.Size = new Size(707, 101);
            dgvKarte.TabIndex = 0;
            // 
            // btnIzmeni
            // 
            btnIzmeni.Location = new Point(221, 139);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(339, 44);
            btnIzmeni.TabIndex = 1;
            btnIzmeni.Text = "Измени";
            btnIzmeni.UseVisualStyleBackColor = true;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // FormPrikaziKartа
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(768, 208);
            Controls.Add(btnIzmeni);
            Controls.Add(dgvKarte);
            Name = "FormPrikaziKartа";
            Text = "FormIzmenaKarte";
            FormClosed += FormPrikaziKartа_FormClosed;
            Load += FormPrikaziKartа_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKarte).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvKarte;
        private Button btnIzmeni;

        public DataGridView DgvKarte { get => dgvKarte; set => dgvKarte = value; }
        public Button BtnIzmeni { get => btnIzmeni; set => btnIzmeni = value; }
    }
}