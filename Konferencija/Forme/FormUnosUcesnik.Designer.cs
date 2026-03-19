namespace Konferencija.Forme
{
    partial class FormUnosUcesnik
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
            txtEmail = new TextBox();
            txtAdresa = new TextBox();
            btnSacuvaj = new Button();
            label1 = new Label();
            label2 = new Label();
            cmbMesto = new ComboBox();
            label3 = new Label();
            rbFizicko = new RadioButton();
            rbPravno = new RadioButton();
            pnlFizicko = new Panel();
            label6 = new Label();
            txtJMBG = new TextBox();
            label5 = new Label();
            txtPrezime = new TextBox();
            label4 = new Label();
            txtIme = new TextBox();
            pnlPravno = new Panel();
            label8 = new Label();
            txtPIB = new TextBox();
            label9 = new Label();
            txtNaziv = new TextBox();
            pnlFizicko.SuspendLayout();
            pnlPravno.SuspendLayout();
            SuspendLayout();
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(114, 25);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(245, 31);
            txtEmail.TabIndex = 0;
            // 
            // txtAdresa
            // 
            txtAdresa.Location = new Point(114, 70);
            txtAdresa.Name = "txtAdresa";
            txtAdresa.Size = new Size(245, 31);
            txtAdresa.TabIndex = 1;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(247, 449);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(112, 34);
            btnSacuvaj.TabIndex = 2;
            btnSacuvaj.Text = "Сачувај";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 25);
            label1.Name = "label1";
            label1.Size = new Size(54, 25);
            label1.TabIndex = 3;
            label1.Text = "Мејл:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 70);
            label2.Name = "label2";
            label2.Size = new Size(75, 25);
            label2.TabIndex = 4;
            label2.Text = "Адреса:";
            // 
            // cmbMesto
            // 
            cmbMesto.FormattingEnabled = true;
            cmbMesto.Location = new Point(114, 120);
            cmbMesto.Name = "cmbMesto";
            cmbMesto.Size = new Size(245, 33);
            cmbMesto.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 123);
            label3.Name = "label3";
            label3.Size = new Size(67, 25);
            label3.TabIndex = 6;
            label3.Text = "Место:";
            // 
            // rbFizicko
            // 
            rbFizicko.AutoSize = true;
            rbFizicko.Checked = true;
            rbFizicko.Location = new Point(114, 176);
            rbFizicko.Name = "rbFizicko";
            rbFizicko.Size = new Size(152, 29);
            rbFizicko.TabIndex = 7;
            rbFizicko.TabStop = true;
            rbFizicko.Text = "Физичко лице";
            rbFizicko.UseVisualStyleBackColor = true;
            rbFizicko.CheckedChanged += rbFizicko_CheckedChanged;
            // 
            // rbPravno
            // 
            rbPravno.AutoSize = true;
            rbPravno.Location = new Point(112, 211);
            rbPravno.Name = "rbPravno";
            rbPravno.Size = new Size(145, 29);
            rbPravno.TabIndex = 8;
            rbPravno.Text = "Правно лице";
            rbPravno.UseVisualStyleBackColor = true;
            rbPravno.CheckedChanged += rbPravno_CheckedChanged;
            // 
            // pnlFizicko
            // 
            pnlFizicko.Controls.Add(label6);
            pnlFizicko.Controls.Add(txtJMBG);
            pnlFizicko.Controls.Add(label5);
            pnlFizicko.Controls.Add(txtPrezime);
            pnlFizicko.Controls.Add(label4);
            pnlFizicko.Controls.Add(txtIme);
            pnlFizicko.Location = new Point(27, 246);
            pnlFizicko.Name = "pnlFizicko";
            pnlFizicko.Size = new Size(362, 186);
            pnlFizicko.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(7, 129);
            label6.Name = "label6";
            label6.Size = new Size(56, 25);
            label6.TabIndex = 15;
            label6.Text = "ЈМБГ:";
            // 
            // txtJMBG
            // 
            txtJMBG.Location = new Point(94, 129);
            txtJMBG.Name = "txtJMBG";
            txtJMBG.Size = new Size(245, 31);
            txtJMBG.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(0, 75);
            label5.Name = "label5";
            label5.Size = new Size(89, 25);
            label5.TabIndex = 13;
            label5.Text = "Презиме:";
            // 
            // txtPrezime
            // 
            txtPrezime.Location = new Point(97, 72);
            txtPrezime.Name = "txtPrezime";
            txtPrezime.Size = new Size(245, 31);
            txtPrezime.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(7, 17);
            label4.Name = "label4";
            label4.Size = new Size(51, 25);
            label4.TabIndex = 11;
            label4.Text = "Име:";
            // 
            // txtIme
            // 
            txtIme.Location = new Point(94, 17);
            txtIme.Name = "txtIme";
            txtIme.Size = new Size(245, 31);
            txtIme.TabIndex = 10;
            // 
            // pnlPravno
            // 
            pnlPravno.Controls.Add(label8);
            pnlPravno.Controls.Add(txtPIB);
            pnlPravno.Controls.Add(label9);
            pnlPravno.Controls.Add(txtNaziv);
            pnlPravno.Location = new Point(24, 246);
            pnlPravno.Name = "pnlPravno";
            pnlPravno.Size = new Size(362, 186);
            pnlPravno.TabIndex = 16;
            pnlPravno.Paint += pnlPravno_Paint;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(9, 72);
            label8.Name = "label8";
            label8.Size = new Size(52, 25);
            label8.TabIndex = 13;
            label8.Text = "ПИБ:";
            // 
            // txtPIB
            // 
            txtPIB.Location = new Point(87, 72);
            txtPIB.Name = "txtPIB";
            txtPIB.Size = new Size(245, 31);
            txtPIB.TabIndex = 12;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(7, 17);
            label9.Name = "label9";
            label9.Size = new Size(66, 25);
            label9.TabIndex = 11;
            label9.Text = "Назив:";
            // 
            // txtNaziv
            // 
            txtNaziv.Location = new Point(85, 17);
            txtNaziv.Name = "txtNaziv";
            txtNaziv.Size = new Size(245, 31);
            txtNaziv.TabIndex = 10;
            // 
            // FormUnosUcesnik
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(418, 552);
            Controls.Add(pnlPravno);
            Controls.Add(pnlFizicko);
            Controls.Add(rbPravno);
            Controls.Add(rbFizicko);
            Controls.Add(label3);
            Controls.Add(cmbMesto);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSacuvaj);
            Controls.Add(txtAdresa);
            Controls.Add(txtEmail);
            Name = "FormUnosUcesnik";
            Text = "Учесник";
            FormClosed += FormUnosUcesnik_FormClosed;
            Load += FormUnosUcesnik_Load;
            pnlFizicko.ResumeLayout(false);
            pnlFizicko.PerformLayout();
            pnlPravno.ResumeLayout(false);
            pnlPravno.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtEmail;
        private TextBox txtAdresa;
        private Button btnSacuvaj;
        private Label label1;
        private Label label2;
        private ComboBox cmbMesto;
        private Label label3;
        private RadioButton rbFizicko;
        private RadioButton rbPravno;
        private Panel pnlFizicko;
        private Label label4;
        private TextBox txtIme;
        private Label label6;
        private TextBox txtJMBG;
        private Label label5;
        private TextBox txtPrezime;
        private Panel pnlPravno;
        private Label label8;
        private TextBox txtPIB;
        private Label label9;
        private TextBox txtNaziv;

        public TextBox TxtEmail { get => txtEmail; set => txtEmail = value; }
        public TextBox TxtAdresa { get => txtAdresa; set => txtAdresa = value; }
        public Button BtnSacuvaj { get => btnSacuvaj; set => btnSacuvaj = value; }
        public Label Label1 { get => label1; set => label1 = value; }
        public Label Label2 { get => label2; set => label2 = value; }
        public ComboBox CmbMesto { get => cmbMesto; set => cmbMesto = value; }
        public Label Label3 { get => label3; set => label3 = value; }
        public RadioButton RbFizicko { get => rbFizicko; set => rbFizicko = value; }
        public RadioButton RbPravno { get => rbPravno; set => rbPravno = value; }
        public Panel PnlFizicko { get => pnlFizicko; set => pnlFizicko = value; }
        public Label Label4 { get => label4; set => label4 = value; }
        public TextBox TxtIme { get => txtIme; set => txtIme = value; }
        public Label Label6 { get => label6; set => label6 = value; }
        public TextBox TxtJMBG { get => txtJMBG; set => txtJMBG = value; }
        public Label Label5 { get => label5; set => label5 = value; }
        public TextBox TxtPrezime { get => txtPrezime; set => txtPrezime = value; }
        public Panel PnlPravno { get => pnlPravno; set => pnlPravno = value; }
        public Label Label8 { get => label8; set => label8 = value; }
        public TextBox TxtPIB { get => txtPIB; set => txtPIB = value; }
        public Label Label9 { get => label9; set => label9 = value; }
        public TextBox TxtNaziv { get => txtNaziv; set => txtNaziv = value; }
    }
}