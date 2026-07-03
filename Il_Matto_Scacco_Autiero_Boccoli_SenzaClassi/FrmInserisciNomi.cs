using System;
using System.IO;
using System.Windows.Forms;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmInserisciNomi : Form
    {
        bool ChiediNomi = false;
        string _modalita;

        public FrmInserisciNomi(string modalita = "Classica")
        {
            InitializeComponent();
            Program.PartitaCaricata = false;
            _modalita = modalita;
        }

        private void btsalva_Click_1(object sender, EventArgs e)
        {
            if ((tbGiocatore1.Text != "" && tbGiocatore2.Text != "") || !ChiediNomi)
            {
                FrmSpazioDiGioco frmSpazioDiGioco = new FrmSpazioDiGioco();
                frmSpazioDiGioco.GetNomiGiocatori(tbGiocatore1.Text, tbGiocatore2.Text);
                frmSpazioDiGioco.ImpostaModalita(_modalita);
                frmSpazioDiGioco.ShowDialog();
            }
        }

        private void btCarica_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.FileName = "Partita.txt";
            ofd.Filter = "File di testo (*.txt)|*.txt";
            ofd.FilterIndex = 1;
            ofd.CheckFileExists = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Program.PartitaCaricata = true;
                FrmSpazioDiGioco frmSpazioDiGioco = new FrmSpazioDiGioco();
                frmSpazioDiGioco.getNomeFileCaricato(ofd.FileName);
                frmSpazioDiGioco.ImpostaModalita(_modalita);
                frmSpazioDiGioco.ShowDialog();
            }
        }
    }
}
