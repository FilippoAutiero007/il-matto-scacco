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
                ClsCasellaDL PosizioneFinale = null;
                Panel PannelloSottoAlMouse;
                Point PosizioneMouse = Control.MousePosition;

                TrovaPannelloSottoIlMouse(PosizioneMouse, out PannelloSottoAlMouse);

                try
                {
                    ClsGiocatoreBL.Mossa(PosizioneIniziale, PosizioneFinale, Partita.Giocatore1, Partita.Scacchiera);
                }
                catch (Exception ex)
                {
                    
                }
                
            }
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

            int _AppoggioChar;
            char _LetteraColonna = 'A';
            for (int i = 0; i < 8; i++)
            {
                Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + "6"];
                PictureBox pb = new PictureBox();
                pb.Name = "PedoneBianco" + (i + 1).ToString();
                pb.Tag = "Pedone";
                pb.Size = new Size(80, 80);
                pb.MouseUp += PictureBox_MouseUp;
                pb.MouseDown += PictureBox_MouseDown;
                pb.MouseMove += PictureBox_MouseMove;
                pb.Location = pnl.Location;
                pb.Image = Image.FromFile(Application.StartupPath + "\\PedoneBianco.png");
                pb.BackColor = Color.Transparent;
                this.Controls.Add(pb);
                pb.Parent.Controls.Remove(pb);
                pnl.Controls.Add(pb);
                pb.Location = new Point(0, 0);
                pb.BringToFront();
                _AppoggioChar = Convert.ToInt32(_LetteraColonna);
                _AppoggioChar++;
                _LetteraColonna = Convert.ToChar(_AppoggioChar);
            }
        }
        #endregion
    }
}
