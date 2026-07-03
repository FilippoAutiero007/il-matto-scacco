using System;
using System.Windows.Forms;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmVittoria : Form
    {
        public FrmVittoria()
        {
            InitializeComponent();
        }

        public FrmVittoria(string nomeVincitore, string nomeVinto) : this()
        {
            lbVincitore.Text = nomeVincitore + " HA VINTO!";
        }

        private void btMenu_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
