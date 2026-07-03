using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.IO;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public class Program
    {
        /// <summary>
        /// Punto di ingresso principale dell'applicazione.
        /// </summary>
        [STAThread]
         static void Main()
         {
            // procedure 
            //PopolaScacchieraPezzi();
            //PopolaScacchieraPosizioni();
            //PopolaScacchieraColori();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmMenu());

         }
        //Enumeratori
        public enum Traiettorie
        {
            Alto,
            AltoDestra,
            Destra,
            BassoDestra,
            Basso,
            BassoSinistra,
            Sinistra,
            AltoSinistra
        }
        //Variabili per la musica ed effetti sonori
        public static bool MusicaAvviata;
        //Variabili per il colore della scacchiera
        public static Color ColoreInserito = Color.Black;
        //Variabili per Caricare la partita
        public static bool PartitaCaricata;
        public static bool NomeFile;
        // matrici
        static public string[,,] Scacchiera = new string[8, 8, 2];
        static public bool[,] ScacchieraColoriPezzi = new bool[8, 8];
        static public string PosizioneReBianco;
        static public string PosizioneReNero;

        static public bool ReNeroMosso;
        static public bool ReBiancoMosso;
        static public bool TorreBiancaDestraMossa;
        static public bool TorreBiancaSinistraMossa;
        static public bool TorreNeraSinistraMossa;
        static public bool TorreNeraDestraMossa;


        public static int TrovaNumeroPartita()
        {
            //Per trovare il numero più alto controllo il file che memorizza le partite
            string _NomeFile = "PartiteFatte.txt";
            string UltimaPartita = "";
            int NumeroPartitaPrecedente;
            StreamReader sr = new StreamReader(_NomeFile);

            while (!sr.EndOfStream)
            {
                UltimaPartita = sr.ReadLine();
            }
            sr.Close();

            if (UltimaPartita == "")
                NumeroPartitaPrecedente = 0;
            else
                NumeroPartitaPrecedente = Convert.ToInt32(UltimaPartita.Substring(7, 1));

            return NumeroPartitaPrecedente + 1;
        }

        public static void SalvaSuFile(string NomePezzo, string Posizione, string NuovaPosizione, string _NomeFile, string AzioneFatta, ref bool PartitaAvviata, string NomeGiocatore1, string NomeGiocatore2)
        {
            StreamWriter sw = new StreamWriter(_NomeFile, true); //Imposto append a true
            string MossaFatta = Posizione;
            MossaFatta += "," + NuovaPosizione;
            MossaFatta += "," + NomePezzo;
            MossaFatta += "," + AzioneFatta;

            sw.WriteLine(MossaFatta);

            sw.Close();

            if(!PartitaAvviata)
            {
                //Scrivo la nuovaPartita
                PartitaAvviata = true;
                int NumeroParitta = TrovaNumeroPartita();
                StreamWriter io = new StreamWriter("PartiteFatte.txt", true);
                
                io.WriteLine("Partita" + NumeroParitta + "," + NomeGiocatore1 + "," + NomeGiocatore2);
                io.Close();
            }
        }

        public static void SalvaVincitoreSuFile(int numeroPartita, string vincitore)
        {
            string filePath = "PartiteFatte.txt";
            if (!File.Exists(filePath))
                return;

            string[] righe = File.ReadAllLines(filePath);
            string prefisso = "Partita" + numeroPartita + ",";

            for (int i = 0; i < righe.Length; i++)
            {
                if (righe[i].StartsWith(prefisso))
                {
                    righe[i] = righe[i] + "," + vincitore;
                    break;
                }
            }

            File.WriteAllLines(filePath, righe);
        }

        public static void CaricaFile(string _NomeFile, Form form, ref bool Turno, ref string NomeGiocatore1, ref string NomeGiocatore2)
        {
            string RigaLetta = "";
            int NumeroRighe = 0;
            StreamReader sr = new StreamReader(_NomeFile);

            while (!sr.EndOfStream) 
            {
                //Trovo le informazioni dalla riga appena letta
                RigaLetta = sr.ReadLine();
                if (RigaLetta != "")
                {
                    //Incremento il numero di righe che mi sarà utile per capire a chi tocca (Bianco o Nero)
                    NumeroRighe++;

                    TrovaInformazioniDaRigaLetta(RigaLetta, out string _Posizione, out string _NuovaPosizione, out string _TipoPezzo, out string AzioneFatta);

                    //Trovo informazioni necessarie per spostare i pezzi
                    TrovaPosizioniInArray(_Posizione, out int RigaArray, out int ColonnaArray);
                    TrovaPosizioniInArray(_NuovaPosizione, out int NuovaRigaArray, out int NuovaColonnaArray);
                    ScomponiPosizione(_Posizione, out char Colonna, out int Riga);
                    ScomponiPosizione(_NuovaPosizione, out char NuovaColonna, out int NuovaRiga);

                    //Trovo il colore
                    bool _ColorePezzo = ScacchieraColoriPezzi[RigaArray, ColonnaArray];

                    //Trovo i Pannelli e relative PictureBox
                    Panel PannelloAttuale = (Panel)form.Controls["Casella" + _Posizione];
                    Panel PannelloDestinazione = (Panel)form.Controls["Casella" + _NuovaPosizione];
                    PictureBox PictureBoxDaMuovere = (PictureBox)PannelloAttuale.Controls[0];

                    //Sposto il pezzo da codice
                    SpostaPezzoDaCodice(RigaArray, ColonnaArray, NuovaRigaArray, NuovaColonnaArray, _ColorePezzo);

                    //Prima di aggiungere il pezzo alla nuova posizione devo controllare se un pezzo è stato mangiato ed in caso rimuoverlo
                    if (PannelloDestinazione.Controls.Count > 0)
                    {
                        //Allora c'è un pezzo che ho mangiato
                        //Lo rimuovo, e lo faccio tramite indice 
                        PannelloDestinazione.Controls.RemoveAt(0);
                    }


                    // Controllo se il pedone è arrivato all'ultima riga
                    //In caso faccio la promozione
                    if (_TipoPezzo == "Pedone" &&
                       (NuovaRiga == 1 || NuovaRiga == 8))
                    {
                        //Cambio il nome del pezzo da pendone a quello che ha scelto
                        Scacchiera[NuovaRigaArray, NuovaColonnaArray, 1] = AzioneFatta;

                        //Devo cambiare anche la PictureBox
                        TrasformaPictureBox(PictureBoxDaMuovere, _ColorePezzo, AzioneFatta);
                    }

                    //Controllo se nel mentre si è spostata una Torre
                    if (_TipoPezzo == "Torre")
                    {
                        if (_ColorePezzo)
                        {
                            if (_Posizione == "A1")
                                TorreBiancaSinistraMossa = true;
                            else if (_Posizione == "H1")
                                TorreBiancaDestraMossa = true;
                        }
                        else
                        {
                            if (_Posizione == "A8")
                                TorreNeraSinistraMossa = true;
                            else if (_Posizione == "H8")
                                TorreNeraDestraMossa = true;
                        }
                    }

                    //Se è stato mosso un re cambio la sua posizione sul Program
                    if (_TipoPezzo == "Re")
                    {
                        //Controllo se questa mossa del re è in realà un'arrocco
                        if (AzioneFatta != "Mossa" && AzioneFatta.Length == 2)
                        {
                            //Allora è un'arrocco e AzioneFatta contiene la posizione della Torre interessata
                            string PosizioneArrivoTorreInteressata = TrovaPosizioniTorriPerArrocco(AzioneFatta);

                            //Trovo le informazioni necessarie per spostare la torre
                            TrovaPosizioniInArray(AzioneFatta, out int RigaArrayTorre, out int ColonnaArrayTorre);
                            TrovaPosizioniInArray(PosizioneArrivoTorreInteressata, out int NuovaRigaArrayTorre, out int NuovaColonnaArrayTorre);
                            ScomponiPosizione(AzioneFatta, out char ColonnaPartenzaTorre, out int RigaPartenzaTorre);
                            ScomponiPosizione(PosizioneArrivoTorreInteressata, out char ColonnaArrivoTorre, out int RigaArrivoTorre);
                            bool ColoreTorre = ScacchieraColoriPezzi[RigaArrayTorre, ColonnaArrayTorre];

                            //Sposto la torre
                            Program.SpostaPezzoDaCodice(RigaArrayTorre, ColonnaArrayTorre, NuovaRigaArrayTorre, NuovaColonnaArrayTorre, ColoreTorre);

                            //Trovo le informazioni per sostare la PictureBox della Torre
                            Panel PannelloSottoLaTorre = (Panel)form.Controls["Casella" + ColonnaPartenzaTorre.ToString() + RigaPartenzaTorre.ToString()];
                            Panel PannelloDestinazioneTorre = (Panel)form.Controls["Casella" + ColonnaArrivoTorre.ToString() + RigaArrivoTorre.ToString()];
                            PictureBox PictureBoxTorre = (PictureBox)PannelloSottoLaTorre.Controls[0];

                            //Sposto la PictureBox della Torre
                            SpostaPictureBox(PictureBoxTorre, PannelloDestinazioneTorre);
                        }
                        if (_ColorePezzo)
                            ReBiancoMosso = true;
                        else
                            ReNeroMosso = true;

                        if (_ColorePezzo)
                        {
                            PosizioneReBianco = _NuovaPosizione;
                        }
                        else
                        {
                            PosizioneReNero = _NuovaPosizione;
                        }
                    }

                    ControlloSeReMinacciato(form);


                    //SpostaPictureBox
                    SpostaPictureBox(PictureBoxDaMuovere, PannelloDestinazione);
                }
            }
            if (NumeroRighe % 2 == 0)
                Turno = true;
            else
                Turno = false;
            sr.Close();

            //Trovo i nomi dei giocatori
            StreamReader streamReader = new StreamReader("PartiteFatte.txt");

            _NomeFile = _NomeFile.Replace(Application.StartupPath, "");
            _NomeFile = _NomeFile.Substring(1, 8);

            while (!streamReader.EndOfStream)
            {
                string RigaPartitaLetta;
                string NomePartita;
                string[] Parti = new string[3];
                int NumeroParte = 0;
                RigaPartitaLetta = streamReader.ReadLine();

                NomePartita = RigaPartitaLetta;
                NomePartita = NomePartita.Substring(0, 8);

                if (NomePartita == _NomeFile)
                {
                    foreach (string Parte in RigaPartitaLetta.Split(','))
                    {
                        Parti[NumeroParte] = Parte;
                        NumeroParte++;
                    }
                    NomeGiocatore1 = Parti[1];
                    NomeGiocatore2 = Parti[2];

                    break;
                }
            }
            streamReader.Close();
        }

        private static void TrovaInformazioniDaRigaLetta(string rigaLetta, out string posizione, out string nuovaPosizione, out string tipoPezzo, out string azioneFatta)
        {
            string[] Parti = new string[4];
            int NumeroParte = 0;
            foreach (string Parte in rigaLetta.Split(','))
            {
                Parti[NumeroParte] = Parte;
                NumeroParte++;
            }
            posizione = Parti[0];
            nuovaPosizione = Parti[1];
            tipoPezzo = Parti[2];
            azioneFatta = Parti[3];
        }

        static public void TrovaPosizioniInArray(string Par_Posizione, out int Riga, out int Colonna)
        {
            Riga = Convert.ToInt32(Par_Posizione.Substring(1, 1)) - 1;
            Colonna = Convert.ToChar(Par_Posizione.Substring(0, 1)) - 65;
        }

        public static string RicomponiPosizione(int rigaArray, int colonnaArray)
        {
            string Posizione = "";
            Posizione += Convert.ToChar(colonnaArray + 65);
            Posizione += rigaArray + 1;
            return Posizione;
        }
        public static void PopolaScacchieraPezzi()
        {
            //Riempo l'array di stringhe con scritto vuota
            //Così posso facilmete riconoscerle
            for(int i = 0;i<8;i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Scacchiera[i, j, 1] = null;
                }
            }

            //Creo le 2 file di pedoni

            for (int i = 1; i < 8; i = i + 5)
            {
                for (int j = 0; j < 8; j++)
                {
                    Scacchiera[i, j, 1] = "Pedone";
                }
            }


            //Creo le 4 Torri
            for (int i = 0; i < 10; i = i + 7)
            {
                for (int j = 0; j < 8; j = j + 7)
                {
                    Scacchiera[i, j, 1] = "Torre";
                }
            }

            //Creo i 4 Cavalli
            for (int i = 0; i < 10; i = i + 7)
            {
                for (int j = 1; j < 7; j = j + 5)
                {
                    Scacchiera[i, j, 1] = "Cavallo";
                }
            }

            //Creo i 4 Alfieri
            for (int i = 0; i < 10; i = i + 7)
            {
                for (int j = 2; j < 7; j = j + 3)
                {
                    Scacchiera[i, j, 1] = "Alfiere";
                }
            }

            //Creo Re e Regina
            for (int i = 0; i < 10; i = i + 7)
            {
                Scacchiera[i, 4, 1] = "Re";
                Scacchiera[i, 3, 1] = "Regina";
            }

        }
        public static void PopolaScacchieraPosizioni()
        {
            //Dichiaro variabili utili per popolare la matrice
            char LetteraColonna = 'A';
            int NumeroRiga = 1, AppoggioChar;
            //Popolo la scacchiera di posizioni
            // i = riga
            // j = colonna
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Scacchiera[i, j, 0] = LetteraColonna.ToString() + NumeroRiga;
                    AppoggioChar = Convert.ToInt32(LetteraColonna);
                    AppoggioChar++;
                    LetteraColonna = Convert.ToChar(AppoggioChar);
                }
                NumeroRiga++;
                LetteraColonna = 'A';
            }
        }
        public static void PopolaScacchieraColori()
        {
            //Popolo la scacchiera di colori
            //Bianco = true
            //Nero = false
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    ScacchieraColoriPezzi[i, j] = false;
                }
            }

            for (int j = 0; j < 8; j++)
            {
                ScacchieraColoriPezzi[0, j] = true;
                ScacchieraColoriPezzi[1, j] = true;
            }
            //Il resto è già false
        }
        public static bool MossaPossibile(string tipoPezzo, string posizione, string nuovaPosizione)
        {
            //Trovo il colore del pezzo dalla posizione dov'era
            bool Colore;
            TrovaPosizioniInArray(posizione, out int RigaArray, out int ColonnaArray);
            Colore = ScacchieraColoriPezzi[RigaArray, ColonnaArray];

            //Controllo se mangio un pezzo e se si controllo se è dello stesso colore
            TrovaPosizioniInArray(nuovaPosizione, out RigaArray, out ColonnaArray);
            if (Scacchiera[RigaArray, ColonnaArray, 1] != null && Colore == ScacchieraColoriPezzi[RigaArray, ColonnaArray])
                return false;

            //Controllo se il pezzo è "inchiodato"
            //Lo è quando non si può spostare dato che farlo minaccerebbe il RE
            if(PezzoInchiodato(posizione, nuovaPosizione, tipoPezzo, Colore))
                return false;
            switch (tipoPezzo)
            {
                case "Pedone":
                    if (MossaDelPedonePossibile(posizione, nuovaPosizione))
                        return true;
                    else
                        return false;
                case "Cavallo":
                    if (MossaDelCavalloPossibile(posizione, nuovaPosizione))
                        return true;
                    else
                        return false;
                case "Alfiere":
                    if (MossaDellAlfierePossibile(posizione, nuovaPosizione))
                        return true;
                    else
                        return false;
                case "Torre":
                    if (MossaDellaTorrePossibile(posizione, nuovaPosizione))
                    {
                        if(Colore)
                        {
                            if (posizione == "A1")
                                TorreBiancaSinistraMossa = true;
                            else if (posizione == "H1")
                                TorreBiancaDestraMossa = true;
                        }
                        else
                        {
                            if (posizione == "A8")
                                TorreNeraSinistraMossa = true;
                            else if (posizione == "H8")
                                TorreNeraDestraMossa = true;
                        }
                        return true;
                    }
                    else
                        return false;
                case "Regina":
                    if (MossaDellAlfierePossibile(posizione, nuovaPosizione) || MossaDellaTorrePossibile(posizione, nuovaPosizione))
                        return true;
                    else
                        return false;
                case "Re":
                    if (MossaDelRePossibile(posizione, nuovaPosizione))
                        return true;
                    else
                        return false;
                case "Pegaso":
                    if (MossaDelPegasoPossibile(posizione, nuovaPosizione))
                        return true;
                    else
                        return false;
                case "Soldato":
                    if (MossaDelSoldatoPossibile(posizione, nuovaPosizione))
                        return true;
                    else
                        return false;
                default:
                    return false;
            }
        }

        public static void SpostaPictureBox(PictureBox PictureBoxDaMuovere, Panel PannelloDoveInserireLaPictureBox)
        {
            PictureBoxDaMuovere.Parent.Controls.Remove(PictureBoxDaMuovere);
            PannelloDoveInserireLaPictureBox.Controls.Add(PictureBoxDaMuovere);
            PictureBoxDaMuovere.BringToFront();
            PictureBoxDaMuovere.Location = new Point(0, 0);
        }

        public static void SpostaPezzoDaCodice(int RigaArrayPartenza, int ColonnaArrayPartenza, int RigaArrayDestinazione, int ColonnaArrayDestinazione, bool ColorePezzoDaMuovere)
        {
            //Sposto la stringa che contiene il nome del pezzo mosso
            Program.Scacchiera[RigaArrayDestinazione, ColonnaArrayDestinazione, 1] = Program.Scacchiera[RigaArrayPartenza, ColonnaArrayPartenza, 1];
            Program.Scacchiera[RigaArrayPartenza, ColonnaArrayPartenza, 1] = null;

            //Cambio il colore nella scacchiera dei colori
            Program.ScacchieraColoriPezzi[RigaArrayDestinazione, ColonnaArrayDestinazione] = ColorePezzoDaMuovere;
            Program.ScacchieraColoriPezzi[RigaArrayPartenza, ColonnaArrayPartenza] = false;
        }

        private static bool PezzoInchiodato(string posizione, string nuovaPosizione, string TipoPezzoDaControllare, bool ColorePezzoDaMuovere)
        {
            string PezzoMangiato = null;
            bool ColorePezzoMangiato;
            bool NonPossibile;
            TrovaPosizioniInArray(posizione, out int RigaArray, out int ColonnaArray);
            TrovaPosizioniInArray(nuovaPosizione, out int NuovaRigaArray, out int NuovaColonnaArray);
            if(Scacchiera[NuovaRigaArray,NuovaColonnaArray,1] != null)
            {
                PezzoMangiato = Scacchiera[NuovaRigaArray, NuovaColonnaArray, 1];
            }
            //Sposto "per finta"
            Scacchiera[NuovaRigaArray, NuovaColonnaArray, 1] = Program.Scacchiera[RigaArray, ColonnaArray, 1];
            Scacchiera[RigaArray, ColonnaArray, 1] = null;

            //Cambio il colore nella scacchiera dei colori
            ColorePezzoMangiato = ScacchieraColoriPezzi[NuovaRigaArray, NuovaColonnaArray];
            ScacchieraColoriPezzi[RigaArray, ColonnaArray] = false;
            ScacchieraColoriPezzi[NuovaRigaArray, NuovaColonnaArray] = ColorePezzoDaMuovere;

            //Se il pezzo che muovo è il re devo cambiare la sua poszine, che è quella che verrà controllata
            if(TipoPezzoDaControllare == "Re")
            {
                if (ColorePezzoDaMuovere)
                {
                    PosizioneReBianco = nuovaPosizione;
                }
                else
                {
                    PosizioneReNero = nuovaPosizione;
                }
            }

            if(ColorePezzoDaMuovere)
            {
                if (PosizioneMinacciata(PosizioneReBianco, true, out string PosizioneCheMinaccia, out Traiettorie Traiettoria))
                    NonPossibile = true;
                else
                    NonPossibile = false;
            }
            else
            {
                if (PosizioneMinacciata(PosizioneReNero, false, out string PosizioneCheMinaccia, out Traiettorie Traiettoria))
                    NonPossibile = true;
                else
                    NonPossibile = false;
            }
            //Sia che il pezzo sia inchiodato o meno torno alla scacchiera di partenza
            Scacchiera[NuovaRigaArray, NuovaColonnaArray, 1] = PezzoMangiato;
            Scacchiera[RigaArray, ColonnaArray, 1] = TipoPezzoDaControllare;

            //Cambio il colore nella scacchiera dei colori
            ScacchieraColoriPezzi[RigaArray, ColonnaArray] = ColorePezzoDaMuovere;
            ScacchieraColoriPezzi[NuovaRigaArray, NuovaColonnaArray] = ColorePezzoMangiato;

            //Resetto anche la posizione del Re
            if (TipoPezzoDaControllare == "Re")
            {
                if (ColorePezzoDaMuovere)
                {
                    PosizioneReBianco = posizione;
                }
                else
                {
                    PosizioneReNero = posizione;
                }
            }

            if (NonPossibile)
                return true;
            else
                return false;

        }

        public static bool ScaccoMatto(bool ColoreDaControllare)
        {
            string PosizioneCheMinaccia;
            string PosizioneReInteressato;
            //Devo capire se il re è in scacco matto
            if (ColoreDaControllare)
                PosizioneReInteressato = PosizioneReBianco;
            else
                PosizioneReInteressato = PosizioneReNero;

            if (PosizioneMinacciata(PosizioneReInteressato, ColoreDaControllare, out PosizioneCheMinaccia, out Traiettorie TraiettoriaMincciata))
            {
                //Trova informazioni
                TrovaPosizioniInArray(PosizioneReInteressato, out int RigaRe, out int ColonnaRe);
                //Se il re è minacciato controllo se è possibile muoversi in una casella intorno a lui
                for (int i = RigaRe + 1; i >= RigaRe - 1; i--)
                {
                    for (int j = ColonnaRe - 1; j <= ColonnaRe + 1; j++)
                    {
                        if (i <= 7 && j <= 7 && i >= 0 && j >= 0)
                        {
                            string PosizioneDinamica = RicomponiPosizione(i, j);
                            if (MossaPossibile("Re", PosizioneReInteressato, PosizioneDinamica))
                                return false;
                        }
                    }
                }

                //Se dopo aver controllato tutte le caselle intorno NON trova
                //nessuna mossa possibile passo al controllo della posizione che minaccia il Re
                //Se questa è minacciata a sua volta il re si può salvare

                if (PosizioneMinacciata(PosizioneCheMinaccia, !ColoreDaControllare, out string PosizioneSalvatoreDelRe, out Traiettorie Traiettoria))
                {
                    TrovaPosizioniInArray(PosizioneSalvatoreDelRe, out int RigaSalvatore, out int ColonnaSalvatore);
                    string TipoPezzo = Scacchiera[RigaSalvatore, ColonnaSalvatore, 1];

                    if (MossaPossibile(TipoPezzo, PosizioneSalvatoreDelRe, PosizioneCheMinaccia))
                        return false;
                }

                int SommaRiga = 0;
                int SommaColonna = 0;

                switch (TraiettoriaMincciata)
                {
                    case Traiettorie.Alto:
                        SommaRiga = 1;
                        break;
                    case Traiettorie.AltoDestra:
                        SommaRiga = 1;
                        SommaColonna = 1;
                        break;
                    case Traiettorie.Destra:
                        SommaColonna = 1;
                        break;
                    case Traiettorie.BassoDestra:
                        SommaColonna = 1;
                        SommaRiga = -1;
                        break;
                    case Traiettorie.Basso:
                        SommaRiga = -1;
                        break;
                    case Traiettorie.BassoSinistra:
                        SommaRiga = -1;
                        SommaColonna = -1;
                        break;
                    case Traiettorie.Sinistra:
                        SommaColonna = -1;
                        break;
                    case Traiettorie.AltoSinistra:
                        SommaColonna = -1;
                        SommaRiga = 1;
                        break;
                }

                //Controllo se c'è un pezzo che può mettersi in mezzo tra il re e chi lo minaccia
                //Se c'è allora non è scacco matto
                while (RigaRe + SommaRiga <= 7 && ColonnaRe + SommaColonna <= 7 &&
                       RigaRe + SommaRiga >= 0 && ColonnaRe + SommaColonna >= 0 &&
                       Scacchiera[RigaRe + SommaRiga, ColonnaRe + SommaColonna, 1] == null)
                {
                    RigaRe += SommaRiga;
                    ColonnaRe += SommaColonna;
                    string PosizioneDinamica = RicomponiPosizione(RigaRe, ColonnaRe);
                    if (IntercettatoreTrovato(PosizioneDinamica, ColoreDaControllare, out string PosizioneIntercettatore))
                    {
                        //Questo significa che qualche pezzo potrebbe immetersi nella traiettoria del re salvandolo
                        return false;
                    }
                }

                return true;
            }
            else
                return false;
        }

        private static bool IntercettatoreTrovato(string PosizioneDaControllare, bool ColoreAlleato, out string PosizioneIntercettatore)
        {
            //Per Torre/Regina (controllo a +)
            //Questa funzione restituisce true se una torre o una regina può intercettare la minaccia
            if (ControlloIntercettatoreAPiu(PosizioneDaControllare, ColoreAlleato, out PosizioneIntercettatore))
                return true;

            //Per Alfiere/Regina/Pedone (Controllo a X))
            //Questa funzione restituisce true se la posizione è intercettabile diagonalmente
            if (ContrlloIntercettatoreAPer(PosizioneDaControllare, ColoreAlleato, out PosizioneIntercettatore))
                return true;

            //Per cavallo (Controllo a L)
            //Questa funzione restituisce true se un cavallo può intercettare la minaccia
            if (ControlloIntercettatoreAElle(PosizioneDaControllare, ColoreAlleato, out PosizioneIntercettatore))
                return true;

            return false; //Se ha passato tutti i controlli non c'è nessun intercettatore
        }

        private static bool ControlloIntercettatoreAElle(string PosizioneDaControllare, bool ColoreAlleato, out string PosizioneIntercettatore)
        {
            TrovaPosizioniInArray(PosizioneDaControllare, out int RigaCavallo, out int ColonnaCavallo);
            for (int i = RigaCavallo + 2; i >= RigaCavallo - 2; i--)
            {
                for (int j = ColonnaCavallo - 2; j <= ColonnaCavallo + 2; j++)
                {
                    //Se gli indici "i" e "j" indicano una posizione presente nella matrice 8x8
                    if (i <= 7 && j <= 7 && i >= 0 && j >= 0)
                    {
                        string PuntatorePoszioneDinamico = Scacchiera[i, j, 0]; //Qui errore
                        if (Scacchiera[i, j, 1] == "Cavallo" && 
                            ScacchieraColoriPezzi[i, j] == ColoreAlleato &&
                            MossaPossibile("Cavallo", PuntatorePoszioneDinamico, PosizioneDaControllare))
                        {
                            PosizioneIntercettatore = Scacchiera[i, j, 0];
                            return true;
                        }
                    }
                }
            }
            PosizioneIntercettatore = "";
            return false;
        }

        private static bool ContrlloIntercettatoreAPer(string PosizioneDaControllare, bool ColoreAlleato, out string PosizioneIntercettatore)
        {
            TrovaPosizioniInArray(PosizioneDaControllare, out int RigaArray, out int ColonnaArray);

            Traiettorie traiettoria = Traiettorie.Alto;
            int NumeroCombinazioniSomme = 0;
            int RigaArrayOriginale = RigaArray;
            int ColonnaArrayOriginale = ColonnaArray;
            bool PrimoContorlloDaFare;
            do
            {
                //Controllo tutte e 4 le righe intorno al Re
                CambioCombinazioniSomme("Alfiere", ref NumeroCombinazioniSomme, ref traiettoria, out int SommaRigaArray, out int SommaColonnaArray);

                PrimoContorlloDaFare = true;

                while (RigaArray + SommaRigaArray <= 7 && ColonnaArray + SommaColonnaArray <= 7 &&
                       RigaArray + SommaRigaArray >= 0 && ColonnaArray + SommaColonnaArray >= 0)
                {
                    RigaArray += SommaRigaArray;
                    ColonnaArray += SommaColonnaArray;
                    if (PrimoContorlloDaFare)
                    {
                        if ((Scacchiera[RigaArray, ColonnaArray, 1] == "Pedone" ||
                            Scacchiera[RigaArray, ColonnaArray, 1] == "Re" ||
                            Scacchiera[RigaArray, ColonnaArray, 1] == "Alfiere" ||
                            Scacchiera[RigaArray, ColonnaArray, 1] == "Regina") &&
                            ScacchieraColoriPezzi[RigaArray, ColonnaArray] == ColoreAlleato)
                        {
                            //Se ho rilevato un pedone devo far attenzione al suo colore, perchè un pedone nero non potrà mai mangiare un pezzo al di sopra  di lui
                            //o alla sua stessa riga
                            if (Scacchiera[RigaArray, ColonnaArray, 1] == "Pedone")
                            {
                                if (ScacchieraColoriPezzi[RigaArray, ColonnaArray] == false)
                                {
                                    //So che è un pedone nero che può quindi andare solo verso il basso
                                    if (RigaArray <= RigaArrayOriginale)
                                        break;
                                    else
                                    {
                                        PosizioneIntercettatore = Scacchiera[RigaArray, ColonnaArray, 0];
                                        if(MossaPossibile("Pedone", PosizioneIntercettatore, PosizioneDaControllare))
                                            return true;
                                    }

                                }
                                else if (ScacchieraColoriPezzi[RigaArray, ColonnaArray] == true)
                                {
                                    //So che è un pedone bianco che può quindi andare solo verso l'alto                            
                                    if (RigaArray >= RigaArrayOriginale)
                                        break;
                                    else
                                    {
                                        PosizioneIntercettatore = Scacchiera[RigaArray, ColonnaArray, 0];
                                        if (MossaPossibile("Pedone", PosizioneIntercettatore, PosizioneDaControllare))
                                            return true;
                                    }
                                }
                            }
                            else
                            {
                                PosizioneIntercettatore = Scacchiera[RigaArray, ColonnaArray, 0];
                                if(!PezzoInchiodato(PosizioneIntercettatore, PosizioneDaControllare, Scacchiera[RigaArray, ColonnaArray, 1], ColoreAlleato))
                                    return true;
                            }
                        }
                        else if (Scacchiera[RigaArray, ColonnaArray, 1] != null)
                        {
                            //Passo al prossimo ramo del controllo a + perchè c'è un pezzo di mezzo
                            break;
                        }
                        PrimoContorlloDaFare = false;
                    }
                    else
                    {
                        if ((Scacchiera[RigaArray, ColonnaArray, 1] == "Alfiere" ||
                             Scacchiera[RigaArray, ColonnaArray, 1] == "Regina") &&
                             ScacchieraColoriPezzi[RigaArray, ColonnaArray] == ColoreAlleato)
                        {
                            PosizioneIntercettatore = Scacchiera[RigaArray, ColonnaArray, 0];
                            if (!PezzoInchiodato(PosizioneIntercettatore, PosizioneDaControllare, Scacchiera[RigaArray, ColonnaArray, 1], ColoreAlleato))
                                return true;
                        }
                        else if (Scacchiera[RigaArray, ColonnaArray, 1] != null)
                        {
                            //Passo al prossimo ramo del controllo a + perchè c'è un pezzo di mezzo
                            break;
                        }
                    }
                }

                //Passo al prossimo ramo
                RigaArray = RigaArrayOriginale;
                ColonnaArray = ColonnaArrayOriginale;

            } while (NumeroCombinazioniSomme != 0);
            PosizioneIntercettatore = "";
            return false;
        }
        private static bool ControlloIntercettatoreAPiu(string PosizioneDaControllare, bool ColoreAlleato, out string PosizioneIntercettatore)
        {
            TrovaPosizioniInArray(PosizioneDaControllare, out int RigaArray, out int ColonnaArray);

            Traiettorie traiettoria = Traiettorie.Alto;

            int NumeroCombinazioniSomme = 0;
            int Temp1 = RigaArray;
            int Temp2 = ColonnaArray;
            bool PrimoContorlloDaFare;
            do
            {
                //Controllo tutte e 4 le righe intorno al Re
                CambioCombinazioniSomme("Torre", ref NumeroCombinazioniSomme, ref traiettoria, out int SommaRigaArray, out int SommaColonnaArray);

                PrimoContorlloDaFare = true;

                while (RigaArray + SommaRigaArray <= 7 && ColonnaArray + SommaColonnaArray <= 7 &&
                       RigaArray + SommaRigaArray >= 0 && ColonnaArray + SommaColonnaArray >= 0)
                {
                    RigaArray += SommaRigaArray;
                    ColonnaArray += SommaColonnaArray;

                    if (PrimoContorlloDaFare)
                    {
                        if ((Scacchiera[RigaArray, ColonnaArray, 1] == "Re" ||
                            Scacchiera[RigaArray, ColonnaArray, 1] == "Torre" ||
                            Scacchiera[RigaArray, ColonnaArray, 1] == "Regina") &&
                            ScacchieraColoriPezzi[RigaArray, ColonnaArray] == ColoreAlleato)
                        {
                            //Devo controllare se il pezzo può spostarsi o se è inchiodato
                            PosizioneIntercettatore = Scacchiera[RigaArray, ColonnaArray, 0];
                            if (!PezzoInchiodato(PosizioneIntercettatore, PosizioneDaControllare, Scacchiera[RigaArray, ColonnaArray, 1], ColoreAlleato))
                                return true;
                        }
                        else if (Scacchiera[RigaArray, ColonnaArray, 1] != null)
                        {
                            //Passo al prossimo ramo del controllo a + perchè c'è un pezzo di mezzo
                            break;
                        }
                        PrimoContorlloDaFare = false;
                    }
                    else
                    {

                        if (Scacchiera[RigaArray, ColonnaArray, 1] == "Torre" ||
                             Scacchiera[RigaArray, ColonnaArray, 1] == "Regina")
                        {
                            if (ScacchieraColoriPezzi[RigaArray, ColonnaArray] == ColoreAlleato)
                            {
                                PosizioneIntercettatore = Scacchiera[RigaArray, ColonnaArray, 0];
                                if (!PezzoInchiodato(PosizioneIntercettatore, PosizioneDaControllare, Scacchiera[RigaArray, ColonnaArray, 1], ColoreAlleato))
                                    return true;
                            }
                        }
                        else if (Scacchiera[RigaArray, ColonnaArray, 1] != null)
                        {
                            //Passo al prossimo ramo del controllo a + perchè c'è un pezzo di mezzo
                            break;
                        }
                    }
                }

                //Passo al prossimo ramo del +

                //Ri-imposto i valori iniziali di Riga e Colonna
                RigaArray = Temp1;
                ColonnaArray = Temp2;

            } while (NumeroCombinazioniSomme != 0);
            PosizioneIntercettatore = "";

            return false;
        }
        public static void Promozione(PictureBox PictureBoxDaMuovere, int NuovaRigaArray, int NuovaColonnaArray, int Riga, bool ColorePezzoDaMuovere, out string AzioneFatta)
        {
            string PezzoDaDivenatre = "";
            AzioneFatta = "";
            if (Riga == 8 && ColorePezzoDaMuovere)
            {
                //É un pedone bianco che ha raggiunto la riga finale
                FrmPromozione frmPromozione = new FrmPromozione(true);
                frmPromozione.ShowDialog();
                PezzoDaDivenatre = frmPromozione.PezzoDaDivenatre;
            }
            else if (Riga == 1 && !ColorePezzoDaMuovere)
            {
                //É un pedone nero che ha raggiunto la riga finale
                FrmPromozione frmPromozione = new FrmPromozione(false);
                frmPromozione.ShowDialog();
                PezzoDaDivenatre = frmPromozione.PezzoDaDivenatre;
            }
            AzioneFatta = PezzoDaDivenatre;
            TrasformaPictureBox(PictureBoxDaMuovere, ColorePezzoDaMuovere, PezzoDaDivenatre);
            //Inserisco il pezzo in Memoria
            Scacchiera[NuovaRigaArray, NuovaColonnaArray, 1] = PezzoDaDivenatre;
        }
        private static void TrasformaPictureBox(PictureBox PictureBoxDaMuovere, bool ColorePezzoDaMuovere, string PezzoDaDivenatre)
        {
            switch (PezzoDaDivenatre)
            {
                case "Regina":
                    PictureBoxDaMuovere.Tag = "Regina";
                    if (ColorePezzoDaMuovere)
                    {
                        PictureBoxDaMuovere.Name = "ReginaBianca";
                        PictureBoxDaMuovere.Image = Image.FromFile(Application.StartupPath + "\\ReginaBianca.png");
                    }
                    else
                    {
                        PictureBoxDaMuovere.Name = "ReginaNera";
                        PictureBoxDaMuovere.Image = Image.FromFile(Application.StartupPath + "\\ReginaNera.png");
                    }
                    break;
                case "Torre":
                    PictureBoxDaMuovere.Tag = "Torre";
                    if (ColorePezzoDaMuovere)
                    {
                        PictureBoxDaMuovere.Name = "TorreBianca";
                        PictureBoxDaMuovere.Image = Image.FromFile(Application.StartupPath + "\\TorreBianca.png");
                    }
                    else
                    {
                        PictureBoxDaMuovere.Name = "TorreNera";
                        PictureBoxDaMuovere.Image = Image.FromFile(Application.StartupPath + "\\TorreNera.png");
                    }
                    break;
                case "Cavallo":
                    PictureBoxDaMuovere.Tag = "Cavallo";
                    if (ColorePezzoDaMuovere)
                    {
                        PictureBoxDaMuovere.Name = "CavalloBianco";
                        PictureBoxDaMuovere.Image = Image.FromFile(Application.StartupPath + "\\CavalloBianco.png");
                    }
                    else
                    {
                        PictureBoxDaMuovere.Name = "CavalloNero";
                        PictureBoxDaMuovere.Image = Image.FromFile(Application.StartupPath + "\\CavalloNero.png");
                    }
                    break;
                case "Alfiere":
                    PictureBoxDaMuovere.Tag = "Alfiere";
                    if (ColorePezzoDaMuovere)
                    {
                        PictureBoxDaMuovere.Name = "AlfiereBianco";
                        PictureBoxDaMuovere.Image = Image.FromFile(Application.StartupPath + "\\AlfiereBianco.png");
                    }
                    else
                    {
                        PictureBoxDaMuovere.Name = "AlfiereNero";
                        PictureBoxDaMuovere.Image = Image.FromFile(Application.StartupPath + "\\AlfiereNero.png");
                    }
                    break;
            }
        }
        public static void ControlloSeReMinacciato(Form form)
        {
            string PosizioneCheMinaccia;
            if (PosizioneMinacciata(PosizioneReNero, false, out PosizioneCheMinaccia, out Traiettorie TraiettoriaMinacciata))
            {
                ScomponiPosizione(Program.PosizioneReNero, out char ColonnaRe, out int RigaRe);
                Panel pnl = (Panel)form.Controls["Casella" + ColonnaRe.ToString() + RigaRe.ToString()];
                PictureBox pb = (PictureBox)pnl.Controls["ReNero"];
                if (pb != null)
                {

                    pb.Image = Image.FromFile(Application.StartupPath + "\\ReNeroMinacciato.gif");
                }

            }
            else
            {
                ScomponiPosizione(PosizioneReNero, out char ColonnaRe, out int RigaRe);
                Panel pnl = (Panel)form.Controls["Casella" + ColonnaRe.ToString() + RigaRe.ToString()];
                PictureBox pb = (PictureBox)pnl.Controls["ReNero"];

                if (pb != null)
                {
                    pb.Image = Image.FromFile(Application.StartupPath + "\\ReNero.png");

                }


            }
            if (PosizioneMinacciata(PosizioneReBianco, true, out PosizioneCheMinaccia, out Traiettorie Traiettoria))
            {

                ScomponiPosizione(PosizioneReBianco, out char ColonnaRe, out int RigaRe);
                Panel pnl = (Panel)form.Controls["Casella" + ColonnaRe.ToString() + RigaRe.ToString()];
                PictureBox pb = (PictureBox)pnl.Controls["ReBianco"];
                if (pb != null)
                {
                    pb.Image = Image.FromFile(Application.StartupPath + "\\ReBiancoMinacciato.gif");
                }

            }
            else
            {
                ScomponiPosizione(PosizioneReBianco, out char ColonnaRe, out int RigaRe);
                Panel pnl = (Panel)form.Controls["Casella" + ColonnaRe.ToString() + RigaRe.ToString()];
                PictureBox pb = (PictureBox)pnl.Controls["ReBianco"];
                if (pb != null)
                {
                    pb.Image = Image.FromFile(Application.StartupPath + "\\ReBianco.png");

                }

            }
        }
        private static bool MossaDelPedonePossibile(string PosizionePedone, string NuovaPosizionePedone)
        {
            //Trovo il colore del pezzo dalla posizione dov'era
            bool ColorePedone;
            TrovaPosizioniInArray(PosizionePedone, out int RigaArray, out int ColonnaArray);
            ColorePedone = ScacchieraColoriPezzi[RigaArray, ColonnaArray];

            //Se il pedone è binco si può muovere solo in sù 
            //Se il pedone è nero si uò muovere solo in giù
            if (ColorePedone)
            {
                if (MossaDelPeoneBiancoPossibile(PosizionePedone, NuovaPosizionePedone))
                    return true;
            }
            else if (MossaDelPeoneNeroPossibile(PosizionePedone, NuovaPosizionePedone))
                return true;

            //Qualsiasi altro caso è false
            return false;
        }
        private static bool MossaDelPeoneNeroPossibile(string PosizionePedoneNero, string NuovaPosizionePedoneNero)
        {
            //Mossa del pedone nero
            //Il pedone nero di muove verso il basso invece che verso l'alto
            char Colonna, NuovaColonna;
            int Riga, NuovaRiga;

            ScomponiPosizione(PosizionePedoneNero, out Colonna, out Riga);
            ScomponiPosizione(NuovaPosizionePedoneNero, out NuovaColonna, out NuovaRiga);
            if (Colonna == NuovaColonna)
            {
                //Controllo se passo attraverso a qualche altro pezzo
                Program.TrovaPosizioniInArray(PosizionePedoneNero, out int RigaArray, out int ColonnaArray);
                if (RigaArray - 1 >= 0)
                {
                    if (Scacchiera[RigaArray - 1, ColonnaArray, 1] != null)
                        return false;
                }
                else
                    return false;

                if (Riga == 7)
                {
                    if (RigaArray - 2 >= 0)
                        if (NuovaRiga == Riga - 2)
                            if (Scacchiera[RigaArray - 2, ColonnaArray, 1] != null)
                                return false;
                            else
                                return true;
                        else if (NuovaRiga == Riga - 1)
                            return true;
                        else
                            return false;
                    else
                        return false;
                }
                else
                {
                    if (NuovaRiga == Riga - 1)
                        return true;
                    else
                        return false;
                }
            }
            else //Questo però solo se c'è un pezzo da mangiare
            {
                //Controllo se c'è un pezzo da mangiare
                Program.TrovaPosizioniInArray(NuovaPosizionePedoneNero, out int RigaArray, out int ColonnaArray);
                if (Scacchiera[RigaArray, ColonnaArray, 1] == null)
                    return false;

                if (NuovaColonna == Colonna + 1 || NuovaColonna == Colonna - 1)
                {
                    if (NuovaRiga == Riga - 1)
                        return true;
                    else
                        return false;
                }
                else
                    return false;
            }
        }
        private static bool MossaDelPeoneBiancoPossibile(string PosizionePedoneBianco, string NuovaPosizionePedoneBianco)
        {
            //Mossa del pedone bianco
            char Colonna, NuovaColonna;
            int Riga, NuovaRiga;

            ScomponiPosizione(PosizionePedoneBianco, out Colonna, out Riga);
            ScomponiPosizione(NuovaPosizionePedoneBianco, out NuovaColonna, out NuovaRiga);
            if (Colonna == NuovaColonna)
            {
                //Controllo se passo attraverso a quache altro pezzo
                TrovaPosizioniInArray(PosizionePedoneBianco, out int RigaArray, out int ColonnaArray);
                if (RigaArray + 1 <= 7)
                {
                    if (Scacchiera[RigaArray + 1, ColonnaArray, 1] != null)
                        return false;
                }                    
                else
                    return false;

                if (Riga == 2)
                {
                    if (RigaArray + 2 <= 7)
                        if (NuovaRiga == Riga + 2)
                            if (Scacchiera[RigaArray + 2, ColonnaArray, 1] != null)
                                return false;
                            else
                                return true;
                        else if (NuovaRiga == Riga + 1)
                            return true;
                        else
                            return false;
                    else
                        return false;
                }
                else
                {
                    if (NuovaRiga == Riga + 1)
                        return true;
                    else
                        return false;
                }
            }
            else //Questo però solo se c'è un pezzo da mangiare
            {
                //Controllo se c'è un pezzo da mangiare
                TrovaPosizioniInArray(NuovaPosizionePedoneBianco, out int RigaArray, out int ColonnaArray);
                if (Scacchiera[RigaArray, ColonnaArray, 1] == null)
                    return false;

                if (NuovaColonna == Colonna + 1 || NuovaColonna == Colonna - 1)
                {
                    if (NuovaRiga == Riga + 1)
                        return true;
                    else
                        return false;
                }
                else
                    return false;
            }
        }
        public static void ScomponiPosizione(string Posizione, out char Colonna, out int Riga)
        {
            Riga = Convert.ToInt32(Posizione.Substring(1, 1));
            Colonna = Convert.ToChar((Posizione.ToUpper()).Substring(0, 1));
        }
        private static bool MossaDellAlfierePossibile(string PosizioneAlfiere, string NuovaPosizioneAlfiere)
        {
            char Colonna, NuovaColonna;
            int Riga, NuovaRiga;
            int SommaPerRiga, SommaPerColonna;

            ScomponiPosizione(PosizioneAlfiere, out Colonna, out Riga);
            ScomponiPosizione(NuovaPosizioneAlfiere, out NuovaColonna, out NuovaRiga);

            if (Colonna == NuovaColonna || Riga == NuovaRiga)
                return false;
            else
            {
                if (Colonna > NuovaColonna)
                    SommaPerColonna = -1;
                else
                    SommaPerColonna = 1;

                if (Riga > NuovaRiga)
                    SommaPerRiga = -1;
                else
                    SommaPerRiga = 1;

                while (DentroLaScacchiera(Colonna + Convert.ToString(Riga), false))
                {
                    Riga += SommaPerRiga;
                    int ColonnaNumeri = Convert.ToInt32(Colonna);
                    ColonnaNumeri += SommaPerColonna;
                    Colonna = Convert.ToChar(ColonnaNumeri);

                    if (Colonna + Convert.ToString(Riga) == NuovaPosizioneAlfiere)
                        return true;

                    TrovaPosizioniInArray(Colonna + Convert.ToString(Riga), out int RigaArray, out int ColonnaArray);
                    if (RigaArray >= 0 && RigaArray < Scacchiera.GetLength(0) && ColonnaArray >= 0 && ColonnaArray < Scacchiera.GetLength(1))
                    {
                        if (Scacchiera[RigaArray, ColonnaArray, 1] != null)
                            return false;
                    }
                }
                return false;
            }
        }
        private static bool MossaDelCavalloPossibile(string PosizioneCavallo, string NuovaPosizioneCavallo)
        {
            //Mossa del cavallo
            char Colonna, NuovaColonna;
            int Riga, NuovaRiga;

            ScomponiPosizione(PosizioneCavallo, out Colonna, out Riga);
            ScomponiPosizione(NuovaPosizioneCavallo, out NuovaColonna, out NuovaRiga);

            if (NuovaRiga == Riga + 1 || NuovaRiga == Riga - 1)
            {
                if (NuovaColonna == Colonna + 2 || NuovaColonna == Colonna - 2)
                    return true;
                else
                    return false;
            }
            else if (NuovaRiga == Riga + 2 || NuovaRiga == Riga - 2)
            {
                if (NuovaColonna == Colonna + 1 || NuovaColonna == Colonna - 1)
                    return true;
                else
                    return false;
            }
            else
                return false;
        }
        private static bool MossaDellaTorrePossibile(string PosizioneTorre, string NuovaPosizioneTorre)
        {
            //Mossa della torre
            char Colonna, NuovaColonna;
            int Riga, NuovaRiga;
            int SommaPerRiga = 0, SommaPerColonna = 0;

            ScomponiPosizione(PosizioneTorre, out Colonna, out Riga);
            ScomponiPosizione(NuovaPosizioneTorre, out NuovaColonna, out NuovaRiga);


            if (Colonna != NuovaColonna && Riga != NuovaRiga)
            {
                return false;
            }
            else
            {
                //Controllo se passo attraverso a quache altro pezzo
                //Capisco in quale direzione è andata la torre
                if (Colonna == NuovaColonna)
                {
                    if (Riga > NuovaRiga)
                        SommaPerRiga = -1;
                    else
                        SommaPerRiga = 1;
                }
                else
                {
                    if (Colonna > NuovaColonna)
                        SommaPerColonna = -1;
                    else
                        SommaPerColonna = 1;
                }

                Program.TrovaPosizioniInArray(PosizioneTorre, out int RigaArray, out int ColonnaArray);
                Program.TrovaPosizioniInArray(NuovaPosizioneTorre, out int NuovaRigaArray, out int NuovaColonnaArray);

                while (RigaArray != NuovaRigaArray || ColonnaArray != NuovaColonnaArray)
                {
                    RigaArray += SommaPerRiga;
                    ColonnaArray += SommaPerColonna;
                    if (Scacchiera[RigaArray, ColonnaArray, 1] != null && (RigaArray != NuovaRigaArray || ColonnaArray != NuovaColonnaArray))
                        return false;
                }
                return true;

            }
        }
        private static bool MossaDelRePossibile(string PosizioneRe, string NuovaPosizioneRe)
        {
            //Mossa del Re
            char Colonna, NuovaColonna;
            int Riga, NuovaRiga;
            bool ColoreRe;

            //Trovo il colore del Re
            TrovaPosizioniInArray(PosizioneRe, out int RigaArray, out int ColonnaArray);
            ColoreRe = ScacchieraColoriPezzi[RigaArray, ColonnaArray];

            ScomponiPosizione(PosizioneRe, out Colonna, out Riga);
            ScomponiPosizione(NuovaPosizioneRe, out NuovaColonna, out NuovaRiga);

            //Il re non si può mai spostare in una casella minacciata da un'altro pezzo (del colore opposto)
            if (PosizioneMinacciata(NuovaPosizioneRe, ColoreRe, out string PosizioneCheMinaccia, out Traiettorie Traiettoria))
                return false;

            if (NuovaColonna <= Colonna + 1 && NuovaColonna >= Colonna - 1 && NuovaRiga <= Riga + 1 && NuovaRiga >= Riga - 1)
                return true;
            else if(ArroccoPossibile(PosizioneRe, NuovaPosizioneRe, out string p))
            {
               return true;
            }
            else
               return false;
        }
        public static bool ArroccoPossibile(string PosizioneRe, string NuovaPosizioneRe, out string PosizioneTorreInteressata)
        {
            //Trovo il colore del Re
            TrovaPosizioniInArray(PosizioneRe, out int RigaArray, out int ColonnaArray);
            bool ColoreRe = ScacchieraColoriPezzi[RigaArray, ColonnaArray];
            PosizioneTorreInteressata = "";
            //Prima selezione:
            //Colore del Re
            if (ColoreRe &&
               !ReBiancoMosso)
            {
                if (NuovaPosizioneRe == "G1" && !TorreBiancaDestraMossa)
                {
                    if (Scacchiera[0, 5, 1] == null &&
                        Scacchiera[0, 6, 1] == null)
                    {
                        PosizioneTorreInteressata = "H1";
                        return true;
                    }
                        
                    else
                        return false;
                }
                else if (NuovaPosizioneRe == "C1" && !TorreBiancaSinistraMossa)
                {
                    if (Scacchiera[0, 1, 1] == null &&
                        Scacchiera[0, 2, 1] == null &&
                        Scacchiera[0, 3, 1] == null)
                    {
                        PosizioneTorreInteressata = "A1";
                        return true;
                    }
                    else
                        return false;
                }
                else
                    return false;
            }
            else if(!ColoreRe && !ReNeroMosso)
            {
                if (NuovaPosizioneRe == "G8" && !TorreNeraDestraMossa)
                {
                    if (Scacchiera[7, 5, 1] == null &&
                        Scacchiera[7, 6, 1] == null)
                    {
                        PosizioneTorreInteressata = "H8";
                        return true;
                    }                        
                    else
                        return false;
                }
                else if (NuovaPosizioneRe == "C8" && !TorreNeraSinistraMossa)
                {
                    if (Scacchiera[7, 1, 1] == null &&
                        Scacchiera[7, 2, 1] == null &&
                        Scacchiera[7, 3, 1] == null )
                    {
                        PosizioneTorreInteressata = "A8";
                        return true;
                    }
                    else
                        return false;
                }
                else
                    return false;
            }
            else
                return false;
        }
        public static string TrovaPosizioniTorriPerArrocco(string posizionePartenzaTorreInteressata)
        {
            string posizioneArrivoTorreInteressata;
            switch (posizionePartenzaTorreInteressata)
            {
                case "A1":
                    posizioneArrivoTorreInteressata = "D1";
                    break;
                case "H1":
                    posizioneArrivoTorreInteressata = "F1";
                    break;
                case "A8":
                    posizioneArrivoTorreInteressata = "D8";
                    break;
                case "H8":
                    posizioneArrivoTorreInteressata = "F8";
                    break;
                default:
                    posizioneArrivoTorreInteressata = "";
                    break;
            }
            return posizioneArrivoTorreInteressata;
        }
        public static bool PosizioneMinacciata(string Posizione, bool ColoreDaProteggere, out string PosizioneCheMinaccia, out Traiettorie Traiettoria)
        {
            Traiettoria = Traiettorie.Alto;

            //Per Torre/Regina (controllo a +)
            //Questa funzione restituisce true se la posizione è minaccita frontalmete o di alto
            if (ControlloAPiu(Posizione, ColoreDaProteggere, out PosizioneCheMinaccia, out Traiettoria))
                return true;

            //Per Alfiere/Regina/Pedone (Controllo a X))
            //Questa funzione restituisce true se la posizione è minacciata diagonalmente 
            if (ContrlloAPer(Posizione, ColoreDaProteggere, out PosizioneCheMinaccia, out Traiettoria))
                return true;

            //Per cavallo (Controllo a L)
            //Questa funzione restituisce true se un cavallo di diverso colore minaccia la questa posizione
            if (ControlloAElle(Posizione, ColoreDaProteggere, out PosizioneCheMinaccia))
                return true;

            return false; //Se ha passato tutti i controlli la posizione è sicura
        }
        private static bool ControlloAElle(string PosizioneDaControllare, bool colorePezzoDaMuovere, out string PosizioneCheMinaccia)
        {
            TrovaPosizioniInArray(PosizioneDaControllare, out int RigaCavallo, out int ColonnaCavallo);
            for (int i = RigaCavallo + 2; i >= RigaCavallo - 2; i--)
            {
                for (int j = ColonnaCavallo - 2; j <= ColonnaCavallo + 2; j++)
                {
                    //Se gli indici "i" e "j" indicano una posizione presente nella matrice 8x8
                    if (i <= 7 && j <= 7 && i >= 0 && j >= 0)
                    {
                        string PuntatorePoszioneDinamico = Scacchiera[i, j, 0];
                        if (MossaDelCavalloPossibile(PuntatorePoszioneDinamico, PosizioneDaControllare) &&
                            ScacchieraColoriPezzi[i, j] != colorePezzoDaMuovere &&
                            (Scacchiera[i, j, 1] == "Cavallo" || Scacchiera[i, j, 1] == "Pegaso"))
                        {
                            PosizioneCheMinaccia = RicomponiPosizione(i, j);
                            return true;
                        }
                    }
                }
            }
            PosizioneCheMinaccia = "";
            return false;
        }
        private static bool ControlloAPiu(string PosizioneDaControllare, bool ColoreAlleato, out string PosizioneCheMinaccia, out Traiettorie traiettoria)
        {
            TrovaPosizioniInArray(PosizioneDaControllare, out int RigaArray, out int ColonnaArray);

            traiettoria = Traiettorie.Alto;
            int NumeroCombinazioniSomme = 0;
            int Temp1 = RigaArray;
            int Temp2 = ColonnaArray;
            bool PrimoContorlloDaFare;
            do
            {
                //Controllo tutte e 4 le righe intorno al Re
                CambioCombinazioniSomme("Torre", ref NumeroCombinazioniSomme, ref traiettoria, out int SommaRigaArray, out int SommaColonnaArray);

                PrimoContorlloDaFare = true;

                while (RigaArray + SommaRigaArray <= 7 && ColonnaArray + SommaColonnaArray <= 7 &&
                       RigaArray + SommaRigaArray >= 0 && ColonnaArray + SommaColonnaArray >= 0)
                {
                    RigaArray += SommaRigaArray;
                    ColonnaArray += SommaColonnaArray;

                    if (PrimoContorlloDaFare)
                    {
                        if ((Scacchiera[RigaArray, ColonnaArray, 1] == "Re"      ||
                            Scacchiera[RigaArray, ColonnaArray, 1] == "Torre"    ||
                            Scacchiera[RigaArray, ColonnaArray, 1] == "Regina"   ||
                            Scacchiera[RigaArray, ColonnaArray, 1] == "Soldato") &&
                            ScacchieraColoriPezzi[RigaArray, ColonnaArray] != ColoreAlleato)
                        {
                            PosizioneCheMinaccia = RicomponiPosizione(RigaArray, ColonnaArray);
                            return true;
                        }
                        //Controllo se è stato rilevato il re
                        else if(Scacchiera[RigaArray, ColonnaArray, 1] == "Re" && ScacchieraColoriPezzi[RigaArray, ColonnaArray] == ColoreAlleato)
                        {

                        }
                        else if (Scacchiera[RigaArray, ColonnaArray, 1] != null)
                        {
                            //C'è un pezzo davanti al re ma che non lo mianccia, i pezzi su questo ramo non possono catturare il re 
                            //Il re è proteto da quest'ultimo pezzo
                            break;
                        }
                        PrimoContorlloDaFare = false;
                    }
                    else
                    {

                        if (Scacchiera[RigaArray, ColonnaArray, 1] == "Torre" ||
                             Scacchiera[RigaArray, ColonnaArray, 1] == "Regina")
                        {
                            if (ScacchieraColoriPezzi[RigaArray, ColonnaArray] != ColoreAlleato)
                            {
                                PosizioneCheMinaccia = RicomponiPosizione(RigaArray, ColonnaArray);
                                return true;
                            }
                            else
                                //C'è una torre o una regina ma sono dello stesso colore del re, lo proteggono
                                break;
                        }
                        else if (Scacchiera[RigaArray, ColonnaArray, 1] != null)
                        {
                            //C'è un pezzo davanti al re ma che non lo mianccia, gli altri pezzi non possono catturare il Re 
                            //Il Re è proteto da quest'ultimo pezzo
                            //Passo quindi al prossimo ramo del +
                            break;
                        }
                    }
                    
                }

                //Passo al prossimo ramo del +
                RigaArray = Temp1;
                ColonnaArray = Temp2;

            } while (NumeroCombinazioniSomme != 0);
            PosizioneCheMinaccia = "";
            return false;
        }



        private static bool ContrlloAPer(string PosizioneDaControllare, bool ColoreAlleato, out string PosizioneCheMinaccia, out Traiettorie traiettoria)
        {
            TrovaPosizioniInArray(PosizioneDaControllare, out int RigaArray, out int ColonnaArray);

            traiettoria = Traiettorie.Alto;
            int NumeroCombinazioniSomme = 0;
            int RigaArrayOriginale = RigaArray;
            int ColonnaArrayOriginale = ColonnaArray;
            bool PrimoContorlloDaFare;
            do
            {
                //Controllo tutte e 4 le righe intorno al Re
                CambioCombinazioniSomme("Alfiere", ref NumeroCombinazioniSomme,ref traiettoria, out int SommaRigaArray, out int SommaColonnaArray);

                PrimoContorlloDaFare = true;

                while (RigaArray + SommaRigaArray <= 7 && ColonnaArray + SommaColonnaArray <= 7 && 
                       RigaArray + SommaRigaArray >= 0 && ColonnaArray + SommaColonnaArray >= 0)
                {
                    RigaArray += SommaRigaArray;
                    ColonnaArray += SommaColonnaArray;
                    if (PrimoContorlloDaFare)
                    {
                        if ((Scacchiera[RigaArray, ColonnaArray, 1] == "Pedone" ||
                            Scacchiera[RigaArray, ColonnaArray, 1] == "Re"      ||
                            Scacchiera[RigaArray, ColonnaArray, 1] == "Alfiere" ||
                            Scacchiera[RigaArray, ColonnaArray, 1] == "Regina"  ||
                            Scacchiera[RigaArray, ColonnaArray, 1] == "Soldato") &&
                            ScacchieraColoriPezzi[RigaArray, ColonnaArray] != ColoreAlleato)
                        {
                            //Se ho rilevato un pedone devo far attenzione al suo colore, perchè un pedone nero non potrà mai mangiare un pezzo al di sopra  di lui
                            //o alla sua stessa riga
                            if (Scacchiera[RigaArray, ColonnaArray, 1] == "Pedone")
                            {
                                if (ScacchieraColoriPezzi[RigaArray, ColonnaArray] == false)
                                {
                                    //So che è un pedone nero che può quindi andare solo verso il basso
                                    if (RigaArray <= RigaArrayOriginale)
                                        break;
                                    else
                                    {
                                        PosizioneCheMinaccia = RicomponiPosizione(RigaArray, ColonnaArray);
                                        return true;
                                    }
                                        
                                }
                                else if (ScacchieraColoriPezzi[RigaArray, ColonnaArray] == true)
                                {
                                    //So che è un pedone bianco che può quindi andare solo verso l'alto                            
                                    if (RigaArray >= RigaArrayOriginale)
                                        break;
                                    else
                                    {
                                        PosizioneCheMinaccia = RicomponiPosizione(RigaArray, ColonnaArray);
                                        return true;
                                    }
                                }
                            }
                            else
                            {
                                PosizioneCheMinaccia = RicomponiPosizione(RigaArray, ColonnaArray);
                                return true;
                            }
                        }
                        //Controllo se è stato rilevato il re
                        else if (Scacchiera[RigaArray, ColonnaArray, 1] == "Re" && ScacchieraColoriPezzi[RigaArray, ColonnaArray] == ColoreAlleato)
                        {

                        }
                        else if (Scacchiera[RigaArray, ColonnaArray, 1] != null)
                        {
                            //C'è un pezzo davanti al re ma che non lo mianccia, i pezzi su questo ramo non possono catturare il Re 
                            //Il Re è proteto da quest'ultimo pezzo
                            break;
                        }
                        PrimoContorlloDaFare = false;
                    }
                    else
                    {
                        if ((Scacchiera[RigaArray, ColonnaArray, 1] == "Alfiere" ||
                             Scacchiera[RigaArray, ColonnaArray, 1] == "Regina") &&
                             ScacchieraColoriPezzi[RigaArray, ColonnaArray] != ColoreAlleato)
                        {
                            PosizioneCheMinaccia = RicomponiPosizione(RigaArray, ColonnaArray);
                            return true;
                        }
                        else if (Scacchiera[RigaArray, ColonnaArray, 1] != null)
                        {
                            //C'è un pezzo davanti al re ma che non lo mianccia, gli altri pezzi non possono catturare il Re 
                            //Il re è proteto da quest'ultimo pezzo
                            //Passo quindi al prossimo ramo del +
                            break;
                        }
                    }
                }

                //Passo al prossimo ramo
                RigaArray = RigaArrayOriginale;
                ColonnaArray = ColonnaArrayOriginale;

            } while (NumeroCombinazioniSomme != 0);
            PosizioneCheMinaccia = "";
            return false;
        }
        private static void CambioCombinazioniSomme(string ChiLoUsa, ref int numeroCombinazioniSomme, ref Traiettorie traiettoria, out int sommaRigaArray, out int sommaColonnaArray)
        {
            sommaRigaArray = 0;
            sommaColonnaArray = 0;
            switch (ChiLoUsa)
            {
                case "Torre":
                    switch (numeroCombinazioniSomme)
                    {
                        case 0:
                            sommaRigaArray = 1;
                            traiettoria = Traiettorie.Alto;
                            break;
                        case 1:
                            sommaColonnaArray = 1;
                            traiettoria = Traiettorie.Destra;
                            break;
                        case 2:
                            sommaRigaArray = -1;
                            traiettoria = Traiettorie.Basso;
                            break;
                        case 3:
                            sommaColonnaArray = -1;
                            numeroCombinazioniSomme = -1;
                            traiettoria = Traiettorie.Sinistra;
                            break;
                    }
                    break;

                case "Alfiere":
                    switch (numeroCombinazioniSomme)
                    {
                        case 0:
                            sommaRigaArray = 1;
                            sommaColonnaArray = 1;
                            traiettoria = Traiettorie.AltoDestra;
                            break;
                        case 1:
                            sommaRigaArray = -1;
                            sommaColonnaArray = 1;
                            traiettoria = Traiettorie.BassoDestra;
                            break;
                        case 2:
                            sommaRigaArray = -1;
                            sommaColonnaArray = -1;
                            traiettoria = Traiettorie.BassoSinistra;
                            break;
                        case 3:
                            sommaRigaArray = 1;
                            sommaColonnaArray = -1;
                            numeroCombinazioniSomme = -1;
                            traiettoria = Traiettorie.AltoSinistra;
                            break;
                    }
                    break;
            }
            numeroCombinazioniSomme++;
        }
        private static bool DentroLaScacchiera(string Posizione, bool ControlloPerMatrice)
        {
            TrovaPosizioniInArray(Posizione, out int RigaArray, out int ColonnaArray);
            if (ControlloPerMatrice)
            {
                if (RigaArray <= 7 && ColonnaArray <= 7 && RigaArray >= 0 && ColonnaArray >= 0)
                    return true;
                else
                    return false;
            }
            else
            {
                char Colonna;
                int Riga;
                ScomponiPosizione(Posizione, out Colonna, out Riga);
                if (Riga >= 1 && Riga <= 8 && Colonna >= 65 && Colonna <= 72)
                    return true;
                else
                    return false;
            }
        }

        public static bool MossaDelPegasoPossibile(string posizione, string nuovaPosizione)
        {
            TrovaPosizioniInArray(posizione, out int RigaArray, out int ColonnaArray);
            TrovaPosizioniInArray(nuovaPosizione, out int NuovaRigaArray, out int NuovaColonnaArray);
            int diffRiga = Math.Abs(NuovaRigaArray - RigaArray);
            int diffCol = Math.Abs(NuovaColonnaArray - ColonnaArray);
            if ((diffRiga == 2 && diffCol == 1) || (diffRiga == 1 && diffCol == 2))
                return true;
            return false;
        }

        public static bool MossaDelSoldatoPossibile(string posizione, string nuovaPosizione)
        {
            TrovaPosizioniInArray(posizione, out int RigaArray, out int ColonnaArray);
            TrovaPosizioniInArray(nuovaPosizione, out int NuovaRigaArray, out int NuovaColonnaArray);
            int diffRiga = Math.Abs(NuovaRigaArray - RigaArray);
            int diffCol = Math.Abs(NuovaColonnaArray - ColonnaArray);
            if (diffRiga <= 1 && diffCol <= 1 && (diffRiga + diffCol) > 0)
                return true;
            return false;
        }

    }
}
