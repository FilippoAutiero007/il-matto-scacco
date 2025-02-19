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

        public static bool DentroLaScacchiera(string Posizione, bool ControlloPerMatrice)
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

        internal static ClsCasellaDL TrovaCasellaDaNome(string NomeCasella, ClsScacchieraDL Scacchiera)
        {
            TrovaPosizioniInArray(NomeCasella, out int Riga, out int Colonna);
            return Scacchiera.Scacchiera[Riga, Colonna];
        }
    }
}
