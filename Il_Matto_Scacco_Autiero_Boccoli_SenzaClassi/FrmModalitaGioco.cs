using System;
using System.Windows.Forms;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmModalitaGioco : Form
    {
        public FrmModalitaGioco()
        {
            InitializeComponent();
            pictureBox1.Click += PictureBox_Click;
            pictureBox2.Click += PictureBox_Click;
            pictureBox3.Click += PictureBox_Click;
            pictureBox4.Click += PictureBox_Click;
            pictureBox5.Click += PictureBox_Click;
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            string modalita = "";
            PictureBox pb = (PictureBox)sender;
            if (pb == pictureBox1) modalita = "Facilitata";
            else if (pb == pictureBox2) modalita = "Dinamica";
            else if (pb == pictureBox3) modalita = "Classica";
            else if (pb == pictureBox4) modalita = "Tempo";
            else if (pb == pictureBox5) modalita = "Innovativa";

            FrmInserisciNomi frmInserisciNomi = new FrmInserisciNomi(modalita);
            frmInserisciNomi.ShowDialog();
        }
    }
}
