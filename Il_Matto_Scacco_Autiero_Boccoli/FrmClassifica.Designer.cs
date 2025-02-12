namespace Il_Matto_Scacco_Autiero_Boccoli
{
    partial class FrmClassifica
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
            this.listView1 = new System.Windows.Forms.ListView();
            this.ChNome = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.CHPUNTEGGIO = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ChNome,
            this.CHPUNTEGGIO});
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(129, 200);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(616, 305);
            this.listView1.TabIndex = 1;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // ChNome
            // 
            this.ChNome.Text = "NOME GIOCATORE";
            this.ChNome.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ChNome.Width = 295;
            // 
            // CHPUNTEGGIO
            // 
            this.CHPUNTEGGIO.Text = "PARTITE VINTE ";
            this.CHPUNTEGGIO.Width = 311;
            // 
            // FrmClassifica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Il_Matto_Scacco_Autiero_Boccoli.Properties.Resources.Classifica;
            this.ClientSize = new System.Drawing.Size(899, 591);
            this.Controls.Add(this.listView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximumSize = new System.Drawing.Size(915, 630);
            this.MinimumSize = new System.Drawing.Size(915, 630);
            this.Name = "FrmClassifica";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader ChNome;
        private System.Windows.Forms.ColumnHeader CHPUNTEGGIO;
    }
}