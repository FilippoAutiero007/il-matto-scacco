using System;
using System.Windows.Forms;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmPromozione : Form
    {
        public string Scelta { get; private set; }

        public FrmPromozione()
        {
            InitializeComponent();
        }

        internal FrmPromozione(Program.eColore colore) : this()
        {
            pbRegina.Image = colore == Program.eColore.Bianco ? Properties.Resources.ReginaBianca : Properties.Resources.ReginaNera;
            pbTorre.Image = colore == Program.eColore.Bianco ? Properties.Resources.TorreBinca : Properties.Resources.TorreNera;
            pbAlfiere.Image = colore == Program.eColore.Bianco ? Properties.Resources.AlfiereBianco : Properties.Resources.AlfiereNero;
            pbCavallo.Image = colore == Program.eColore.Bianco ? Properties.Resources.CavalloBianco : Properties.Resources.CavalloNero;
        }

        private void pbRegina_Click(object sender, EventArgs e) { Scelta = "Regina"; DialogResult = DialogResult.OK; Close(); }
        private void pbTorre_Click(object sender, EventArgs e) { Scelta = "Torre"; DialogResult = DialogResult.OK; Close(); }
        private void pbAlfiere_Click(object sender, EventArgs e) { Scelta = "Alfiere"; DialogResult = DialogResult.OK; Close(); }
        private void pbCavallo_Click(object sender, EventArgs e) { Scelta = "Cavallo"; DialogResult = DialogResult.OK; Close(); }
    }
}
