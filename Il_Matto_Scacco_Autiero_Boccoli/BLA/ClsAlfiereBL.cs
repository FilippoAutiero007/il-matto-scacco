using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsAlfiereBL
    {
        #region Metodi
        public static bool MossaDellAlfierePossibile(ClsPedoneDL AlfiereDaMuovere, ClsCasellaDL Posizione, ClsCasellaDL NuovaPosizione, ClsScacchieraDL Scacchiera)
        {
            int Colonna = Posizione.Colonna;
            int NuovaColonna = NuovaPosizione.Colonna;
            int Riga = Posizione.Riga;
            int NuovaRiga = NuovaPosizione.Riga;


            if (Colonna == NuovaColonna || Riga == NuovaRiga)
                return false;
            else
            {
                if (Colonna > NuovaColonna)
                   Program.e SommaPerColonna = -1;
                else
                    SommaPerColonna = 1;

                if (Riga > NuovaRiga)
                    SommaPerRiga = -1;
                else
                    SommaPerRiga = 1;

                while (Program.DentroLaScacchiera(Colonna + Convert.ToString(Riga), false))
                {
                    Riga += SommaPerRiga;
                   

                    if (Colonna + Convert.ToString(Riga) == NuovaPosizioneAlfiere)
                        return true;

                    Program.TrovaPosizioniInArray(Colonna + Convert.ToString(Riga), out int RigaArray, out int ColonnaArray);
                    if (RigaArray >= 0 && RigaArray < Scacchiera.GetLength(0) && ColonnaArray >= 0 && ColonnaArray < Scacchiera.GetLength(1))
                    {
                        if (Scacchiera[RigaArray, ColonnaArray, 1] != null)
                            return false;
                    }
                }
                return false;
            }
        }

        #endregion
    }
}
