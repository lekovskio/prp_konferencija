namespace Konferencija.Forme
{
    partial class FormUnosKarta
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
            cmbVrsta = new ComboBox();
            txtCena = new TextBox();
            btnSacuvaj = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // cmbVrsta
            // 
            cmbVrsta.FormattingEnabled = true;
            cmbVrsta.Location = new Point(191, 37);
            cmbVrsta.Name = "cmbVrsta";
            cmbVrsta.Size = new Size(182, 33);
            cmbVrsta.TabIndex = 0;
            // 
            // txtCena
            // 
            txtCena.Location = new Point(191, 86);
            txtCena.Name = "txtCena";
            txtCena.Size = new Size(102, 31);
            txtCena.TabIndex = 1;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(86, 146);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(238, 38);
            btnSacuvaj.TabIndex = 2;
            btnSacuvaj.Text = "Сачувај";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(113, 45);
            label1.Name = "label1";
            label1.Size = new Size(61, 25);
            label1.TabIndex = 3;
            label1.Text = "Врста:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(113, 89);
            label2.Name = "label2";
            label2.Size = new Size(57, 25);
            label2.TabIndex = 4;
            label2.Text = "Цена:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(299, 89);
            label3.Name = "label3";
            label3.Size = new Size(42, 25);
            label3.TabIndex = 5;
            label3.Text = "дин";
            // 
            // FormUnosKarta
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(507, 215);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSacuvaj);
            Controls.Add(txtCena);
            Controls.Add(cmbVrsta);
            Name = "FormUnosKarta";
            Text = "FormUnosKarta";
            FormClosed += FormUnosKarta_FormClosed;
            Load += FormUnosKarta_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbVrsta;
        private TextBox txtCena;
        private Button btnSacuvaj;
        private Label label1;
        private Label label2;
        private Label label3;

        public ComboBox CmbVrsta { get => cmbVrsta; set => cmbVrsta = value; }
        public TextBox TxtCena { get => txtCena; set => txtCena = value; }
        public Button BtnSacuvaj { get => btnSacuvaj; set => btnSacuvaj = value; }
        public Label Label1 { get => label1; set => label1 = value; }
        public Label Label2 { get => label2; set => label2 = value; }
        public Label Label3 { get => label3; set => label3 = value; }
    }
}