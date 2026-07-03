namespace Il_Matto_Scacco_Autiero_Boccoli
{
    partial class FrmMenu
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.btClassifica = new System.Windows.Forms.Button();
            this.btArmadietto = new System.Windows.Forms.Button();
            this.btGioca = new System.Windows.Forms.Button();
            this.btImpostazioni = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btClassifica
            // 
            this.btClassifica.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btClassifica.Location = new System.Drawing.Point(280, 437);
            this.btClassifica.Name = "btClassifica";
            this.btClassifica.Size = new System.Drawing.Size(139, 56);
            this.btClassifica.TabIndex = 7;
            this.btClassifica.Text = "CLASSIFICA";
            this.btClassifica.UseVisualStyleBackColor = true;
            this.btClassifica.Click += new System.EventHandler(this.btClassifica_Click);
            // 
            // btArmadietto
            // 
            this.btArmadietto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btArmadietto.Location = new System.Drawing.Point(280, 346);
            this.btArmadietto.Name = "btArmadietto";
            this.btArmadietto.Size = new System.Drawing.Size(139, 56);
            this.btArmadietto.TabIndex = 6;
            this.btArmadietto.Text = "ARMADIETTO";
            this.btArmadietto.UseVisualStyleBackColor = true;
            this.btArmadietto.Click += new System.EventHandler(this.btArmadietto_Click);
            // 
            // btGioca
            // 
            this.btGioca.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btGioca.Location = new System.Drawing.Point(72, 346);
            this.btGioca.Name = "btGioca";
            this.btGioca.Size = new System.Drawing.Size(139, 56);
            this.btGioca.TabIndex = 5;
            this.btGioca.Text = "GIOCA";
            this.btGioca.UseVisualStyleBackColor = true;
            this.btGioca.Click += new System.EventHandler(this.btGioca_Click);
            // 
            // btImpostazioni
            // 
            this.btImpostazioni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btImpostazioni.Location = new System.Drawing.Point(72, 437);
            this.btImpostazioni.Name = "btImpostazioni";
            this.btImpostazioni.Size = new System.Drawing.Size(139, 56);
            this.btImpostazioni.TabIndex = 4;
            this.btImpostazioni.Text = "IMPOSTAZIONI";
            this.btImpostazioni.UseVisualStyleBackColor = true;
            this.btImpostazioni.Click += new System.EventHandler(this.btImpostazioni_Click);
            // 
            // FrmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Il_Matto_Scacco_Autiero_Boccoli.Properties.Resources.MenuRe;
            this.ClientSize = new System.Drawing.Size(899, 591);
            this.Controls.Add(this.btClassifica);
            this.Controls.Add(this.btArmadietto);
            this.Controls.Add(this.btGioca);
            this.Controls.Add(this.btImpostazioni);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximumSize = new System.Drawing.Size(915, 630);
            this.MinimumSize = new System.Drawing.Size(915, 630);
            this.Name = "FrmMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btClassifica;
        private System.Windows.Forms.Button btArmadietto;
        private System.Windows.Forms.Button btGioca;
        private System.Windows.Forms.Button btImpostazioni;
    }
}

