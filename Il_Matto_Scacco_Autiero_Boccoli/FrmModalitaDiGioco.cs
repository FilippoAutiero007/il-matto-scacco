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

        private void PbModalitaFacilitata_Click(object sender, EventArgs e)
        {
            FrmInserisciNomi frmInserisciNomi = new FrmInserisciNomi();
            frmInserisciNomi.ShowDialog();
        }

        private void PbModalitaTempo_Click(object sender, EventArgs e)
        {
            FrmInserisciNomi frmInserisciNomi = new FrmInserisciNomi();
            frmInserisciNomi.ShowDialog();
        }

        private void PbModalitaClassica_Click(object sender, EventArgs e)
        {
            FrmInserisciNomi frmInserisciNomi = new FrmInserisciNomi();
            frmInserisciNomi.ShowDialog();
        }

        private void PbModalitaDinamica_Click(object sender, EventArgs e)
        {
            FrmInserisciNomi frmInserisciNomi = new FrmInserisciNomi();
            frmInserisciNomi.ShowDialog();
        }

        private void PbModalitaInnovativa_Click(object sender, EventArgs e)
        {
            FrmInserisciNomi frmInserisciNomi = new FrmInserisciNomi();
            frmInserisciNomi.ShowDialog();
        }
    }
}
