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
            ucesnikToolStripMenuItem = new ToolStripMenuItem();
            fizičkoLiceToolStripMenuItem = new ToolStripMenuItem();
            prikažiToolStripMenuItem1 = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { prijavaToolStripMenuItem, predavanjeToolStripMenuItem, ucesnikToolStripMenuItem });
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
            prijavaToolStripMenuItem.Size = new Size(94, 29);
            prijavaToolStripMenuItem.Text = "Пријава";
            prijavaToolStripMenuItem.Click += prijavaToolStripMenuItem_Click;
            // 
            // ubaciToolStripMenuItem
            // 
            ubaciToolStripMenuItem.Name = "ubaciToolStripMenuItem";
            ubaciToolStripMenuItem.Size = new Size(270, 34);
            ubaciToolStripMenuItem.Text = "Убаци";
            // 
            // predavanjeToolStripMenuItem
            // 
            predavanjeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ubaciToolStripMenuItem1, prikažiToolStripMenuItem });
            predavanjeToolStripMenuItem.Name = "predavanjeToolStripMenuItem";
            predavanjeToolStripMenuItem.Size = new Size(123, 29);
            predavanjeToolStripMenuItem.Text = "Предавање";
            // 
            // ubaciToolStripMenuItem1
            // 
            ubaciToolStripMenuItem1.Name = "ubaciToolStripMenuItem1";
            ubaciToolStripMenuItem1.Size = new Size(270, 34);
            ubaciToolStripMenuItem1.Text = "Убаци";
            // 
            // prikažiToolStripMenuItem
            // 
            prikažiToolStripMenuItem.Name = "prikažiToolStripMenuItem";
            prikažiToolStripMenuItem.Size = new Size(270, 34);
            prikažiToolStripMenuItem.Text = "Прикажи";
            // 
            // ucesnikToolStripMenuItem
            // 
            ucesnikToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { fizičkoLiceToolStripMenuItem, prikažiToolStripMenuItem1 });
            ucesnikToolStripMenuItem.Name = "ucesnikToolStripMenuItem";
            ucesnikToolStripMenuItem.Size = new Size(94, 29);
            ucesnikToolStripMenuItem.Text = "Учесник";
            // 
            // fizičkoLiceToolStripMenuItem
            // 
            fizičkoLiceToolStripMenuItem.Name = "fizičkoLiceToolStripMenuItem";
            fizičkoLiceToolStripMenuItem.Size = new Size(189, 34);
            fizičkoLiceToolStripMenuItem.Text = "Убаци";
            fizičkoLiceToolStripMenuItem.Click += fizičkoLiceToolStripMenuItem_Click;
            // 
            // prikažiToolStripMenuItem1
            // 
            prikažiToolStripMenuItem1.Name = "prikažiToolStripMenuItem1";
            prikažiToolStripMenuItem1.Size = new Size(189, 34);
            prikažiToolStripMenuItem1.Text = "Прикажи";
            prikažiToolStripMenuItem1.Click += prikažiToolStripMenuItem1_Click;
            // 
            // FormPocetna
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormPocetna";
            Text = "Конференција";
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
        private ToolStripMenuItem ucesnikToolStripMenuItem;
        private ToolStripMenuItem fizičkoLiceToolStripMenuItem;
        private ToolStripMenuItem prikažiToolStripMenuItem1;
    }
}
