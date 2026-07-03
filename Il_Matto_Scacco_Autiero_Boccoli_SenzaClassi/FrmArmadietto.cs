using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmArmadietto : Form
    {
        public FrmArmadietto()
        {
            InitializeComponent();
        }
        private void frmArmadietto_Load(object sender, EventArgs e)
        {
            pbScacchieraRossa.Click += PbScacchiera_Click;
            pbScacchieraVerde.Click += PbScacchiera_Click;
            pbScacchieraDefault.Click += PbScacchiera_Click;   
            PbScachieraBlu.Click += PbScacchiera_Click;
        }

        private void PbScacchiera_Click(object sender, EventArgs e)
        {
            PictureBox pbPremuta = (PictureBox)sender;
            string Colore = pbPremuta.Name.Substring(2);
            switch (Colore)
            {
                case "ScacchieraDefault":
                    Program.ColoreInserito = Color.Black;
                    break;
                case "ScacchieraRossa":
                    Program.ColoreInserito = Color.Red;
                    break;
                case "ScacchieraVerde":
                    Program.ColoreInserito = Color.Green;
                    break;
                case "ScachieraBlu":
                    Program.ColoreInserito = Color.DodgerBlue;
                    break;
            }
            MessageBox.Show("Modifiche Salvate");
        }
    }
}
