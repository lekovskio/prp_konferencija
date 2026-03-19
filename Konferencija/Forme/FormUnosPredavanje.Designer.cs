namespace Konferencija.Forme
{
    partial class FormUnosPredavanje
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnSacuvaj = new Button();
            txtNaziv = new TextBox();
            dtpDatum = new DateTimePicker();
            dtpVreme = new DateTimePicker();
            cmbSala = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 33);
            label1.Name = "label1";
            label1.Size = new Size(66, 25);
            label1.TabIndex = 0;
            label1.Text = "Назив:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 92);
            label2.Name = "label2";
            label2.Size = new Size(66, 25);
            label2.TabIndex = 1;
            label2.Text = "Датум:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 156);
            label3.Name = "label3";
            label3.Size = new Size(68, 25);
            label3.TabIndex = 2;
            label3.Text = "Време:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(49, 220);
            label4.Name = "label4";
            label4.Size = new Size(54, 25);
            label4.TabIndex = 3;
            label4.Text = "Сала:";
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(123, 288);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(254, 42);
            btnSacuvaj.TabIndex = 4;
            btnSacuvaj.Text = "Сачувај";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // txtNaziv
            // 
            txtNaziv.Location = new Point(129, 34);
            txtNaziv.Name = "txtNaziv";
            txtNaziv.Size = new Size(300, 31);
            txtNaziv.TabIndex = 5;
            // 
            // dtpDatum
            // 
            dtpDatum.CustomFormat = "dd.MM.yyyy";
            dtpDatum.Format = DateTimePickerFormat.Short;
            dtpDatum.Location = new Point(129, 94);
            dtpDatum.Name = "dtpDatum";
            dtpDatum.Size = new Size(300, 31);
            dtpDatum.TabIndex = 6;
            // 
            // dtpVreme
            // 
            dtpVreme.CustomFormat = "HH:mm";
            dtpVreme.Format = DateTimePickerFormat.Time;
            dtpVreme.Location = new Point(129, 156);
            dtpVreme.Name = "dtpVreme";
            dtpVreme.ShowUpDown = true;
            dtpVreme.Size = new Size(300, 31);
            dtpVreme.TabIndex = 7;
            // 
            // cmbSala
            // 
            cmbSala.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSala.FormattingEnabled = true;
            cmbSala.Location = new Point(128, 219);
            cmbSala.Name = "cmbSala";
            cmbSala.Size = new Size(301, 33);
            cmbSala.TabIndex = 8;
            // 
            // FormUnosPredavanje
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(491, 356);
            Controls.Add(cmbSala);
            Controls.Add(dtpVreme);
            Controls.Add(dtpDatum);
            Controls.Add(txtNaziv);
            Controls.Add(btnSacuvaj);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormUnosPredavanje";
            Text = "FormUbaciPredavanje";
            FormClosed += FormUnosPredavanje_FormClosed;
            Load += FormUnosPredavanje_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnSacuvaj;
        private TextBox txtNaziv;
        private DateTimePicker dtpDatum;
        private DateTimePicker dtpVreme;
        private ComboBox cmbSala;

        public Label Label1 { get => label1; set => label1 = value; }
        public Label Label2 { get => label2; set => label2 = value; }
        public Label Label3 { get => label3; set => label3 = value; }
        public Label Label4 { get => label4; set => label4 = value; }
        public Button BtnSacuvaj { get => btnSacuvaj; set => btnSacuvaj = value; }
        public TextBox TxtNaziv { get => txtNaziv; set => txtNaziv = value; }
        public DateTimePicker DtpDatum { get => dtpDatum; set => dtpDatum = value; }
        public DateTimePicker DtpVreme { get => dtpVreme; set => dtpVreme = value; }
        public ComboBox CmbSala { get => cmbSala; set => cmbSala = value; }
    }
}