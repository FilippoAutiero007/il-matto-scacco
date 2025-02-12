using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsReginaBL
    {
        #region Metodi
        private static bool MossaDellAlfierePossibile(string PosizioneAlfiere, string NuovaPosizioneAlfiere)
        {
            char Colonna, NuovaColonna;
            int Riga, NuovaRiga;
            int SommaPerRiga, SommaPerColonna;

            Program.ScomponiPosizione(PosizioneAlfiere, out Colonna, out Riga);
            Program.ScomponiPosizione(NuovaPosizioneAlfiere, out NuovaColonna, out NuovaRiga);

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

                while (Program.DentroLaScacchiera(Colonna + Convert.ToString(Riga), false))
                {
                    Riga += SommaPerRiga;
                    int ColonnaNumeri = Convert.ToInt32(Colonna);
                    ColonnaNumeri += SommaPerColonna;
                    Colonna = Convert.ToChar(ColonnaNumeri);

                    if (Colonna + Convert.ToString(Riga) == NuovaPosizioneAlfiere)
                        return true;

                    Program.TrovaPosizioniInArray(Colonna + Convert.ToString(Riga), out int RigaArray, out int ColonnaArray);
                    if (RigaArray >= 0 && RigaArray < Scacchiera.GetLength(0) && ColonnaArray >= 0 &&
 ColonnaArray < Scacchiera.GetLength(1))
                    {
                        if (Scacchiera[RigaArray, ColonnaArray, 1] != null)
                            return false;
                    }
                }
                return false;
            }
        }
        private static bool MossaDellaTorrePossibile(string PosizioneTorre, string NuovaPosizioneTorre)
        {
            //Mossa della torre
            char Colonna, NuovaColonna;
            int Riga, NuovaRiga;
            int SommaPerRiga = 0, SommaPerColonna = 0;

            Program.ScomponiPosizione(PosizioneTorre, out Colonna, out Riga);
            Program.ScomponiPosizione(NuovaPosizioneTorre, out NuovaColonna, out NuovaRiga);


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
        #endregion
    }
}
