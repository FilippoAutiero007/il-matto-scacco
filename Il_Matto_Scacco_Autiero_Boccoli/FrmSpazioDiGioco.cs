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
    public partial class FrmSpazioDiGioco : Form
    {
        ClsPartitaDL Partita; //La partita legata a queta Form

        //Variabili per la mossa del giocatore
        ClsCasellaDL PosizioneIniziale;
        Program.eColore TrunoDel;

        //Controlli grafici
        List<Panel> ListaPannelli; //Rimuovibile ma comoda

        //Movimento delle Picture_Box
        Point PosizioneMouseIniziale;
        bool Premuto;
        public FrmSpazioDiGioco(ClsPartitaDL Partita)
        {
            InitializeComponent();
            this.Partita = Partita;
            TrunoDel = Program.eColore.Bianco;
            ListaPannelli = (ClsScacchieraBL.TrovaListaPannelliBianco(Partita.Scacchiera));
            CreaScachieraDiPanel(ListaPannelli);
            GeneraPezzi();
        }

        //Funzione che crea tutte le PictureBox dei pezzi
        private void GeneraPezzi()
        {
            CreaFilaPedoniBianchi();
            CreaFilaPedoniNeri();
            CreaTorri();
            CreaCavalli();
            CreaRegina();
            CreaAlfieri();
        }

        static public void TrovaPosizioniInArray(string Par_Posizione, out int Riga, out int Colonna)
        {
            Riga = Convert.ToInt32(Par_Posizione.Substring(1, 1)) - 1;
            Colonna = Convert.ToChar(Par_Posizione.Substring(0, 1)) - 65;
        }
        private void CreaScachieraDiPanel(List<Panel> ListaPanneli)
        {
            foreach (Panel panel in ListaPanneli)
            {
                this.Controls.Add(panel);
            }
        }

        #region EVENTI_MOVIMENTO_PICTURE_BOX
        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            //Il giocatore sta spostando una PictureBox

            //Devo memorizzare la casella da cui comincia la mossa
            PictureBox PictureBoxDaMuovere = (PictureBox)sender;
            Panel PannelloDiPartenza = (Panel)PictureBoxDaMuovere.Parent;
            string NomeCasella = PannelloDiPartenza.Name.Substring(7, 2); //Ad esempio A1, B6, H7 ecc..
            PosizioneIniziale = Program.TrovaCasellaDaNome(NomeCasella, Partita.Scacchiera); 
            
            if (PosizioneIniziale.PezzoOspitato.Colore == TrunoDel)
            {
                Premuto = true;
                PosizioneMouseIniziale = e.Location;
                PictureBoxDaMuovere.Parent.Controls.Remove(PictureBoxDaMuovere);
                this.Controls.Add(PictureBoxDaMuovere);
                PictureBoxDaMuovere.BringToFront();
                PictureBoxDaMuovere.Location = this.PointToClient(Control.MousePosition);
            }
        }
        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (Premuto)
            {
                PictureBox PictureBoxDaMuovere = (PictureBox)sender;
                Point mousePos = this.PointToClient(Control.MousePosition);
                mousePos.Offset(-PosizioneMouseIniziale.X, -PosizioneMouseIniziale.Y);
                PictureBoxDaMuovere.Location = mousePos;
            }
        }
        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            
            if (Premuto)
            {
                Premuto = false;
                //AzioneFatta = "Mossa";
                PictureBox PictureBoxDaMuovere = (PictureBox)sender;
                string TipoPezzo = PictureBoxDaMuovere.Tag.ToString();
                Panel PannelloSottoAlMouse;
                Point PosizioneMouse = Control.MousePosition;

                TrovaPannelloSottoIlMouse(PosizioneMouse, out PannelloSottoAlMouse);
                string NomeCasella = PannelloSottoAlMouse.Name.Substring(7, 2); //Ad esempio A1, B6, H7 ecc..
                ClsCasellaDL PosizioneFinale = Program.TrovaCasellaDaNome(NomeCasella, Partita.Scacchiera);

                try
                {
                    ClsGiocatoreBL.Mossa(PosizioneIniziale, PosizioneFinale, Partita.Giocatore1, Partita.Scacchiera);
                    TrunoDel = TrunoDel == Program.eColore.Nero ? Program.eColore.Bianco : Program.eColore.Nero; 
                    SpostaPictureBox(PictureBoxDaMuovere, PannelloSottoAlMouse);
                }
                catch (Exception ex)
                {
                    //Rimetto la PictureBox al suo posto
                    Panel PannelloDiPartenza = (Panel)Controls["Casella" + PosizioneIniziale.Posizione];
                    PannelloDiPartenza.Controls.Add(PictureBoxDaMuovere);
                    PictureBoxDaMuovere.Location = new Point(0, 0);
                }
                
            }
        }
        public static void SpostaPictureBox(PictureBox PictureBoxDaMuovere, Panel PannelloDoveInserireLaPictureBox)
        {
            PictureBoxDaMuovere.Parent.Controls.Remove(PictureBoxDaMuovere);
            PannelloDoveInserireLaPictureBox.Controls.Add(PictureBoxDaMuovere);
            PictureBoxDaMuovere.BringToFront();
            PictureBoxDaMuovere.Location = new Point(0, 0);
        }
        private ClsCasellaDL TrovaPannelloSottoIlMouse(Point PosizioneMouse, out Panel pannelloSottoMouse)
        {
            pannelloSottoMouse = null;
            foreach (Panel pannello in ListaPannelli)
            {
                if (pannello.RectangleToScreen(pannello.ClientRectangle).Contains(PosizioneMouse))
                {
                    pannelloSottoMouse = pannello;
                    string NomeCasella = pannelloSottoMouse.Name.Substring(7, 2);
                    return Program.TrovaCasellaDaNome(NomeCasella, Partita.Scacchiera);
                }
            }
            return null;
        }
        #endregion

        #region METODI_GENERAZIONE_PICTURE_BOX_PEZZI
        private void CreaFilaPedoniBianchi()
        {

            char _LetteraColonna = 'A';
            for (int i = 0; i < 8; i++)
            {
                Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + "2"];
                PictureBox pb = new PictureBox();
                pb.Name = "PedoneBianco" + (i + 1).ToString();
                pb.Tag = "Pedone";
                pb.Size = new Size(80, 80);
                pb.MouseUp += PictureBox_MouseUp;
                pb.MouseDown += PictureBox_MouseDown;
                pb.MouseMove += PictureBox_MouseMove;
                //pb.Location = pnl.Location;
                pb.Image = Properties.Resources.PedoneBianco;
                //pb.BackColor = Color.Transparent;
                //this.Controls.Add(pb);
                //pb.Parent.Controls.Remove(pb);
                pnl.Controls.Add(pb);
                pb.Location = new Point(0, 0);
                //pb.BringToFront();
                _LetteraColonna++;
            }
        }
        private void CreaFilaPedoniNeri()
        {
            char _LetteraColonna = 'A';
            for (int i = 0; i < 8; i++)
            {
                Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + "7"];
                PictureBox pb = new PictureBox();
                pb.Name = "PedoneNero" + (i + 1).ToString();
                pb.Tag = "Pedone";
                pb.Size = new Size(80, 80);
                pb.MouseUp += PictureBox_MouseUp;
                pb.MouseDown += PictureBox_MouseDown;
                pb.MouseMove += PictureBox_MouseMove;
                pb.Location = pnl.Location;
                pb.Image = Properties.Resources.PedoneNero;
                pb.BackColor = Color.Transparent;
                this.Controls.Add(pb);
                pb.Parent.Controls.Remove(pb);
                pnl.Controls.Add(pb);
                pb.Location = new Point(0, 0);
                pb.BringToFront();
                _LetteraColonna++;
            }
        }
        private void CreaTorri()
        {
            int _AppoggioChar;
            char _LetteraColonna = 'A';
            bool Nero = false;
            //Creo le 4 Torri
            for (int j = 1; j < 10; j = j + 7)
            {
                _LetteraColonna = 'A';
                for (int i = 0; i < 2; i++)
                {
                    //Creo una Torre
                    Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + j.ToString()];
                    PictureBox pb = new PictureBox();
                    if (Nero)
                    {
                        pb.Name = "TorreNera" + (i + 1).ToString();
                        pb.Image = Properties.Resources.TorreNera;
                    }
                    else
                    {
                        pb.Name = "TorreBianca" + (i + 1).ToString();
                        pb.Image = Properties.Resources.TorreBinca;
                    }
                    pb.Size = new Size(80, 80);
                    pb.Tag = "Torre";
                    pb.MouseUp += PictureBox_MouseUp;
                    pb.MouseDown += PictureBox_MouseDown;
                    pb.MouseMove += PictureBox_MouseMove;
                    pb.Location = pnl.Location;
                    pb.BackColor = Color.Transparent;
                    this.Controls.Add(pb);
                    pb.Parent.Controls.Remove(pb);
                    pnl.Controls.Add(pb);
                    pb.Location = new Point(0, 0);
                    pb.BringToFront();
                    _AppoggioChar = Convert.ToInt32(_LetteraColonna);
                    _AppoggioChar = _AppoggioChar + 7;
                    _LetteraColonna = Convert.ToChar(_AppoggioChar);
                }
                Nero = true;

            }
        }
        private void CreaCavalli()
        {
            int _AppoggioChar;
            char _LetteraColonna;
            bool Nero = false;
            //Creo i 4 Cavalli
            for (int j = 1; j < 10; j = j + 7)
            {
                _LetteraColonna = 'B';
                for (int i = 0; i < 2; i++)
                {
                    //Creo una Torre
                    Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + j.ToString()];
                    PictureBox pb = new PictureBox();
                    if (Nero)
                    {
                        pb.Name = "CavalloNero" + (i + 1).ToString();
                        pb.Image = Properties.Resources.CavalloNero;
                    }
                    else
                    {
                        pb.Name = "CavalloBianco" + (i + 1).ToString();
                        pb.Image = Properties.Resources.CavalloBianco;
                    }
                    pb.Size = new Size(80, 80);
                    pb.Tag = "Cavallo";
                    pb.MouseUp += PictureBox_MouseUp;
                    pb.MouseDown += PictureBox_MouseDown;
                    pb.MouseMove += PictureBox_MouseMove;
                    pb.Location = pnl.Location;
                    pb.BackColor = Color.Transparent;
                    this.Controls.Add(pb);
                    pb.Parent.Controls.Remove(pb);
                    pnl.Controls.Add(pb);
                    pb.Location = new Point(0, 0);
                    pb.BringToFront();
                    _AppoggioChar = Convert.ToInt32(_LetteraColonna);
                    _AppoggioChar = _AppoggioChar + 5;
                    _LetteraColonna = Convert.ToChar(_AppoggioChar);
                }
                Nero = true;

            }
        }
        private void CreaRe()
        {
            char _LetteraColonna = 'E';
            bool Nero = false;
            //Creo i Re
            for (int j = 1; j < 10; j = j + 7)
            {
                //Creo una Torre
                Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + j.ToString()];
                PictureBox pb = new PictureBox();
                if (Nero)
                {
                    pb.Name = "ReNero";
                    pb.Image = Properties.Resources.ReNero;
                }
                else
                {
                    pb.Name = "ReBianco";
                    pb.Image = Properties.Resources.ReBianco;
                }
                pb.Size = new Size(80, 80);
                pb.Tag = "Re";
                pb.MouseUp += PictureBox_MouseUp;
                pb.MouseDown += PictureBox_MouseDown;
                pb.MouseMove += PictureBox_MouseMove;
                pb.Location = pnl.Location;
                pb.BackColor = Color.Transparent;
                this.Controls.Add(pb);
                pb.Parent.Controls.Remove(pb);
                pnl.Controls.Add(pb);
                pb.Location = new Point(0, 0);
                pb.BringToFront();

                Nero = true;
            }
            //Program.PosizioneReNero = "E8";
            //Program.PosizioneReBianco = "E1";
        }
        private void CreaRegina()
        {
            char _LetteraColonna = 'D';
            bool Nero = false;
            //Creo le Regine
            for (int j = 1; j < 10; j = j + 7)
            {
                //Creo una Torre
                Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + j.ToString()];
                PictureBox pb = new PictureBox();
                if (Nero)
                {
                    pb.Name = "ReginaNera";
                    pb.Image = Properties.Resources.ReginaNera;
                }
                else
                {
                    pb.Name = "ReginaBianca";
                    pb.Image = Properties.Resources.ReginaBianca;
                }
                pb.Size = new Size(80, 80);
                pb.Tag = "Regina";
                pb.MouseUp += PictureBox_MouseUp;
                pb.MouseDown += PictureBox_MouseDown;
                pb.MouseMove += PictureBox_MouseMove;
                pb.Location = pnl.Location;
                pb.BackColor = Color.Transparent;
                this.Controls.Add(pb);
                pb.Parent.Controls.Remove(pb);
                pnl.Controls.Add(pb);
                pb.Location = new Point(0, 0);
                pb.BringToFront();

                Nero = true;
            }
        }
        private void CreaAlfieri()
        {
            int _AppoggioChar;
            char _LetteraColonna;
            bool Nero = false;
            //Creo i 4 alfieri
            for (int j = 1; j < 10; j = j + 7)
            {
                _LetteraColonna = 'C';
                for (int i = 0; i < 2; i++)
                {
                    //Creo una Torre
                    Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + j.ToString()];
                    PictureBox pb = new PictureBox();
                    if (Nero)
                    {
                        pb.Name = "AlfiereNero" + (i + 1).ToString();
                        pb.Image = Properties.Resources.AlfiereNero;
                    }
                    else
                    {
                        pb.Name = "AlfiereBianco" + (i + 1).ToString();
                        pb.Image = Properties.Resources.AlfiereBianco;
                    }
                    pb.Size = new Size(80, 80);
                    pb.Tag = "Alfiere";
                    pb.MouseUp += PictureBox_MouseUp;
                    pb.MouseDown += PictureBox_MouseDown;
                    pb.MouseMove += PictureBox_MouseMove;
                    pb.Location = pnl.Location;
                    pb.BackColor = Color.Transparent;
                    this.Controls.Add(pb);
                    pb.Parent.Controls.Remove(pb);
                    pnl.Controls.Add(pb);
                    pb.Location = new Point(0, 0);
                    pb.BringToFront();
                    _AppoggioChar = Convert.ToInt32(_LetteraColonna);
                    _AppoggioChar = _AppoggioChar + 3;
                    _LetteraColonna = Convert.ToChar(_AppoggioChar);
                }
                Nero = true;

            }
        }
        #endregion
    }
}
