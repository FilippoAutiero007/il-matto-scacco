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
    public partial class FrmPromozione : Form
    {
        bool ColorePedone;
        public string PezzoDaDivenatre;
        public FrmPromozione(bool ColorePedone)
        {
            InitializeComponent();
            this.ColorePedone = ColorePedone;
        }

        private void FrmPromozione_Load(object sender, EventArgs e)
        {
            CreaPictureBox();

        }

        private void CreaPictureBox()
        {
            
            for (int i = 0; i < 4; i++)
            {
                switch(i)
                {
                    case 0:
                        
                        PictureBox pb = new PictureBox();
                        pb.Click += PictureBox_Click;
                        pb.Name = "Regina";
                        if (ColorePedone)
                        {
                            pb.Image = Image.FromFile(Application.StartupPath + "\\ReginaBianca.png");
                        }
                        else
                        {
                            pb.Image = Image.FromFile(Application.StartupPath + "\\ReginaNera.png");
                        }
                        pb.Size = new Size(80, 80);
                        pb.BackColor = Color.Transparent;
                        pb.Location = new Point(10, 10);
                        this.Controls.Add(pb);
                        
                        pb.BringToFront();
                        break;
                    case 1:

                        pb = new PictureBox();
                        pb.Click += PictureBox_Click;
                        pb.Name = "Torre";
                        if (ColorePedone)
                        {
                            pb.Image = Image.FromFile(Application.StartupPath + "\\TorreBianca.png");
                        }
                        else
                        {
                            pb.Image = Image.FromFile(Application.StartupPath + "\\TorreNera.png");
                        }
                        pb.Size = new Size(80, 80);
                        pb.BackColor = Color.Transparent;
                        pb.Location = new Point(100, 10);
                        this.Controls.Add(pb);
                        
                        pb.BringToFront();
                        break;
                    case 2:

                        pb = new PictureBox();
                        pb.Click += PictureBox_Click;
                        pb.Name = "Cavallo";
                        if (ColorePedone)
                        {
                            pb.Image = Image.FromFile(Application.StartupPath + "\\CavalloBianco.png");
                        }
                        else
                        {
                            pb.Image = Image.FromFile(Application.StartupPath + "\\CavalloNero.png");
                        }
                        pb.Size = new Size(80, 80);
                        pb.BackColor = Color.Transparent;
                        pb.Location = new Point(10, 100);
                        this.Controls.Add(pb);
                        
                        pb.BringToFront();
                        break;
                    case 3:

                        pb = new PictureBox();
                        pb.Click += PictureBox_Click;
                        pb.Name = "Alfiere";
                        if (ColorePedone)
                        {
                            pb.Image = Image.FromFile(Application.StartupPath + "\\AlfiereBianco.png");
                        }
                        else
                        {
                            pb.Image = Image.FromFile(Application.StartupPath + "\\AlfiereNero.png");
                        }
                        pb.Size = new Size(80, 80);
                        pb.BackColor = Color.Transparent;
                        pb.Location = new Point(100, 100);
                        this.Controls.Add(pb);
                        
                        pb.BringToFront();
                        break;

                }
            }
            
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox pb = (PictureBox)sender;
            PezzoDaDivenatre = pb.Name;
            this.Close();
        }

    }
}
