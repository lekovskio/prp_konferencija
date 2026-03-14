namespace Konferencija.Forme
{
    partial class FormUnosMesto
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
            txtNaziv = new TextBox();
            txtPTT = new TextBox();
            btnSacuvaj = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(45, 43);
            label1.Name = "label1";
            label1.Size = new Size(66, 25);
            label1.TabIndex = 0;
            label1.Text = "Назив:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 97);
            label2.Name = "label2";
            label2.Size = new Size(47, 25);
            label2.TabIndex = 1;
            label2.Text = "ПТТ:";
            // 
            // txtNaziv
            // 
            txtNaziv.Location = new Point(117, 43);
            txtNaziv.Name = "txtNaziv";
            txtNaziv.Size = new Size(150, 31);
            txtNaziv.TabIndex = 3;
            // 
            // txtPTT
            // 
            txtPTT.Location = new Point(117, 94);
            txtPTT.Name = "txtPTT";
            txtPTT.Size = new Size(150, 31);
            txtPTT.TabIndex = 4;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(39, 152);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(228, 43);
            btnSacuvaj.TabIndex = 5;
            btnSacuvaj.Text = "Сачувај";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // FormUnosMesto
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(327, 222);
            Controls.Add(btnSacuvaj);
            Controls.Add(txtPTT);
            Controls.Add(txtNaziv);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormUnosMesto";
            Text = "FormUnosMesto";
            FormClosed += FormUnosMesto_FormClosed;
            Load += FormUnosMesto_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtNaziv;
        private TextBox txtPTT;
        private Button btnSacuvaj;

        public Label Label1 { get => label1; set => label1 = value; }
        public Label Label2 { get => label2; set => label2 = value; }
        public TextBox TxtNaziv { get => txtNaziv; set => txtNaziv = value; }
        public TextBox TxtPTT { get => txtPTT; set => txtPTT = value; }
        public Button BtnSacuvaj { get => btnSacuvaj; set => btnSacuvaj = value; }
    }
}