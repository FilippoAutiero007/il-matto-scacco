using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class Program
    {
        /// <summary>
        /// Punto di ingresso principale dell'applicazione.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmMenu());
        }

        //Strutture dati
        public enum eColore
        {
            Bianco,
            Nero
        }

        public enum eTraiettoria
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

        public enum eTipoCasella
        {
            Normale,
            Ghiacciata,
            Trappola,
            Portale,
            Protetta,
            Fango,
            Burrone,
            Oscura,
            Muro
        }
        //Metodi del program
        internal static void RestituisciCombinazioniTraiettoria(eTraiettoria Traiettoria, out int SommaRiga, out int SommaColonna)
        {
            SommaRiga = 0;
            SommaColonna = 0;

            switch (Traiettoria)
            {
                case eTraiettoria.Alto:
                    SommaRiga = 1;
                    break;
                case eTraiettoria.AltoDestra:
                    SommaRiga = 1;
                    SommaColonna = 1;
                    break;
                case eTraiettoria.Destra:
                    SommaColonna = 1;
                    break;
                case eTraiettoria.BassoDestra:
                    SommaColonna = 1;
                    SommaRiga = -1;
                    break;
                case eTraiettoria.Basso:
                    SommaRiga = -1;
                    break;
                case eTraiettoria.BassoSinistra:
                    SommaRiga = -1;
                    SommaColonna = -1;
                    break;
                case eTraiettoria.Sinistra:
                    SommaColonna = -1;
                    break;
                case eTraiettoria.AltoSinistra:
                    SommaColonna = -1;
                    SommaRiga = 1;
                    break;
            }
        }

        static public void ScomponiPosizione(string Posizione, out char Colonna, out int Riga)
        {
            Riga = Convert.ToInt32(Posizione.Substring(1, 1));
            Colonna = Convert.ToChar((Posizione.ToUpper()).Substring(0, 1));
        }
        static public void TrovaPosizioniInArray(string Par_Posizione, out int Riga, out int Colonna)
        {
            Riga = Convert.ToInt32(Par_Posizione.Substring(1, 1)) - 1;
            Colonna = Convert.ToChar(Par_Posizione.Substring(0, 1)) - 65;
        }

        internal static void EseguiMossa(ClsCasellaDL PosizioneDiPartenza, ClsCasellaDL PosizioneDiArrivo, ClsGiocatoreDL Giocatore, ClsScacchieraDL Scacchiera)
        {

        }

        internal static List<ClsCasellaDL> RestituisciPercorso(ClsCasellaDL CasellaPatenza, ClsCasellaDL CasellaArrivo, ClsScacchieraDL Scacchiera)
        {
            List<ClsCasellaDL> Path = new List<ClsCasellaDL>();
            int RigaDestinazione = CasellaArrivo.Riga;
            int ColonnaDestinazione = CasellaArrivo.Colonna;
            int RigaPuntatrice = CasellaPatenza.Riga;
            int ColonnaPuntatrice = CasellaPatenza.Colonna;
            ClsCasellaDL CasellaNelPath = null;

            eTraiettoria TraiettoriaPercorso = TrovaTraiettoria(CasellaPatenza.Posizione, CasellaArrivo.Posizione);
            RestituisciCombinazioniTraiettoria(TraiettoriaPercorso, out int SommaRiga, out int SommaColonna);
            do
            {
                RigaPuntatrice += SommaRiga;
                ColonnaPuntatrice += SommaColonna;
                CasellaNelPath = Scacchiera.Scacchiera[RigaPuntatrice, ColonnaPuntatrice];
                Path.Add(CasellaNelPath);
            } while (CasellaNelPath != CasellaArrivo);

            return Path; 
        }

        private static eTraiettoria TrovaTraiettoria(string PosizionePartenza, string PosizioneArrivo)
        {
            ScomponiPosizione(PosizionePartenza, out char ColonnaPartenza, out int RigaPartenza);
            ScomponiPosizione(PosizioneArrivo, out char ColonnaArrivo, out int RigaArrivo);

            int Differenza_Colonna;
            int Differenza_Riga;

            Differenza_Colonna = ColonnaPartenza - ColonnaArrivo;
            Differenza_Riga = RigaPartenza - RigaArrivo;

            if(Differenza_Colonna < 0) //Spostamento a Destra
            {
                if (Differenza_Riga > 0)
                    return eTraiettoria.BassoDestra;
                else if (Differenza_Riga == 0)
                    return eTraiettoria.Destra;
                else
                    return eTraiettoria.AltoDestra;
            }
            else if(Differenza_Colonna == 0) //Spostamento Alto o Basso
            {
                if (Differenza_Riga > 0)
                    return eTraiettoria.Basso;
                else
                    return eTraiettoria.Alto;
            }
            else //Spostamento a Sinistra
            {
                if (Differenza_Riga > 0)
                    return eTraiettoria.BassoSinistra;
                else if (Differenza_Riga == 0)
                    return eTraiettoria.Sinistra;
                else
                    return eTraiettoria.AltoSinistra;
            }
        }

        public static bool DentroLaScacchiera(string Posizione, bool ControlloPerMatrice)
        {
            List<ClsCasellaDL> Path = new List<ClsCasellaDL>();
            int RigaDestinazione = CasellaArrivo.Riga;
            int ColonnaDestinazione = CasellaArrivo.Colonna;
            int RigaPuntatrice = CasellaPatenza.Riga;
            int ColonnaPuntatrice = CasellaPatenza.Colonna;
            ClsCasellaDL CasellaNelPath = null;

            eTraiettoria TraiettoriaPercorso = TrovaTraiettoria(CasellaPatenza.Posizione, CasellaArrivo.Posizione);
            RestituisciCombinazioniTraiettoria(TraiettoriaPercorso, out int SommaRiga, out int SommaColonna);
            do
            {
                RigaPuntatrice += SommaRiga;
                ColonnaPuntatrice += SommaColonna;
                CasellaNelPath = Scacchiera.Scacchiera[RigaPuntatrice, ColonnaPuntatrice];
                Path.Add(CasellaNelPath);
            } while (CasellaNelPath != CasellaArrivo);

            return Path;
        }

        public static eTraiettoria TrovaTraiettoria(string PosizionePartenza, string PosizioneArrivo)
        {
            ScomponiPosizione(PosizionePartenza, out char ColonnaPartenza, out int RigaPartenza);
            ScomponiPosizione(PosizioneArrivo, out char ColonnaArrivo, out int RigaArrivo);

            int Differenza_Colonna;
            int Differenza_Riga;

            Differenza_Colonna = ColonnaPartenza - ColonnaArrivo;
            Differenza_Riga = RigaPartenza - RigaArrivo;

            if (Differenza_Colonna < 0) //Spostamento a Destra
            {
                if (Differenza_Riga > 0)
                    return eTraiettoria.BassoDestra;
                else if (Differenza_Riga == 0)
                    return eTraiettoria.Destra;
                else
                    return eTraiettoria.AltoDestra;
            }
            else if (Differenza_Colonna == 0) //Spostamento Alto o Basso
            {
                ScomponiPosizione(Posizione, out char Colonna, out int Riga);

                if (Riga >= 1 && Riga <= 8 && Colonna >= 65 && Colonna <= 72)
                    return true;
                else
                    return eTraiettoria.Alto;
            }
            else //Spostamento a Sinistra
            {
                if (Differenza_Riga > 0)
                    return eTraiettoria.BassoSinistra;
                else if (Differenza_Riga == 0)
                    return eTraiettoria.Sinistra;
                else
                    return eTraiettoria.AltoSinistra;
            }
        }

        public static bool DentroLaScacchiera(string Posizione )
        {
            TrovaPosizioniInArray(Posizione, out int RigaArray, out int ColonnaArray);
            ScomponiPosizione(Posizione, out char Colonna, out int Riga);

            if (Riga >= 1 && Riga <= 8 && Colonna >= 65 && Colonna <= 72)
                return true;
            else
                return false;

        }
        public static bool DentroLaScacchiera(int riga, int colonna)
        {
            if (riga <= 7 && colonna <= 7 && riga >= 0 && colonna >= 0)
                return true;
            else
                return false;
        }
        internal static ClsCasellaDL TrovaCasellaDaNome(string NomeCasella, ClsScacchieraDL Scacchiera)
        {
            TrovaPosizioniInArray(NomeCasella, out int Riga, out int Colonna);
            return Scacchiera.Scacchiera[Riga, Colonna];
        }

        //public static bool MossaPossibile(string tipoPezzo, string posizione, string nuovaPosizione)
        //{
        //    //Trovo il colore del pezzo dalla posizione dov'era
        //    bool Colore;
        //    TrovaPosizioniInArray(posizione, out int RigaArray, out int ColonnaArray);
        //    Colore = ScacchieraColoriPezzi[RigaArray, ColonnaArray];

        //    //Controllo se mangio un pezzo e se si controllo se è dello stesso colore
        //    TrovaPosizioniInArray(nuovaPosizione, out RigaArray, out ColonnaArray);
        //    if (Scacchiera[RigaArray, ColonnaArray, 1] != null && Colore == ScacchieraColoriPezzi[RigaArray, ColonnaArray])
        //        return false;

        //    //Controllo se il pezzo è "inchiodato"
        //    //Lo è quando non si può spostare dato che farlo minaccerebbe il RE
        //    if (PezzoInchiodato(posizione, nuovaPosizione, tipoPezzo, Colore))
        //        return false;
        //    switch (tipoPezzo)
        //    {
        //        case "Pedone":
        //            if (MossaDelPedonePossibile(posizione, nuovaPosizione))
        //                return true;
        //            else
        //                return false;
        //        case "Cavallo":
        //            if (MossaDelCavalloPossibile(posizione, nuovaPosizione))
        //                return true;
        //            else
        //                return false;
        //        case "Alfiere":
        //            if (MossaDellAlfierePossibile(posizione, nuovaPosizione))
        //                return true;
        //            else
        //                return false;
        //        case "Torre":
        //            if (MossaDellaTorrePossibile(posizione, nuovaPosizione))
        //            {
        //                if (Colore)
        //                {
        //                    if (posizione == "A1")
        //                        TorreBiancaSinistraMossa = true;
        //                    else if (posizione == "H1")
        //                        TorreBiancaDestraMossa = true;
        //                }
        //                else
        //                {
        //                    if (posizione == "A8")
        //                        TorreNeraSinistraMossa = true;
        //                    else if (posizione == "H8")
        //                        TorreNeraDestraMossa = true;
        //                }
        //                return true;
        //            }
        //            else
        //                return false;
        //        case "Regina":
        //            if (MossaDellAlfierePossibile(posizione, nuovaPosizione) || MossaDellaTorrePossibile(posizione, nuovaPosizione))
        //                return true;
        //            else
        //                return false;
        //        case "Re":
        //            if (MossaDelRePossibile(posizione, nuovaPosizione))
        //                return true;
        //            else
        //                return false;
        //        default:
        //            return false;
        //    }
        //}
    }
}
