using System;
using System.Windows.Forms;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmImpostazioni : Form
    {
        public static bool MusicaAttiva { get; set; }
        public static bool EffettiSonoriAttivi { get; set; }

        static FrmImpostazioni()
        {
            MusicaAttiva = true;
            EffettiSonoriAttivi = true;
        }

        public FrmImpostazioni()
        {
            InitializeComponent();
            chbMusica.Checked = MusicaAttiva;
            chbEffettiSonori.Checked = EffettiSonoriAttivi;
        }

        private void chbMusica_CheckedChanged(object sender, EventArgs e)
        {
            MusicaAttiva = chbMusica.Checked;
        }

        private void chbEffettiSonori_CheckedChanged(object sender, EventArgs e)
        {
            EffettiSonoriAttivi = chbEffettiSonori.Checked;
        }

        private void btRegole_Click(object sender, EventArgs e)
        {
            FrmTutorial frmTutorial = new FrmTutorial();
            frmTutorial.ShowDialog();
        }
    }
}
