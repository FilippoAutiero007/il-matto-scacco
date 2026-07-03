namespace Il_Matto_Scacco_Autiero_Boccoli
{
    partial class FrmVittoria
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
            this.lbVincitore = new System.Windows.Forms.Label();
            this.btMenu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbVincitore
            // 
            this.lbVincitore.AutoSize = true;
            this.lbVincitore.BackColor = System.Drawing.Color.Transparent;
            this.lbVincitore.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbVincitore.ForeColor = System.Drawing.Color.Gold;
            this.lbVincitore.Location = new System.Drawing.Point(200, 150);
            this.lbVincitore.Name = "lbVincitore";
            this.lbVincitore.Size = new System.Drawing.Size(500, 55);
            this.lbVincitore.TabIndex = 0;
            this.lbVincitore.Text = "GIOCATORE HA VINTO!";
            this.lbVincitore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btMenu
            // 
            this.btMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btMenu.Location = new System.Drawing.Point(350, 450);
            this.btMenu.Name = "btMenu";
            this.btMenu.Size = new System.Drawing.Size(200, 60);
            this.btMenu.TabIndex = 1;
            this.btMenu.Text = "TORNA AL MENU";
            this.btMenu.UseVisualStyleBackColor = true;
            this.btMenu.Click += new System.EventHandler(this.btMenu_Click);
            // 
            // FrmVittoria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Il_Matto_Scacco_Autiero_Boccoli.Properties.Resources.Vittoria;
            this.ClientSize = new System.Drawing.Size(899, 591);
            this.Controls.Add(this.btMenu);
            this.Controls.Add(this.lbVincitore);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximumSize = new System.Drawing.Size(915, 630);
            this.MinimumSize = new System.Drawing.Size(915, 630);
            this.Name = "FrmVittoria";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbVincitore;
        private System.Windows.Forms.Button btMenu;
    }
}