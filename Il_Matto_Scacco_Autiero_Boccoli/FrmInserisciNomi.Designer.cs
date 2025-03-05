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
<<<<<<< HEAD
            this.lbNomiSimili = new System.Windows.Forms.ListBox();
=======
            this.tbGiocatore2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
>>>>>>> origin/main
            this.SuspendLayout();
            // 
            // btCarica
            // 
            this.btCarica.DialogResult = System.Windows.Forms.DialogResult.Retry;
            this.btCarica.Location = new System.Drawing.Point(766, 174);
            this.btCarica.Name = "btCarica";
            this.btCarica.Size = new System.Drawing.Size(160, 53);
            this.btCarica.TabIndex = 13;
            this.btCarica.Text = "CARICA";
            this.btCarica.UseVisualStyleBackColor = true;
            // 
            // btsalva
            // 
            this.btsalva.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btsalva.Location = new System.Drawing.Point(236, 239);
            this.btsalva.Name = "btsalva";
            this.btsalva.Size = new System.Drawing.Size(160, 53);
            this.btsalva.TabIndex = 12;
            this.btsalva.Text = "SALVA";
            this.btsalva.UseVisualStyleBackColor = true;
            this.btsalva.Click += new System.EventHandler(this.btsalva_Click);
            // 
            // btAnnulla
            // 
            this.btAnnulla.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btAnnulla.Location = new System.Drawing.Point(49, 239);
            this.btAnnulla.Name = "btAnnulla";
            this.btAnnulla.Size = new System.Drawing.Size(160, 53);
            this.btAnnulla.TabIndex = 11;
            this.btAnnulla.Text = "ANNULLA";
            this.btAnnulla.UseVisualStyleBackColor = true;
            // 
<<<<<<< HEAD
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(617, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 25);
            this.label2.TabIndex = 10;
            this.label2.Text = "GIOCATORE 2";
            // 
            // tbGiocatore2
            // 
            this.tbGiocatore2.Location = new System.Drawing.Point(777, 109);
            this.tbGiocatore2.Name = "tbGiocatore2";
            this.tbGiocatore2.Size = new System.Drawing.Size(100, 20);
            this.tbGiocatore2.TabIndex = 9;
            // 
=======
>>>>>>> origin/main
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(55, 109);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 25);
            this.label1.TabIndex = 8;
            this.label1.Text = "GIOCATORE 1";
            // 
            // tbGiocatore1
            // 
            this.tbGiocatore1.Location = new System.Drawing.Point(215, 109);
            this.tbGiocatore1.Name = "tbGiocatore1";
            this.tbGiocatore1.Size = new System.Drawing.Size(100, 20);
            this.tbGiocatore1.TabIndex = 7;
<<<<<<< HEAD
            this.tbGiocatore1.TextChanged += new System.EventHandler(this.tbGiocatore1_TextChanged);
            // 
            // lbNomiSimili
            // 
            this.lbNomiSimili.FormattingEnabled = true;
            this.lbNomiSimili.Location = new System.Drawing.Point(439, 88);
            this.lbNomiSimili.Name = "lbNomiSimili";
            this.lbNomiSimili.Size = new System.Drawing.Size(141, 186);
            this.lbNomiSimili.TabIndex = 14;
            this.lbNomiSimili.SelectedIndexChanged += new System.EventHandler(this.lbNomiSimili_SelectedIndexChanged);
=======
            this.tbGiocatore1.Text = "Filippo";
            // 
            // tbGiocatore2
            // 
            this.tbGiocatore2.Location = new System.Drawing.Point(506, 109);
            this.tbGiocatore2.Name = "tbGiocatore2";
            this.tbGiocatore2.Size = new System.Drawing.Size(100, 20);
            this.tbGiocatore2.TabIndex = 9;
            this.tbGiocatore2.Text = "Filippo";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(346, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 25);
            this.label2.TabIndex = 10;
            this.label2.Text = "GIOCATORE 2";
>>>>>>> origin/main
            // 
            // FrmInserisciNomi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Il_Matto_Scacco_Autiero_Boccoli.Properties.Resources.InserireNomi;
            this.ClientSize = new System.Drawing.Size(953, 422);
            this.Controls.Add(this.lbNomiSimili);
            this.Controls.Add(this.btCarica);
            this.Controls.Add(this.btsalva);
            this.Controls.Add(this.btAnnulla);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbGiocatore2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbGiocatore1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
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
<<<<<<< HEAD
        private System.Windows.Forms.ListBox lbNomiSimili;
=======
        private System.Windows.Forms.TextBox tbGiocatore2;
        private System.Windows.Forms.Label label2;
>>>>>>> origin/main
    }
}