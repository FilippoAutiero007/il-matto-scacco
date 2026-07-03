using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmImpostazioni : Form
    {
        SoundPlayer player = new SoundPlayer("musica sotofondo.wav");
        public FrmImpostazioni()
        {
            InitializeComponent();

            // Imposta l'URL del file audio
            player.SoundLocation = Application.StartupPath + "\\musica sotofondo.wav";
        }

        bool AvvioLoad = false;

        private void MusicaGioco()
        {
            // Se il checkbox cbMusica è selezionato, riproduce la musica
            if (chbMusica.Checked)
            {
                Program.MusicaAvviata = true;
                player.PlayLooping(); // Riproduce la musica in loop
            }
            else
            {
                Program.MusicaAvviata = false;
                player.Stop(); // Ferma la musica
            }
        }

        private void btRegole_Click(object sender, EventArgs e)
        {
            FrmTutorial frmTutorial = new FrmTutorial();
            frmTutorial.ShowDialog();
        }

        private void chbMusica_CheckedChanged(object sender, EventArgs e)
        {
            if (!AvvioLoad)
            {
                AvvioLoad = false;
                MusicaGioco();
            }
            else
                AvvioLoad = false;
        }

        private void FrmImpostazioni_Load(object sender, EventArgs e)
        {
            if(Program.MusicaAvviata)
            {
                AvvioLoad = true;
                chbMusica.Checked = true;
            }
        }
    }
}
