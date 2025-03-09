namespace Il_Matto_Scacco_Autiero_Boccoli
{
    partial class FrmInserisciNomi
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
            this.btCarica = new System.Windows.Forms.Button();
            this.btsalva = new System.Windows.Forms.Button();
            this.btAnnulla = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tbGiocatore1 = new System.Windows.Forms.TextBox();
            this.lbNomiSimili = new System.Windows.Forms.ListBox();
            this.tbGiocatore2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btCarica
            // 
            this.btCarica.DialogResult = System.Windows.Forms.DialogResult.Retry;
            this.btCarica.Location = new System.Drawing.Point(1532, 335);
            this.btCarica.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btCarica.Name = "btCarica";
            this.btCarica.Size = new System.Drawing.Size(320, 102);
            this.btCarica.TabIndex = 13;
            this.btCarica.Text = "CARICA";
            this.btCarica.UseVisualStyleBackColor = true;
            // 
            // btsalva
            // 
            this.btsalva.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btsalva.Location = new System.Drawing.Point(472, 460);
            this.btsalva.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btsalva.Name = "btsalva";
            this.btsalva.Size = new System.Drawing.Size(320, 102);
            this.btsalva.TabIndex = 12;
            this.btsalva.Text = "SALVA";
            this.btsalva.UseVisualStyleBackColor = true;
            this.btsalva.Click += new System.EventHandler(this.btsalva_Click);
            // 
            // btAnnulla
            // 
            this.btAnnulla.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btAnnulla.Location = new System.Drawing.Point(98, 460);
            this.btAnnulla.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btAnnulla.Name = "btAnnulla";
            this.btAnnulla.Size = new System.Drawing.Size(320, 102);
            this.btAnnulla.TabIndex = 11;
            this.btAnnulla.Text = "ANNULLA";
            this.btAnnulla.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(110, 210);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(307, 48);
            this.label1.TabIndex = 8;
            this.label1.Text = "GIOCATORE 1";
            // 
            // tbGiocatore1
            // 
            this.tbGiocatore1.Location = new System.Drawing.Point(430, 210);
            this.tbGiocatore1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tbGiocatore1.Name = "tbGiocatore1";
            this.tbGiocatore1.Size = new System.Drawing.Size(196, 31);
            this.tbGiocatore1.TabIndex = 7;
            this.tbGiocatore1.Text = "Filippo";
            this.tbGiocatore1.TextChanged += new System.EventHandler(this.tbGiocatore1_TextChanged);
            // 
            // lbNomiSimili
            // 
            this.lbNomiSimili.FormattingEnabled = true;
            this.lbNomiSimili.ItemHeight = 25;
            this.lbNomiSimili.Location = new System.Drawing.Point(878, 169);
            this.lbNomiSimili.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lbNomiSimili.Name = "lbNomiSimili";
            this.lbNomiSimili.Size = new System.Drawing.Size(278, 354);
            this.lbNomiSimili.TabIndex = 14;
            this.lbNomiSimili.SelectedIndexChanged += new System.EventHandler(this.lbNomiSimili_SelectedIndexChanged);
            // 
            // tbGiocatore2
            // 
            this.tbGiocatore2.Location = new System.Drawing.Point(1012, 210);
            this.tbGiocatore2.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tbGiocatore2.Name = "tbGiocatore2";
            this.tbGiocatore2.Size = new System.Drawing.Size(196, 31);
            this.tbGiocatore2.TabIndex = 9;
            this.tbGiocatore2.Text = "Filippo";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(692, 200);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(307, 48);
            this.label2.TabIndex = 10;
            this.label2.Text = "GIOCATORE 2";
            // 
            // FrmInserisciNomi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Il_Matto_Scacco_Autiero_Boccoli.Properties.Resources.InserireNomi;
            this.ClientSize = new System.Drawing.Size(1906, 812);
            this.Controls.Add(this.lbNomiSimili);
            this.Controls.Add(this.btCarica);
            this.Controls.Add(this.btsalva);
            this.Controls.Add(this.btAnnulla);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbGiocatore2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbGiocatore1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "FrmInserisciNomi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btCarica;
        private System.Windows.Forms.Button btsalva;
        private System.Windows.Forms.Button btAnnulla;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbGiocatore1;
        private System.Windows.Forms.ListBox lbNomiSimili;
        private System.Windows.Forms.TextBox tbGiocatore2;
        private System.Windows.Forms.Label label2;
    }
}