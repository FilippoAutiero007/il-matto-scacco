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
    public partial class FrmVittoria : Form
    {
        public FrmVittoria(string NomeVincitore)
        {
            InitializeComponent();
            lblVincitore.Text = NomeVincitore + " ha fatto il matto scacco!!!";
        }
    }
}
