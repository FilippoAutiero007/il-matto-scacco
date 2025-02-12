using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsPedoneBL
    {
        #region Metodi

        private static bool MossaDelPedonePossibile(ClsPedoneDL PedoneDaMuovere, ClsCasellaDL NuovaPosizione, ClsScacchieraDL Scacchiera)
        {
            
            //Se il pedone è binco si può muovere solo in sù 
            //Se il pedone è nero si uò muovere solo in giù
            if (PedoneDaMuovere.Colore == Program.eColore.Bianco)
            {
                if (MossaDelPeoneBiancoPossibile(PedoneDaMuovere, NuovaPosizione, Scacchiera))
                    return true;
            }
            //else if (MossaDelPeoneNeroPossibile(PedoneDaMuovere, NuovaPosizione))
                return true;

            //Qualsiasi altro caso è false
            return false;
        }
        
        private static bool MossaDelPeoneBiancoPossibile(ClsPedoneDL PedoneDaMuovere, ClsCasellaDL NuovaPosizione, ClsScacchieraDL Scacchiera)
        {
            //Mossa del pedone bianco

            int Colonna = PedoneDaMuovere.Posizione.Colonna;
            int NuovaColonna = NuovaPosizione.Colonna;
            int Riga = PedoneDaMuovere.Posizione.Riga;
            int NuovaRiga = NuovaPosizione.Riga;

            if (Colonna == NuovaColonna)
            {
                //Controllo se passo attraverso a quache altro pezzo

                if (Riga + 1 <= 7)
                {
                    if (Scacchiera.Scacchiera[Riga + 1, Colonna] != null)
                        return false;
                }
                else
                    return false;

                if (PedoneDaMuovere.Posizione.Riga == 2)
                {
                    if (Riga + 2 <= 7)
                        if (NuovaRiga == PedoneDaMuovere.Posizione.Riga + 2)
                            if (Scacchiera.Scacchiera[Riga + 2, NuovaColonna] != null)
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
                if (Scacchiera.Scacchiera[Riga, Colonna] == null)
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

        //private static bool MossaDelPeoneNeroPossibile(ClsPedoneDL PedoneDaMuovere, ClsCasellaDL NuovaPosizione)
        //{
        //    //Mossa del pedone nero
        //    //Il pedone nero di muove verso il basso invece che verso l'alto
        //    char Colonna, NuovaColonna;
        //    int Riga, NuovaRiga;

        //    Program.ScomponiPosizione(PosizionePedoneNero, out Colonna, out Riga);
        //    Program.ScomponiPosizione(NuovaPosizionePedoneNero, out NuovaColonna, out NuovaRiga);
        //    if (Colonna == NuovaColonna)
        //    {
        //        //Controllo se passo attraverso a qualche altro pezzo
        //        Program.TrovaPosizioniInArray(PosizionePedoneNero, out int RigaArray, out int ColonnaArray);
        //        if (RigaArray - 1 >= 0)
        //        {
        //            if (Scacchiera[RigaArray - 1, ColonnaArray, 1] != null)
        //                return false;
        //        }
        //        else
        //            return false;

        //        if (Riga == 7)
        //        {
        //            if (RigaArray - 2 >= 0)
        //                if (NuovaRiga == Riga - 2)
        //                    if (Scacchiera[RigaArray - 2, ColonnaArray, 1] != null)
        //                        return false;
        //                    else
        //                        return true;
        //                else if (NuovaRiga == Riga - 1)
        //                    return true;
        //                else
        //                    return false;
        //            else
        //                return false;
        //        }
        //        else
        //        {
        //            if (NuovaRiga == Riga - 1)
        //                return true;
        //            else
        //                return false;
        //        }
        //    }
        //    else //Questo però solo se c'è un pezzo da mangiare
        //    {
        //        //Controllo se c'è un pezzo da mangiare
        //        Program.TrovaPosizioniInArray(NuovaPosizionePedoneNero, out int RigaArray, out int ColonnaArray);
        //        if (Scacchiera[RigaArray, ColonnaArray, 1] == null)
        //            return false;

        //        if (NuovaColonna == Colonna + 1 || NuovaColonna == Colonna - 1)
        //        {
        //            if (NuovaRiga == Riga - 1)
        //                return true;
        //            else
        //                return false;
        //        }
        //        else
        //            return false;
        //    }
        //}
        #endregion
    }
}
