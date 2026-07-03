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
            this.lblVincitore = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblVincitore
            // 
            this.lblVincitore.AutoSize = true;
            this.lblVincitore.BackColor = System.Drawing.Color.Transparent;
            this.lblVincitore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVincitore.ForeColor = System.Drawing.Color.White;
            this.lblVincitore.Location = new System.Drawing.Point(255, 232);
            this.lblVincitore.Name = "lblVincitore";
            this.lblVincitore.Size = new System.Drawing.Size(0, 25);
            this.lblVincitore.TabIndex = 0;
            // 
            // FrmVittoria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Il_Matto_Scacco_Autiero_Boccoli.Properties.Resources.Vittoria;
            this.ClientSize = new System.Drawing.Size(899, 591);
            this.Controls.Add(this.lblVincitore);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximumSize = new System.Drawing.Size(915, 630);
            this.MinimumSize = new System.Drawing.Size(915, 630);
            this.Name = "FrmVittoria";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmVittoria";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblVincitore;
    }
}