namespace Konferencija
{
    partial class FormPocetna
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            prijavaToolStripMenuItem = new ToolStripMenuItem();
            ubaciToolStripMenuItem = new ToolStripMenuItem();
            predavanjeToolStripMenuItem = new ToolStripMenuItem();
            ubaciToolStripMenuItem1 = new ToolStripMenuItem();
            prikažiToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { prijavaToolStripMenuItem, predavanjeToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 33);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // prijavaToolStripMenuItem
            // 
            prijavaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ubaciToolStripMenuItem });
            prijavaToolStripMenuItem.Name = "prijavaToolStripMenuItem";
            prijavaToolStripMenuItem.Size = new Size(79, 29);
            prijavaToolStripMenuItem.Text = "Prijava";
            // 
            // ubaciToolStripMenuItem
            // 
            ubaciToolStripMenuItem.Name = "ubaciToolStripMenuItem";
            ubaciToolStripMenuItem.Size = new Size(270, 34);
            ubaciToolStripMenuItem.Text = "Ubaci";
            // 
            // predavanjeToolStripMenuItem
            // 
            predavanjeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ubaciToolStripMenuItem1, prikažiToolStripMenuItem });
            predavanjeToolStripMenuItem.Name = "predavanjeToolStripMenuItem";
            predavanjeToolStripMenuItem.Size = new Size(114, 29);
            predavanjeToolStripMenuItem.Text = "Predavanje";
            // 
            // ubaciToolStripMenuItem1
            // 
            ubaciToolStripMenuItem1.Name = "ubaciToolStripMenuItem1";
            ubaciToolStripMenuItem1.Size = new Size(270, 34);
            ubaciToolStripMenuItem1.Text = "Ubaci";
            // 
            // prikažiToolStripMenuItem
            // 
            prikažiToolStripMenuItem.Name = "prikažiToolStripMenuItem";
            prikažiToolStripMenuItem.Size = new Size(270, 34);
            prikažiToolStripMenuItem.Text = "Prikaži";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem prijavaToolStripMenuItem;
        private ToolStripMenuItem ubaciToolStripMenuItem;
        private ToolStripMenuItem predavanjeToolStripMenuItem;
        private ToolStripMenuItem ubaciToolStripMenuItem1;
        private ToolStripMenuItem prikažiToolStripMenuItem;
    }
}
