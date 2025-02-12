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
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void btGioca_Click(object sender, EventArgs e)
        {
            FrmModalitaDiGioco frmModalitaDiGioco = new FrmModalitaDiGioco();
            frmModalitaDiGioco.ShowDialog();
        }

        private void btArmadietto_Click(object sender, EventArgs e)
        {
            FrmArmadietto frmArmadietto = new FrmArmadietto();
            frmArmadietto.Location = new Point(1300, 200);
            frmArmadietto.ShowDialog();
        }

        private void btImpostazioni_Click(object sender, EventArgs e)
        {
            FrmImpostazioni frmImpostazioni = new FrmImpostazioni();
            frmImpostazioni.ShowDialog();
        }

        private void btClassifica_Click(object sender, EventArgs e)
        {
            FrmClassifica frmClassifica = new FrmClassifica();
            frmClassifica.ShowDialog();
        }
    }
}
