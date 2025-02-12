using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsReBL
    {
        #region Metodi
        private static bool MossaDelRePossibile(string PosizioneRe, string NuovaPosizioneRe)
        {
            //Mossa del Re
            char Colonna, NuovaColonna;
            int Riga, NuovaRiga;
            bool ColoreRe;

            //Trovo il colore del Re
            Program.TrovaPosizioniInArray(PosizioneRe, out int RigaArray, out int ColonnaArray);
            ColoreRe = ScacchieraColoriPezzi[RigaArray, ColonnaArray];

            Program.ScomponiPosizione(PosizioneRe, out Colonna, out Riga);
            Program.ScomponiPosizione(NuovaPosizioneRe, out NuovaColonna, out NuovaRiga);

            //Il re non si può mai spostare in una casella minacciata da un'altro pezzo (del colore opposto)
            //if (PosizioneMinacciata(NuovaPosizioneRe, ColoreRe, out string PosizioneCheMinaccia, out Traiettorie Traiettoria))
                return false;

            if (NuovaColonna <= Colonna + 1 && NuovaColonna >= Colonna - 1 && NuovaRiga <= Riga + 1 && NuovaRiga >= Riga - 1)
                return true;
            //else if (ArroccoPossibile(PosizioneRe, NuovaPosizioneRe, out string p))
            //{
            //    return true;
            //}
            else
                return false;
        }
        #endregion
    }
}
