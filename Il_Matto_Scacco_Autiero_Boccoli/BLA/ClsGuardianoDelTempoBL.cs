using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsGuardianoDelTempoBL 
    {
        #region Metodi
        private static bool MossaDelGuardianoDelTempoPossibile(ClsGuardianoDeltempoDL GuardianoDelTempoDaMuovere, ClsCasellaDL Posizione, ClsCasellaDL NuovaPosizione, ClsScacchieraDL Scacchiera)
        {
            int Colonna = Posizione.Colonna;
            int NuovaColonna = NuovaPosizione.Colonna;
            int Riga = Posizione.Riga;
            int NuovaRiga = NuovaPosizione.Riga;

            if (NuovaColonna <= Colonna + 1 && NuovaColonna >= Colonna - 1 && NuovaRiga <= Riga + 1 && NuovaRiga >= Riga - 1)

                return true;
            else
                return false;

        }
        #endregion
    }
}
