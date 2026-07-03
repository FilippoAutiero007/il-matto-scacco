namespace Il_Matto_Scacco_Autiero_Boccoli
{
    partial class FrmPromozione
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
            this.pbRegina = new System.Windows.Forms.PictureBox();
            this.pbTorre = new System.Windows.Forms.PictureBox();
            this.pbAlfiere = new System.Windows.Forms.PictureBox();
            this.pbCavallo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbRegina)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTorre)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAlfiere)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCavallo)).BeginInit();
            this.SuspendLayout();
            // 
            // pbRegina
            // 
            this.pbRegina.Location = new System.Drawing.Point(10, 10);
            this.pbRegina.Name = "pbRegina";
            this.pbRegina.Size = new System.Drawing.Size(80, 80);
            this.pbRegina.TabIndex = 0;
            this.pbRegina.TabStop = false;
            this.pbRegina.Click += new System.EventHandler(this.pbRegina_Click);
            // 
            // pbTorre
            // 
            this.pbTorre.Location = new System.Drawing.Point(100, 10);
            this.pbTorre.Name = "pbTorre";
            this.pbTorre.Size = new System.Drawing.Size(80, 80);
            this.pbTorre.TabIndex = 1;
            this.pbTorre.TabStop = false;
            this.pbTorre.Click += new System.EventHandler(this.pbTorre_Click);
            // 
            // pbAlfiere
            // 
            this.pbAlfiere.Location = new System.Drawing.Point(10, 100);
            this.pbAlfiere.Name = "pbAlfiere";
            this.pbAlfiere.Size = new System.Drawing.Size(80, 80);
            this.pbAlfiere.TabIndex = 2;
            this.pbAlfiere.TabStop = false;
            this.pbAlfiere.Click += new System.EventHandler(this.pbAlfiere_Click);
            // 
            // pbCavallo
            // 
            this.pbCavallo.Location = new System.Drawing.Point(100, 100);
            this.pbCavallo.Name = "pbCavallo";
            this.pbCavallo.Size = new System.Drawing.Size(80, 80);
            this.pbCavallo.TabIndex = 3;
            this.pbCavallo.TabStop = false;
            this.pbCavallo.Click += new System.EventHandler(this.pbCavallo_Click);
            // 
            // FrmPromozione
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Il_Matto_Scacco_Autiero_Boccoli.Properties.Resources.Pomozione;
            this.ClientSize = new System.Drawing.Size(190, 190);
            this.Controls.Add(this.pbCavallo);
            this.Controls.Add(this.pbAlfiere);
            this.Controls.Add(this.pbTorre);
            this.Controls.Add(this.pbRegina);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(190, 190);
            this.MinimumSize = new System.Drawing.Size(190, 190);
            this.Name = "FrmPromozione";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbRegina)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTorre)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAlfiere)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCavallo)).EndInit();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbRegina;
        private System.Windows.Forms.PictureBox pbTorre;
        private System.Windows.Forms.PictureBox pbAlfiere;
        private System.Windows.Forms.PictureBox pbCavallo;
    }
}