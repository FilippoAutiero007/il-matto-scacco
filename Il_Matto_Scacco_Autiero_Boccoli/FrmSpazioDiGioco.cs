using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmSpazioDiGioco : Form
    {
        ClsPartitaDL Partita;
        string _modalita;

        ClsCasellaDL PosizioneIniziale;
        Program.eColore TrunoDel;

        List<Panel> ListaPannelli;

        Point PosizioneMouseIniziale;
        bool Premuto;

        Stack<Tuple<ClsCasellaDL, ClsCasellaDL, ClsPezzoDL>> CronologiaMosse = new Stack<Tuple<ClsCasellaDL, ClsCasellaDL, ClsPezzoDL>>();

        List<ClsPezzoDL> PezziCatturatiBianco = new List<ClsPezzoDL>();
        List<ClsPezzoDL> PezziCatturatiNero = new List<ClsPezzoDL>();

        // Facilitata
        List<Panel> caselleEvidenziate = new List<Panel>();

        // Tempo
        Label lblTimer;
        Timer timerTurno;
        int secondiRimanenti = 30;

        // Dinamica
        List<string> modificatoriAttivi = new List<string>();

        public FrmSpazioDiGioco(ClsPartitaDL Partita, string modalita = "Classica")
        {
            InitializeComponent();
            this.Partita = Partita;
            _modalita = modalita;
            TrunoDel = Program.eColore.Bianco;
            ListaPannelli = ClsScacchieraBL.TrovaListaPannelli(Partita.Scacchiera, Program.eColore.Bianco);
            CreaScachieraDiPanel(ListaPannelli);
            GeneraPbPezzi();
            CreaPulsanteUndo();
            CreaLabelNomi();
            Text = "Il Matto Scacco - Modalità " + _modalita;

            if (_modalita == "Tempo")
                CreaTimer();

            if (_modalita == "Dinamica")
                CreaModificatoriDinamici();
        }

        private void CreaTimer()
        {
            lblTimer = new Label();
            lblTimer.Text = "30";
            lblTimer.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            lblTimer.ForeColor = Color.Red;
            lblTimer.Size = new Size(100, 50);
            lblTimer.Location = new Point(700, 10);
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(lblTimer);

            timerTurno = new Timer();
            timerTurno.Interval = 1000;
            timerTurno.Tick += TimerTick;
            timerTurno.Start();
            secondiRimanenti = 30;
        }

        private void TimerTick(object sender, EventArgs e)
        {
            secondiRimanenti--;
            if (lblTimer != null)
                lblTimer.Text = secondiRimanenti.ToString();

            if (secondiRimanenti <= 0)
            {
                timerTurno.Stop();
                string nomeTurno = TrunoDel == Program.eColore.Bianco ? Partita.Giocatore1.Nome : Partita.Giocatore2.Nome;
                MessageBox.Show("Tempo scaduto per " + nomeTurno + "! Perde il turno!", "Tempo scaduto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TrunoDel = TrunoDel == Program.eColore.Nero ? Program.eColore.Bianco : Program.eColore.Nero;
                secondiRimanenti = 30;
                timerTurno.Start();
            }
        }

        private void CreaModificatoriDinamici()
        {
            Random rnd = new Random();
            string[] tipi = { "Ghiacciata", "Trappola", "Fango" };
            for (int k = 0; k < 4; k++)
            {
                int riga = rnd.Next(0, 8);
                int col = rnd.Next(0, 8);
                string pos = Program.ComponiPosizione(riga, col);
                Panel pnl = (Panel)Controls["Casella" + pos];
                if (pnl != null)
                {
                    string tipo = tipi[rnd.Next(tipi.Length)];
                    pnl.BackColor = tipo == "Ghiacciata" ? Color.LightBlue :
                                    tipo == "Trappola" ? Color.Orange : Color.SandyBrown;
                    modificatoriAttivi.Add(pos + "," + tipo);
                }
            }
        }

        private void CreaLabelNomi()
        {
            Label lb1 = new Label()
            {
                Text = Partita.Giocatore1.Nome + " (Bianco)",
                Location = new Point(10, ListaPannelli.Last().Bottom + 10),
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true
            };
            Label lb2 = new Label()
            {
                Text = Partita.Giocatore2.Nome + " (Nero)",
                Location = new Point(300, ListaPannelli.Last().Bottom + 10),
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true
            };
            Controls.Add(lb1);
            Controls.Add(lb2);
        }

        private void CreaPulsanteUndo()
        {
            Button btUndo = new Button()
            {
                Text = "UNDO",
                Location = new Point(ListaPannelli.Last().Right - 80, ListaPannelli.Last().Bottom + 10),
                Size = new Size(80, 40),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btUndo.Click += BtUndo_Click;
            Controls.Add(btUndo);
        }

        private void BtUndo_Click(object sender, EventArgs e)
        {
            if (CronologiaMosse.Count > 0)
            {
                var mossaPrecedente = CronologiaMosse.Pop();
                ClsCasellaDL da = mossaPrecedente.Item1;
                ClsCasellaDL a = mossaPrecedente.Item2;
                ClsPezzoDL pezzoMangiato = mossaPrecedente.Item3;

                //Il pezzo mosso è attualmente in a (destinazione)
                ClsPezzoDL pezzoMosso = a.PezzoOspitato;
                //Rimuovo il pezzo dalla destinazione
                a.PezzoOspitato = null;
                //Rimetto il pezzo nella posizione originale
                da.PezzoOspitato = pezzoMosso;
                //Ripristino il pezzo mangiato se c'era
                a.PezzoOspitato = pezzoMangiato;

                TrunoDel = TrunoDel == Program.eColore.Nero ? Program.eColore.Bianco : Program.eColore.Nero;

                AggiornaSchermata();
            }
        }

        private void AggiornaSchermata()
        {
            //Rigenera tutte le PictureBox
            foreach (Control c in Controls.OfType<PictureBox>().ToList())
                Controls.Remove(c);
            foreach (Panel p in ListaPannelli)
            {
                while (p.Controls.Count > 0)
                    p.Controls.RemoveAt(0);
            }
            GeneraPbPezzi();
        }

        private void GeneraPbPezzi()
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    ClsPezzoDL pezzo = Partita.Scacchiera.Scacchiera[i, j].PezzoOspitato;
                    if (pezzo != null)
                    {
                        string nomeCasella = Program.ComponiPosizione(i, j);
                        Panel pnl = (Panel)Controls["Casella" + nomeCasella];
                        if (pnl != null)
                        {
                            PictureBox pb = CreaPictureBoxDaPezzo(pezzo, nomeCasella);
                            if (pb != null)
                            {
                                AggiungiMetodiMovimentoPb(ref pb);
                                pnl.Controls.Add(pb);
                            }
                        }
                    }
                }
            }
        }

        private PictureBox CreaPictureBoxDaPezzo(ClsPezzoDL pezzo, string posizione)
        {
            PictureBox pb = new PictureBox()
            {
                Size = new Size(80, 80),
                Location = new Point(0, 0),
                Tag = Program.GetTipoPezzo(pezzo)
            };

            if (pezzo is ClsPedoneDL)
                pb.Image = pezzo.Colore == Program.eColore.Bianco ? Properties.Resources.PedoneBianco : Properties.Resources.PedoneNero;
            else if (pezzo is ClsCavalloDL)
                pb.Image = pezzo.Colore == Program.eColore.Bianco ? Properties.Resources.CavalloBianco : Properties.Resources.CavalloNero;
            else if (pezzo is ClsAlfiereDL)
                pb.Image = pezzo.Colore == Program.eColore.Bianco ? Properties.Resources.AlfiereBianco : Properties.Resources.AlfiereNero;
            else if (pezzo is ClsTorreDL)
                pb.Image = pezzo.Colore == Program.eColore.Bianco ? Properties.Resources.TorreBinca : Properties.Resources.TorreNera;
            else if (pezzo is ClsReginaDL)
                pb.Image = pezzo.Colore == Program.eColore.Bianco ? Properties.Resources.ReginaBianca : Properties.Resources.ReginaNera;
            else if (pezzo is ClsReDL)
                pb.Image = pezzo.Colore == Program.eColore.Bianco ? Properties.Resources.ReBianco : Properties.Resources.ReNero;
            else
                return null;

            return pb;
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
            PictureBox PictureBoxDaMuovere = (PictureBox)sender;
            Panel PannelloDiPartenza = (Panel)PictureBoxDaMuovere.Parent;
            string NomeCasella = PannelloDiPartenza.Name.Substring(7, 2);
            PosizioneIniziale = Program.TrovaCasellaDaNome(NomeCasella, Partita.Scacchiera);

            if (PosizioneIniziale.PezzoOspitato != null && PosizioneIniziale.PezzoOspitato.Colore == TrunoDel)
            {
                Premuto = true;
                PosizioneMouseIniziale = e.Location;
                PictureBoxDaMuovere.Parent.Controls.Remove(PictureBoxDaMuovere);
                this.Controls.Add(PictureBoxDaMuovere);
                PictureBoxDaMuovere.BringToFront();
                PictureBoxDaMuovere.Location = this.PointToClient(Control.MousePosition);

                if (_modalita == "Facilitata")
                    MostraSuggerimentiMosse(PictureBoxDaMuovere);
            }
        }

        private void MostraSuggerimentiMosse(PictureBox pb)
        {
            NascondiSuggerimentiMosse();
            foreach (Panel pnl in ListaPannelli)
            {
                string nomeCasella = pnl.Name.Substring(7, 2);
                ClsCasellaDL casella = Program.TrovaCasellaDaNome(nomeCasella, Partita.Scacchiera);
                if (casella != PosizioneIniziale)
                {
                    try
                    {
                        ClsPezzoDL pezzo = PosizioneIniziale.PezzoOspitato;
                        bool possibile = false;
                        if (pezzo is ClsPedoneDL)
                            possibile = ClsPedoneBL.MossaDelPedonePossibile((ClsPedoneDL)pezzo, PosizioneIniziale, casella, Partita.Scacchiera);
                        else if (pezzo is ClsCavalloDL)
                            possibile = ClsCavalloBL.MossaDelCavalloPossibile((ClsCavalloDL)pezzo, PosizioneIniziale, casella, Partita.Scacchiera);
                        else if (pezzo is ClsAlfiereDL)
                            possibile = ClsAlfiereBL.MossaDellAlfierePossibile((ClsAlfiereDL)pezzo, PosizioneIniziale, casella, Partita.Scacchiera);
                        else if (pezzo is ClsTorreDL)
                            possibile = ClsTorreBL.MossaDellaTorrePossibile((ClsTorreDL)pezzo, PosizioneIniziale, casella, Partita.Scacchiera);
                        else if (pezzo is ClsReginaDL)
                            possibile = ClsReginaBL.MossaDellaReginaPossibile((ClsReginaDL)pezzo, PosizioneIniziale, casella, Partita.Scacchiera);
                        else if (pezzo is ClsReDL)
                            possibile = ClsReBL.MossaDelRePossibile((ClsReDL)pezzo, PosizioneIniziale, casella, Partita.Scacchiera);
                        else if (pezzo is ClsPegasoDL)
                            possibile = ClsPegasoBL.MossaDelPegasoPossibile((ClsPegasoDL)pezzo, PosizioneIniziale, casella, Partita.Scacchiera);
                        else if (pezzo is ClsSoldatoDL)
                            possibile = ClsSoldatoBL.MossaDelSoldatoPossibile((ClsSoldatoDL)pezzo, PosizioneIniziale, casella, Partita.Scacchiera);

                        if (possibile)
                        {
                            pnl.BackColor = Color.GreenYellow;
                            caselleEvidenziate.Add(pnl);
                        }
                    }
                    catch { }
                }
            }
        }

        private void NascondiSuggerimentiMosse()
        {
            foreach (Panel pnl in caselleEvidenziate)
            {
                int r, c;
                Program.TrovaPosizioniInArray(pnl.Name.Substring(7, 2), out r, out c);
                pnl.BackColor = (r + c) % 2 == 0 ? Color.White : Program.ColoreInserito;
            }
            caselleEvidenziate.Clear();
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

                if (_modalita == "Facilitata")
                    NascondiSuggerimentiMosse();

                PictureBox PictureBoxDaMuovere = (PictureBox)sender;
                Panel PannelloSottoAlMouse;
                Point PosizioneMouse = Control.MousePosition;

                TrovaPannelloSottoIlMouse(PosizioneMouse, out PannelloSottoAlMouse);
                if (PannelloSottoAlMouse == null)
                {
                    Panel PannelloDiPartenza = (Panel)Controls["Casella" + PosizioneIniziale.Posizione];
                    if (PannelloDiPartenza != null)
                    {
                        PannelloDiPartenza.Controls.Add(PictureBoxDaMuovere);
                        PictureBoxDaMuovere.Location = new Point(0, 0);
                    }
                    return;
                }
                string NomeCasella = PannelloSottoAlMouse.Name.Substring(7, 2);
                ClsCasellaDL PosizioneFinale = Program.TrovaCasellaDaNome(NomeCasella, Partita.Scacchiera);

                try
                {
                    ClsPezzoDL pezzoMangiato = PosizioneFinale.PezzoOspitato;

                    ClsGiocatoreBL.Mossa(PosizioneIniziale, PosizioneFinale, Partita.Giocatore1, Partita.Scacchiera);

                    CronologiaMosse.Push(Tuple.Create(PosizioneIniziale, PosizioneFinale, pezzoMangiato));

                    if (timerTurno != null)
                    {
                        timerTurno.Stop();
                        secondiRimanenti = 30;
                        timerTurno.Start();
                    }

                    if (pezzoMangiato is ClsReDL)
                    {
                        ClsGiocatoreDL vincitore = TrunoDel == Program.eColore.Bianco ? Partita.Giocatore1 : Partita.Giocatore2;
                        string nomeVinto = TrunoDel == Program.eColore.Bianco ? Partita.Giocatore2.Nome : Partita.Giocatore1.Nome;
                        Program.SalvaVittoria(vincitore);
                        FrmVittoria frmVittoria = new FrmVittoria(vincitore.Nome, nomeVinto);
                        frmVittoria.ShowDialog();
                        Close();
                        return;
                    }

                    if (PosizioneFinale.PezzoOspitato is ClsPedoneDL)
                    {
                        if (PosizioneFinale.Riga == 7 || PosizioneFinale.Riga == 0)
                        {
                            FrmPromozione frmPromozione = new FrmPromozione(TrunoDel);
                            if (frmPromozione.ShowDialog() == DialogResult.OK)
                            {
                                ClsPezzoDL nuovoPezzo = CreaPezzoDaScelta(frmPromozione.Scelta, TrunoDel);
                                PosizioneFinale.PezzoOspitato = nuovoPezzo;
                            }
                        }
                    }

                    if (_modalita == "Dinamica")
                    {
                        ApplicaEffettoModificatore(NomeCasella, TrunoDel);
                    }

                    TrunoDel = TrunoDel == Program.eColore.Nero ? Program.eColore.Bianco : Program.eColore.Nero;
                    AggiornaSchermata();
                }
                catch (Exception)
                {
                    Panel PannelloDiPartenza = (Panel)Controls["Casella" + PosizioneIniziale.Posizione];
                    if (PannelloDiPartenza != null)
                    {
                        PannelloDiPartenza.Controls.Add(PictureBoxDaMuovere);
                        PictureBoxDaMuovere.Location = new Point(0, 0);
                    }
                }
            }
        }

        private void ApplicaEffettoModificatore(string posizione, Program.eColore colore)
        {
            foreach (string mod in modificatoriAttivi)
            {
                string[] parti = mod.Split(',');
                if (parti[0] == posizione)
                {
                    string giocatore = colore == Program.eColore.Bianco ? Partita.Giocatore1.Nome : Partita.Giocatore2.Nome;
                    switch (parti[1])
                    {
                        case "Ghiacciata":
                            MessageBox.Show(giocatore + ": Casella ghiacciata! Il pezzo scivola!", "Effetto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;
                        case "Trappola":
                            MessageBox.Show(giocatore + ": Trappola! Il pezzo è intrappolato per 2 turni!", "Effetto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            break;
                        case "Fango":
                            MessageBox.Show(giocatore + ": Fango! Il pezzo si muove più lentamente!", "Effetto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;
                    }
                    break;
                }
            }
        }

        private ClsPezzoDL CreaPezzoDaScelta(string scelta, Program.eColore colore)
        {
            switch (scelta)
            {
                case "Regina": return new ClsReginaDL(true, colore);
                case "Torre": return new ClsTorreDL(true, colore);
                case "Alfiere": return new ClsAlfiereDL(true, colore);
                case "Cavallo": return new ClsCavalloDL(true, colore);
                default: return new ClsReginaDL(true, colore);
            }
        }

        public static void SpostaPictureBox(PictureBox PictureBoxDaMuovere, Panel PannelloDestinazione)
        {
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

        private void AggiungiMetodiMovimentoPb(ref PictureBox pb)
        {
            pb.MouseUp += PictureBox_MouseUp;
            pb.MouseDown += PictureBox_MouseDown;
            pb.MouseMove += PictureBox_MouseMove;
        }
    }
}