namespace Il_Matto_Scacco_Autiero_Boccoli
{
    partial class FrmImpostazioni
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
            this.btRegole = new System.Windows.Forms.Button();
            this.chbMusica = new System.Windows.Forms.CheckBox();
            this.chbEffettiSonori = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // btRegole
            // 
            this.btRegole.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btRegole.Location = new System.Drawing.Point(408, 654);
            this.btRegole.Margin = new System.Windows.Forms.Padding(6);
            this.btRegole.Name = "btRegole";
            this.btRegole.Size = new System.Drawing.Size(352, 129);
            this.btRegole.TabIndex = 2;
            this.btRegole.Text = "REGOLE";
            this.btRegole.UseVisualStyleBackColor = true;
            this.btRegole.Click += new System.EventHandler(this.btRegole_Click);
            // 
            // chbMusica
            // 
            this.chbMusica.AutoSize = true;
            this.chbMusica.BackColor = System.Drawing.Color.Transparent;
            this.chbMusica.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbMusica.ForeColor = System.Drawing.Color.White;
            this.chbMusica.Location = new System.Drawing.Point(882, 633);
            this.chbMusica.Margin = new System.Windows.Forms.Padding(6);
            this.chbMusica.Name = "chbMusica";
            this.chbMusica.Size = new System.Drawing.Size(287, 71);
            this.chbMusica.TabIndex = 3;
            this.chbMusica.Text = "MUSICA";
            this.chbMusica.UseVisualStyleBackColor = false;
            this.chbMusica.CheckedChanged += new System.EventHandler(this.chbMusica_CheckedChanged);
            // 
            // chbEffettiSonori
            // 
            this.chbEffettiSonori.AutoSize = true;
            this.chbEffettiSonori.BackColor = System.Drawing.Color.Transparent;
            this.chbEffettiSonori.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbEffettiSonori.ForeColor = System.Drawing.Color.White;
            this.chbEffettiSonori.Location = new System.Drawing.Point(882, 740);
            this.chbEffettiSonori.Margin = new System.Windows.Forms.Padding(6);
            this.chbEffettiSonori.Name = "chbEffettiSonori";
            this.chbEffettiSonori.Size = new System.Drawing.Size(504, 71);
            this.chbEffettiSonori.TabIndex = 4;
            this.chbEffettiSonori.Text = "EFETTI SONORI";
            this.chbEffettiSonori.UseVisualStyleBackColor = false;
            // 
            // FrmImpostazioni
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Il_Matto_Scacco_Autiero_Boccoli.Properties.Resources.Impostazioni;
            this.ClientSize = new System.Drawing.Size(1778, 1075);
            this.Controls.Add(this.chbEffettiSonori);
            this.Controls.Add(this.chbMusica);
            this.Controls.Add(this.btRegole);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.MaximumSize = new System.Drawing.Size(1804, 1146);
            this.MinimumSize = new System.Drawing.Size(1804, 1146);
            this.Name = "FrmImpostazioni";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmImpostazioni_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btRegole;
        private System.Windows.Forms.CheckBox chbMusica;
        private System.Windows.Forms.CheckBox chbEffettiSonori;
    }
}