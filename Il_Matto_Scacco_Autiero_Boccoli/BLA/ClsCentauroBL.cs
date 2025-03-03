using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsCentauroBL
    {
        #region Metodi
        private static bool MossaDellaCentauroPossibile (ClsCentauroDL CentauroDaMuovere, ClsCasellaDL Posizione, ClsCasellaDL NuovaPosizione, ClsScacchieraDL Scacchiera)
        {
            int Riga = Posizione.Riga;
            int NuovaRiga = NuovaPosizione.Riga;
            int Colonna = Posizione.Colonna;
            int NuovaColonna = NuovaPosizione.Colonna;

            if (Colonna != NuovaColonna && Riga != NuovaRiga)
                return false;

            Program.eTraiettoria _traiettoria = Program.TrovaTraiettoria(Posizione.Posizione, NuovaPosizione.Posizione);


            if (_traiettoria == Program.eTraiettoria.Alto)
            {
                if (NuovaRiga > Riga && (NuovaRiga - Riga) <= 3)
                    return true;
                else
                    return false;
            }
            else
                return false;
        }
        #endregion
    }
}
