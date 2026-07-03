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
            this.chbEffettiSonori = new System.Windows.Forms.CheckBox();
            this.chbMusica = new System.Windows.Forms.CheckBox();
            this.btRegole = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // chbEffettiSonori
            // 
            this.chbEffettiSonori.AutoSize = true;
            this.chbEffettiSonori.BackColor = System.Drawing.Color.Transparent;
            this.chbEffettiSonori.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbEffettiSonori.ForeColor = System.Drawing.Color.White;
            this.chbEffettiSonori.Location = new System.Drawing.Point(441, 385);
            this.chbEffettiSonori.Name = "chbEffettiSonori";
            this.chbEffettiSonori.Size = new System.Drawing.Size(257, 37);
            this.chbEffettiSonori.TabIndex = 7;
            this.chbEffettiSonori.Text = "EFETTI SONORI";
            this.chbEffettiSonori.UseVisualStyleBackColor = false;
            this.chbEffettiSonori.CheckedChanged += new System.EventHandler(this.chbEffettiSonori_CheckedChanged);
            // 
            // chbMusica
            // 
            this.chbMusica.AutoSize = true;
            this.chbMusica.BackColor = System.Drawing.Color.Transparent;
            this.chbMusica.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbMusica.ForeColor = System.Drawing.Color.White;
            this.chbMusica.Location = new System.Drawing.Point(441, 329);
            this.chbMusica.Name = "chbMusica";
            this.chbMusica.Size = new System.Drawing.Size(146, 37);
            this.chbMusica.TabIndex = 6;
            this.chbMusica.Text = "MUSICA";
            this.chbMusica.UseVisualStyleBackColor = false;
            this.chbMusica.CheckedChanged += new System.EventHandler(this.chbMusica_CheckedChanged);
            // 
            // btRegole
            // 
            this.btRegole.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btRegole.Location = new System.Drawing.Point(204, 340);
            this.btRegole.Name = "btRegole";
            this.btRegole.Size = new System.Drawing.Size(176, 67);
            this.btRegole.TabIndex = 5;
            this.btRegole.Text = "REGOLE";
            this.btRegole.UseVisualStyleBackColor = true;
            this.btRegole.Click += new System.EventHandler(this.btRegole_Click);
            // 
            // FrmImpostazioni
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Il_Matto_Scacco_Autiero_Boccoli.Properties.Resources.Impostazioni;
            this.ClientSize = new System.Drawing.Size(894, 552);
            this.Controls.Add(this.chbEffettiSonori);
            this.Controls.Add(this.chbMusica);
            this.Controls.Add(this.btRegole);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximumSize = new System.Drawing.Size(910, 591);
            this.MinimumSize = new System.Drawing.Size(910, 591);
            this.Name = "FrmImpostazioni";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chbEffettiSonori;
        private System.Windows.Forms.CheckBox chbMusica;
        private System.Windows.Forms.Button btRegole;
    }
}