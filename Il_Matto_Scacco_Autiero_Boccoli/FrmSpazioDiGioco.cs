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
            ListaPannelli = (ClsScacchieraBL.TrovaListaPannelli(Partita.Scacchiera, Program.eColore.Bianco));//Colore bianco fisso perchè per ora non c'è la scacchiera dal POV del nero
            CreaScachieraDiPanel(ListaPannelli);
            GeneraPbPezzi();
        }

        //Funzione che crea tutte le PictureBox dei pezzi
        private void GeneraPbPezzi()
        {
            CreaPbPedoni();
            CreaPbCavalli();
            CreaPbAlfieri();
            CreaPbRegine();
            CreaPbTorri();
            CreaPbRe();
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
                    TrunoDel = TrunoDel == Program.eColore.Nero ? Program.eColore.Bianco : Program.eColore.Nero; //Toggle del turno 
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
        public static void SpostaPictureBox(PictureBox PictureBoxDaMuovere, Panel PannelloDestinazione)
        {
            //Se nella destinazione c'era un'altra PictureBox la rimuovo
            if (PannelloDestinazione.Controls.Count > 0)
                PannelloDestinazione.Controls.RemoveAt(0);

            PictureBoxDaMuovere.Parent.Controls.Remove(PictureBoxDaMuovere);
            PannelloDestinazione.Controls.Add(PictureBoxDaMuovere);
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
        private void CreaPbPedoni()
        {

            char _LetteraColonna;
            for (int i = 2; i < 8; i += 5)
            {
                _LetteraColonna = 'A';
                for (int j = 0; j < 8; j++)
                {
                    Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + i.ToString()];
                    PictureBox pb = new PictureBox()
                    {
                        Name = "PedoneB" + (j + 1).ToString(),
                        Tag = "Pedone",
                        Size = new Size(80, 80),
                        Image = i == 2 ? Properties.Resources.PedoneBianco : Properties.Resources.PedoneNero,
                        Location = new Point(0, 0),                        
                    };
                    //Aggiunta degli eventi
                    AggiungiMetodiMovimentoPb(ref pb);
                    pnl.Controls.Add(pb);
                    
                    _LetteraColonna++;
                }
            }
            
        }       
        private void CreaPbCavalli()
        {
            char _LetteraColonna;
            //Creo i 4 Cavalli
            for (int i = 1; i < 10; i = i + 7)
            {
                _LetteraColonna = 'B';
                for (int j = 0; j < 2; j++)
                {
                    //Creo un cavallo
                    Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + i.ToString()];
                    PictureBox pb = new PictureBox()
                    {
                        Name = "Cavallo" + (i + 1).ToString(),
                        Location = new Point(0, 0),
                        Image = i == 1 ? Properties.Resources.CavalloBianco : Properties.Resources.CavalloNero,
                        Size = new Size(80, 80),
                        Tag = "Cavallo"
                    };
                    //Aggiunta degli eventi
                    AggiungiMetodiMovimentoPb(ref pb);                   
                    pnl.Controls.Add(pb);

                    _LetteraColonna = 'G';
                }

            }
        }

        private void CreaPbAlfieri()
        {
            char _LetteraColonna;
            //Creo i 4 alfieri
            for (int i = 1; i < 10; i = i + 7)
            {
                _LetteraColonna = 'C';
                for (int j = 0; j < 2; j++)
                {
                    //Creo un Alfiere
                    Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + i.ToString()];
                    PictureBox pb = new PictureBox()
                    {
                        Name = "Alfiere" + (j + 1).ToString(),
                        Location = new Point(0, 0),
                        Image = i == 1 ? Properties.Resources.AlfiereBianco : Properties.Resources.AlfiereNero,
                        Size = new Size(80, 80),
                        Tag = "Alfiere"
                    };
                    //Aggiunta degli eventi
                    AggiungiMetodiMovimentoPb(ref pb);
                    pnl.Controls.Add(pb);

                    _LetteraColonna = 'F';
                }
            }
        }

        private void CreaPbTorri()
        {
            char _LetteraColonna = 'A';
            //Creo le 4 Torri
            for (int i = 1; i < 10; i = i + 7)
            {
                _LetteraColonna = 'A';
                for (int j = 0; j < 2; j++)
                {
                    //Creo una Torre
                    Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + i.ToString()];
                    PictureBox pb = new PictureBox()
                    {
                        Name = "Torre" + (j + 1).ToString(),
                        Location = new Point(0, 0),
                        Image = i == 1 ? Properties.Resources.TorreBinca : Properties.Resources.TorreNera,
                        Size = new Size(80, 80),
                        Tag = "Torre"
                    };
                    //Aggiunta degli eventi
                    AggiungiMetodiMovimentoPb(ref pb);
                    pnl.Controls.Add(pb);

                    _LetteraColonna = 'H';
                }
            }
        }

        private void CreaPbRegine()
        {
            char _LetteraColonna = 'D';
            //Creo le Regine
            for (int i = 1; i < 10; i = i + 7)
            {
                //Creo un Re
                Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + i.ToString()];
                PictureBox pb = new PictureBox()
                {
                    Name = "Regina" + (i + 1).ToString(),
                    Location = new Point(0, 0),
                    Image = i == 1 ? Properties.Resources.ReginaBianca : Properties.Resources.ReginaNera,
                    Size = new Size(80, 80),
                    Tag = "Regina"
                };
                //Aggiunta degli eventi
                AggiungiMetodiMovimentoPb(ref pb);
                pnl.Controls.Add(pb);
            }
        }
        private void CreaPbRe()
        {
            char _LetteraColonna = 'E';
            //Creo i Re
            for (int i = 1; i < 10; i = i + 7)
            {
                //Creo un Re
                Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + i.ToString()];
                PictureBox pb = new PictureBox()
                {
                    Name = "Re" + (i + 1).ToString(),
                    Location = new Point(0, 0),
                    Image = i == 1 ? Properties.Resources.ReBianco : Properties.Resources.ReNero,
                    Size = new Size(80, 80),
                    Tag = "Re"
                };
                //Aggiunta degli eventi
                AggiungiMetodiMovimentoPb(ref pb);
                pnl.Controls.Add(pb);
            }
            //Program.PosizioneReNero = "E8";
            //Program.PosizioneReBianco = "E1";
        }        


        private void AggiungiMetodiMovimentoPb(ref PictureBox pb)
        {
            pb.MouseUp += PictureBox_MouseUp;
            pb.MouseDown += PictureBox_MouseDown;
            pb.MouseMove += PictureBox_MouseMove;
        }

        #endregion
    }
}
