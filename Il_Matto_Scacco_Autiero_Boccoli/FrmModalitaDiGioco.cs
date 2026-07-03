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
    public partial class FrmModalitaDiGioco : Form
    {
        public FrmModalitaDiGioco()
        {
            InitializeComponent();
        }

        private void AvviaPartita(string modalita)
        {
            FrmInserisciNomi frmInserisciNomi = new FrmInserisciNomi(modalita);
            frmInserisciNomi.ShowDialog();
        }

        private void PbModalitaFacilitata_Click(object sender, EventArgs e)
        {
            AvviaPartita("Facilitata");
        }

        private void PbModalitaTempo_Click(object sender, EventArgs e)
        {
            AvviaPartita("Tempo");
        }

        private void PbModalitaClassica_Click(object sender, EventArgs e)
        {
            AvviaPartita("Classica");
        }

        private void PbModalitaDinamica_Click(object sender, EventArgs e)
        {
            AvviaPartita("Dinamica");
        }

        private void PbModalitaInnovativa_Click(object sender, EventArgs e)
        {
            AvviaPartita("Innovativa");
        }
    }
}
