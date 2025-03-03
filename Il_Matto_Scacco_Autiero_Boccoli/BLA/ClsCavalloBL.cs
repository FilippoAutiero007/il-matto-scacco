using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsCavalloBL 
    {
        #region Metodi
        private static bool MossaDelCavalloPossibile(ClsCavalloDL CavalloDaMuovere, ClsCasellaDL Posizione, ClsCasellaDL NuovaPosizione, ClsScacchieraDL Scacchiera)
        {
            int Colonna = Posizione.Colonna;
            int NuovaColonna = NuovaPosizione.Colonna;
            int Riga = Posizione.Riga;
            int NuovaRiga = NuovaPosizione.Riga;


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
        #endregion
    }
}
