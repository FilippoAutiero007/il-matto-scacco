using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsPegasoBL
    {
        #region Metodi
        private static bool MossaDelCavalloPossibile(ClsCavalloDL PegasoDaMuovere, ClsCasellaDL Posizione, ClsCasellaDL NuovaPosizione, ClsScacchieraDL Scacchiera)
        {
            int Colonna = Posizione.Colonna;
            int NuovaColonna = NuovaPosizione.Colonna;
            int Riga = Posizione.Riga;
            int NuovaRiga = NuovaPosizione.Riga;


            //mossa normale del cavallo 
            if ((NuovaRiga == Riga + 1 || NuovaRiga == Riga - 1) && (NuovaColonna == Colonna + 2 || NuovaColonna == Colonna - 2))
                return true;

            if ((NuovaRiga == Riga + 2 || NuovaRiga == Riga - 2) && (NuovaColonna == Colonna + 1 || NuovaColonna == Colonna - 1))
                return true;

            //mossa duplicata due "L" consecutive
            if ((NuovaRiga == Riga + 2 || NuovaRiga == Riga - 2) && (NuovaColonna == Colonna + 4 || NuovaColonna == Colonna - 4))
                return true;

            if ((NuovaRiga == Riga + 4 || NuovaRiga == Riga - 4) && (NuovaColonna == Colonna + 2 || NuovaColonna == Colonna - 2))
                return true;

            return false;
        }
    
        #endregion
    }
}
