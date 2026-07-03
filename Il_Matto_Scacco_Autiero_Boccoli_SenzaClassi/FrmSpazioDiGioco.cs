using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmSpazioDiGioco : Form
    {
        public FrmSpazioDiGioco()
        {
            InitializeComponent();
        }

        string _nomeFile;
        string NomeGiocatore1, NomeGiocatore2;
        string Modalita = "Classica";
        bool Turno;
        string AzioneFatta;
        bool Premuto = false;
        bool PartitaAvviata = false;
        Point PosizioneIniziale;
        string PosizioneDiPartenza;
        int NumeroParita;
        Panel PannelloDiPartenza;
        Panel[,] ScacchieraPanneli = new Panel[8, 8];
        Label lblTimer;
        Timer timerTurno;
        int secondiRimanenti = 30;
        List<Panel> caselleEvidenziate = new List<Panel>();
        List<string> modificatoriAttivi = new List<string>();

        public void ImpostaModalita(string modalita)
        {
            Modalita = modalita;
        }



        private void frmSpazioDiGioco_Load(object sender, EventArgs e)
        {
            Program.PopolaScacchieraPezzi();
            Program.PopolaScacchieraPosizioni();
            Program.PopolaScacchieraColori();
            CreaScachieraDiPanel();
            CreaFilaPedoniNeri();
            CreaFilaPedoniBianchi();
            CreaTorri();
            CreaCavalli();
            CreaAlfieri();
            CreaRe();
            CreaRegina();
            Program.ReBiancoMosso = false;
            Program.ReNeroMosso = false;
            Program.TorreBiancaDestraMossa = false;
            Program.TorreNeraDestraMossa = false;
            Program.TorreBiancaSinistraMossa = false;
            Program.TorreNeraSinistraMossa = false;
            Turno = true;
            NumeroParita = Program.TrovaNumeroPartita();
            if (Program.PartitaCaricata)
            {
                PartitaAvviata = true;
                Program.CaricaFile(_nomeFile, this, ref Turno, ref NomeGiocatore1, ref NomeGiocatore2);
                _nomeFile = _nomeFile.Replace(Application.StartupPath, "");
                NumeroParita = Convert.ToInt32(_nomeFile.Substring(8, 1));
            }

            if (Modalita == "Tempo")
            {
                lblTimer = new Label();
                lblTimer.Text = "30";
                lblTimer.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
                lblTimer.ForeColor = Color.Red;
                lblTimer.Size = new Size(100, 50);
                lblTimer.Location = new Point(700, 10);
                lblTimer.TextAlign = ContentAlignment.MiddleCenter;
                this.Controls.Add(lblTimer);

                timerTurno = new Timer();
                timerTurno.Interval = 1000;
                timerTurno.Tick += TimerTick;
                timerTurno.Start();
                secondiRimanenti = 30;
            }

            if (Modalita == "Dinamica")
            {
                CreaModificatoriDinamici();
            }
        }

        private void TimerTick(object sender, EventArgs e)
        {
            secondiRimanenti--;
            if (lblTimer != null)
                lblTimer.Text = secondiRimanenti.ToString();

            if (secondiRimanenti <= 0)
            {
                timerTurno.Stop();
                string nomeTurno = Turno ? NomeGiocatore1 : NomeGiocatore2;
                MessageBox.Show("Tempo scaduto per " + nomeTurno + "! Perde il turno!", "Tempo scaduto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Turno = !Turno;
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
                string pos = Program.RicomponiPosizione(riga, col);
                Panel pnl = (Panel)this.Controls["Casella" + pos];
                if (pnl != null)
                {
                    string tipo = tipi[rnd.Next(tipi.Length)];
                    pnl.BackColor = tipo == "Ghiacciata" ? Color.LightBlue :
                                    tipo == "Trappola" ? Color.Orange : Color.SandyBrown;
                    modificatoriAttivi.Add(pos + "," + tipo);
                }
            }
        }

        public void getNomeFileCaricato(string nomeFile)
        {
            _nomeFile = nomeFile;
        }
        public void GetNomiGiocatori(string NomeGiocatore1, string NomeGiocatore2)
        {
            this.NomeGiocatore1 = NomeGiocatore1;
            this.NomeGiocatore2 = NomeGiocatore2;
        }

        private void CreaFilaPedoniNeri()
        {
            int _AppoggioChar;
            char _LetteraColonna = 'A';
            for (int i = 0; i < 8; i++)
            {
                Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + "7"];
                PictureBox pb = new PictureBox();
                bool usaSoldato = (Modalita == "Innovativa" && i == 4);
                if (usaSoldato)
                {
                    pb.Name = "SoldatoNero1";
                    pb.Tag = "Soldato";
                    pb.Image = Image.FromFile(Application.StartupPath + "\\PedoneNero.png");
                }
                else
                {
                    pb.Name = "PedoneNero" + (i + 1).ToString();
                    pb.Tag = "Pedone";
                    pb.Image = Image.FromFile(Application.StartupPath + "\\PedoneNero.png");
                }
                pb.Size = new Size(80, 80);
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
                _AppoggioChar++;
                _LetteraColonna = Convert.ToChar(_AppoggioChar);
            }
        }
        private void CreaFilaPedoniBianchi()
        {
            int _AppoggioChar;
            char _LetteraColonna = 'A';
            for (int i = 0; i < 8; i++)
            {
                Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + "2"];
                PictureBox pb = new PictureBox();
                bool usaSoldato = (Modalita == "Innovativa" && i == 4);
                if (usaSoldato)
                {
                    pb.Name = "SoldatoBianco1";
                    pb.Tag = "Soldato";
                    pb.Image = Image.FromFile(Application.StartupPath + "\\PedoneBianco.png");
                }
                else
                {
                    pb.Name = "PedoneBianco" + (i + 1).ToString();
                    pb.Tag = "Pedone";
                    pb.Image = Image.FromFile(Application.StartupPath + "\\PedoneBianco.png");
                }
                pb.Size = new Size(80, 80);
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
                _AppoggioChar++;
                _LetteraColonna = Convert.ToChar(_AppoggioChar);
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
                    if(Nero)
                    {
                        pb.Name = "TorreNera" + (i + 1).ToString();
                        pb.Image = Image.FromFile(Application.StartupPath + "\\TorreNera.png");
                    }
                    else
                    {
                        pb.Name = "TorreBianca" + (i + 1).ToString();
                        pb.Image = Image.FromFile(Application.StartupPath + "\\TorreBianca.png");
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
            for (int j = 1; j < 10; j = j + 7)
            {
                _LetteraColonna = 'B';
                for (int i = 0; i < 2; i++)
                {
                    Panel pnl = (Panel)this.Controls["Casella" + _LetteraColonna.ToString() + j.ToString()];
                    PictureBox pb = new PictureBox();
                    bool usaPegaso = (Modalita == "Innovativa" && i == 0);
                    if (usaPegaso)
                    {
                        pb.Name = Nero ? "PegasoNero" + (i + 1).ToString() : "PegasoBianco" + (i + 1).ToString();
                        pb.Image = Image.FromFile(Application.StartupPath + "\\Cavallo" + (Nero ? "Nero" : "Bianco") + ".png");
                        pb.Tag = "Pegaso";
                    }
                    else if (Nero)
                    {
                        pb.Name = "CavalloNero" + (i + 1).ToString();
                        pb.Image = Image.FromFile(Application.StartupPath + "\\CavalloNero.png");
                        pb.Tag = "Cavallo";
                    }
                    else
                    {
                        pb.Name = "CavalloBianco" + (i + 1).ToString();
                        pb.Image = Image.FromFile(Application.StartupPath + "\\CavalloBianco.png");
                        pb.Tag = "Cavallo";
                    }
                    pb.Size = new Size(80, 80);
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
                    pb.Image = Image.FromFile(Application.StartupPath + "\\ReNero.png");
                }
                else
                {
                    pb.Name = "ReBianco";
                    pb.Image = Image.FromFile(Application.StartupPath + "\\ReBianco.png");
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
            Program.PosizioneReNero = "E8";
            Program.PosizioneReBianco = "E1";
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
                    pb.Image = Image.FromFile(Application.StartupPath + "\\ReginaNera.png");
                }
                else
                {
                    pb.Name = "ReginaBianca";
                    pb.Image = Image.FromFile(Application.StartupPath + "\\ReginaBianca.png");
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
                        pb.Image = Image.FromFile(Application.StartupPath + "\\AlfiereNero.png");
                    }
                    else
                    {
                        pb.Name = "AlfiereBianco" + (i + 1).ToString();
                        pb.Image = Image.FromFile(Application.StartupPath + "\\AlfiereBianco.png");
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

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox PictureBoxDaMuovere = (PictureBox)sender;
            PannelloDiPartenza = (Panel)PictureBoxDaMuovere.Parent;
            PosizioneDiPartenza = PannelloDiPartenza.Name.Substring(7, 2);
            Program.TrovaPosizioniInArray(PosizioneDiPartenza, out int RigaArray, out int ColonnaArray);
            bool ColorePezzoMosso = Program.ScacchieraColoriPezzi[RigaArray, ColonnaArray];

            if (ColorePezzoMosso == Turno)
            {
                Premuto = true;
                PosizioneIniziale = e.Location;
                PictureBoxDaMuovere.Parent.Controls.Remove(PictureBoxDaMuovere);
                this.Controls.Add(PictureBoxDaMuovere);
                PictureBoxDaMuovere.BringToFront();
                PictureBoxDaMuovere.Location = this.PointToClient(Control.MousePosition);

                if (Modalita == "Facilitata")
                {
                    MostraSuggerimentiMosse(PictureBoxDaMuovere);
                }
            }
        }

        private void MostraSuggerimentiMosse(PictureBox pb)
        {
            NascondiSuggerimentiMosse();
            string tipoPezzo = pb.Tag.ToString();
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    string posizione = Program.RicomponiPosizione(r, c);
                    if (Program.MossaPossibile(tipoPezzo, PosizioneDiPartenza, posizione))
                    {
                        Panel pnl = (Panel)this.Controls["Casella" + posizione];
                        if (pnl != null)
                        {
                            pnl.BackColor = Color.GreenYellow;
                            caselleEvidenziate.Add(pnl);
                        }
                    }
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
                mousePos.Offset(-PosizioneIniziale.X, -PosizioneIniziale.Y);
                PictureBoxDaMuovere.Location = mousePos;
            }
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (Premuto)
            {
                Premuto = false;
                if (Modalita == "Facilitata")
                    NascondiSuggerimentiMosse();

                AzioneFatta = "Mossa";
                PictureBox PictureBoxDaMuovere = (PictureBox)sender;
                string TipoPezzo = PictureBoxDaMuovere.Tag.ToString();
                string PosizioneDiArrivo;
                Panel PannelloSottoAlMouse;
                Point PosizioneMouse = Control.MousePosition;

                TrovaPannelloSottoIlMouse(PosizioneMouse, out PannelloSottoAlMouse, out PosizioneDiArrivo);

                if (PannelloSottoAlMouse != null && Program.MossaPossibile(TipoPezzo, PosizioneDiPartenza, PosizioneDiArrivo))
                {
                    if (Turno)
                    {
                        Turno = false;
                    }
                    else
                    {
                        Turno = true;
                    }

                    if (timerTurno != null)
                    {
                        timerTurno.Stop();
                        secondiRimanenti = 30;
                        timerTurno.Start();
                    }

                    if (PannelloSottoAlMouse.Controls.Count > 0)
                    {
                        PannelloSottoAlMouse.Controls.RemoveAt(0);
                    }
                    Program.SpostaPictureBox(PictureBoxDaMuovere, PannelloSottoAlMouse);

                    //Ricavo tutte le informazioni necessarie per spostare il pezzo
                    Program.TrovaPosizioniInArray(PosizioneDiArrivo, out int NuovaRigaArray, out int NuovaColonnaArray);
                    Program.TrovaPosizioniInArray(PosizioneDiPartenza, out int RigaArray, out int ColonnaArray);
                    Program.ScomponiPosizione(PosizioneDiArrivo, out char Colonna, out int Riga);

                    bool _ColorePezzoDaMuovere = Program.ScacchieraColoriPezzi[RigaArray, ColonnaArray];

                    //Controllo per Arrocco
                    if (TipoPezzo == "Re" && Program.ArroccoPossibile(PosizioneDiPartenza, PosizioneDiArrivo, out string PosizionePartenzaTorreInteressata))
                    {


                        AzioneFatta = PosizionePartenzaTorreInteressata;

                        //Se è stato fatto l'arrocco devo spostare anche la torre interssata
                        string PosizioneArrivoTorreInteressata = Program.TrovaPosizioniTorriPerArrocco(PosizionePartenzaTorreInteressata);
                        //Trovo le informazioni necessarie per spostare la torre
                        Program.TrovaPosizioniInArray(PosizionePartenzaTorreInteressata, out int RigaArrayTorre, out int ColonnaArrayTorre);
                        Program.TrovaPosizioniInArray(PosizioneArrivoTorreInteressata, out int NuovaRigaArrayTorre, out int NuovaColonnaArrayTorre);
                        Program.ScomponiPosizione(PosizionePartenzaTorreInteressata, out char ColonnaPartenzaTorre, out int RigaPartenzaTorre);
                        Program.ScomponiPosizione(PosizioneArrivoTorreInteressata, out char ColonnaArrivoTorre, out int RigaArrivoTorre);
                        bool ColoreTorre = Program.ScacchieraColoriPezzi[RigaArrayTorre, ColonnaArrayTorre];

                        //Sposto la torre
                        Program.SpostaPezzoDaCodice(RigaArrayTorre, ColonnaArrayTorre, NuovaRigaArrayTorre, NuovaColonnaArrayTorre, ColoreTorre);

                        //Trovo le informazioni per sostare la PictureBox della Torre
                        Panel PannelloSottoLaTorre = (Panel)this.Controls["Casella" + ColonnaPartenzaTorre.ToString() + RigaPartenzaTorre.ToString()];
                        Panel PannelloDestinazioneTorre = (Panel)this.Controls["Casella" + ColonnaArrivoTorre.ToString() + RigaArrivoTorre.ToString()];
                        PictureBox PictureBoxTorre = (PictureBox)PannelloSottoLaTorre.Controls[0];
                        Program.SpostaPictureBox(PictureBoxTorre, PannelloDestinazioneTorre);
                    }

                    //Sposto il pezzo da codice
                    Program.SpostaPezzoDaCodice(RigaArray, ColonnaArray, NuovaRigaArray, NuovaColonnaArray, _ColorePezzoDaMuovere);

                    // Controllo se il pedone è arrivato all'ultima riga
                    //In caso faccio la promozione
                    if (TipoPezzo == "Pedone" &&
                       (Riga == 1 || Riga == 8))
                    {
                        Program.Promozione(PictureBoxDaMuovere, NuovaRigaArray, NuovaColonnaArray, Riga, _ColorePezzoDaMuovere, out AzioneFatta);
                    }

                    //Se è stato mosso un re cambio la sua posizione sul Program
                    if (TipoPezzo == "Re")
                    {
                        if (_ColorePezzoDaMuovere)
                            Program.ReBiancoMosso = true;
                        else
                            Program.ReNeroMosso = true;

                        if (_ColorePezzoDaMuovere)
                        {
                            Program.PosizioneReBianco = PosizioneDiArrivo;
                        }
                        else
                        {
                            Program.PosizioneReNero = PosizioneDiArrivo;
                        }
                    }

                    Program.SalvaSuFile(TipoPezzo, PosizioneDiPartenza, PosizioneDiArrivo, "Partita" + NumeroParita + ".txt", AzioneFatta, ref PartitaAvviata, NomeGiocatore1, NomeGiocatore2);

                    if (Modalita == "Dinamica")
                    {
                        ApplicaEffettoModificatore(PosizioneDiArrivo, TipoPezzo, _ColorePezzoDaMuovere);
                    }

                    Program.ControlloSeReMinacciato(this);

                    //Controlla se è Scacco Matto
                    if (Program.ScaccoMatto(!_ColorePezzoDaMuovere))
                    {
                        string NomeVincitore;
                        if (_ColorePezzoDaMuovere)
                            NomeVincitore = NomeGiocatore1;
                        else
                            NomeVincitore = NomeGiocatore2;
                        Program.SalvaVincitoreSuFile(NumeroParita, NomeVincitore);
                        FrmVittoria frmVittoria = new FrmVittoria(NomeVincitore);
                        frmVittoria.ShowDialog();
                        this.Close();
                    }
                }
                else
                {
                    //Rimetto la PictureBox al suo posto 
                    PannelloDiPartenza.Controls.Add(PictureBoxDaMuovere);
                    PictureBoxDaMuovere.Location = new Point(0, 0);
                }
            }
        }



        private void ApplicaEffettoModificatore(string posizione, string tipoPezzo, bool colore)
        {
            foreach (string mod in modificatoriAttivi)
            {
                string[] parti = mod.Split(',');
                if (parti[0] == posizione)
                {
                    string effetto = parti[1];
                    string giocatore = colore ? NomeGiocatore1 : NomeGiocatore2;
                    switch (effetto)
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

        private void TrovaPannelloSottoIlMouse(Point PosizioneMouse, out Panel pannelloSottoMouse, out string PosizioneDiArrivo)
        {
            pannelloSottoMouse = null;
            PosizioneDiArrivo = "";
            foreach (Panel pannello in ScacchieraPanneli)
            {
                if (pannello.RectangleToScreen(pannello.ClientRectangle).Contains(PosizioneMouse))
                {
                    pannelloSottoMouse = pannello;
                    PosizioneDiArrivo = pannelloSottoMouse.Name.Substring(7, 2);
                    break;
                }
            }
        }                

        private void CreaScachieraDiPanel()
        {
            char _LetteraColonna = 'A';
            int _NumeroRiga = 8, _AppoggioChar;
            bool _AlternanzaColonna = false;
            bool _AlternanzaRiga = true;

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Panel pnl = new Panel();
                    pnl.Name = "Casella" + _LetteraColonna.ToString() + _NumeroRiga.ToString();
                    pnl.Size = new Size(80, 80);
                    pnl.Location = new Point(10 + j * 80, 10 + i * 80);
                    if (_AlternanzaColonna)
                    {
                        pnl.BackColor = Program.ColoreInserito;
                        _AlternanzaColonna = false;
                    }
                    else
                    {
                        pnl.BackColor = Color.White;
                        _AlternanzaColonna = true;
                    }
                    this.Controls.Add(pnl);
                    Program.TrovaPosizioniInArray(_LetteraColonna+_NumeroRiga.ToString(),out int RigaArray, out int ColonnaArray);
                    ScacchieraPanneli[RigaArray, ColonnaArray]=pnl;
                    _AppoggioChar = Convert.ToInt32(_LetteraColonna);
                    _AppoggioChar++;
                    _LetteraColonna = Convert.ToChar(_AppoggioChar);
                }
                _NumeroRiga--;
                _LetteraColonna = 'A';
                if (_AlternanzaRiga)
                {
                    _AlternanzaColonna = true;
                    _AlternanzaRiga = false;
                }
                else
                {
                    _AlternanzaRiga = true;
                    _AlternanzaColonna = false;
                }

            }
        }
    }
}
