using System;
using System.Drawing;
using System.Windows.Forms;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmArmadietto : Form
    {
        public static string ScacchieraSelezionata { get; set; }

        static FrmArmadietto()
        {
            ScacchieraSelezionata = "Default";
        }

        public FrmArmadietto()
        {
            InitializeComponent();
            AggiornaBordi();
        }

        private void AggiornaBordi()
        {
            pbScacchieraDefault.BorderStyle = ScacchieraSelezionata == "Default" ? BorderStyle.Fixed3D : BorderStyle.FixedSingle;
            pbScacchieraRossa.BorderStyle = ScacchieraSelezionata == "Rossa" ? BorderStyle.Fixed3D : BorderStyle.FixedSingle;
            pbScacchieraVerde.BorderStyle = ScacchieraSelezionata == "Verde" ? BorderStyle.Fixed3D : BorderStyle.FixedSingle;
            PbScachieraBlu.BorderStyle = ScacchieraSelezionata == "Blu" ? BorderStyle.Fixed3D : BorderStyle.FixedSingle;
        }

        private void pbScacchieraDefault_Click(object sender, EventArgs e)
        {
            ScacchieraSelezionata = "Default";
            AggiornaBordi();
        }

        private void pbScacchieraRossa_Click(object sender, EventArgs e)
        {
            ScacchieraSelezionata = "Rossa";
            AggiornaBordi();
        }

        private void pbScacchieraVerde_Click(object sender, EventArgs e)
        {
            ScacchieraSelezionata = "Verde";
            AggiornaBordi();
        }

        private void PbScachieraBlu_Click(object sender, EventArgs e)
        {
            ScacchieraSelezionata = "Blu";
            AggiornaBordi();
        }
    }
}
