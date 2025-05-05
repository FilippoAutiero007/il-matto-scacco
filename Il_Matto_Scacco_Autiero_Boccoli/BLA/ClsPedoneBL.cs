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

        public static bool MossaDelPedonePossibile(ClsPedoneDL PedoneDaMuovere, ClsCasellaDL Posizione, ClsCasellaDL NuovaPosizione, ClsScacchieraDL Scacchiera)
        {
            int Colonna = Posizione.Colonna;
            int NuovaColonna = NuovaPosizione.Colonna;
            int Riga = Posizione.Riga;
            int NuovaRiga = NuovaPosizione.Riga;

            //In base al colore del pedone il suo spostamento sarà verso l'alto o il basso
            int Spostameto = PedoneDaMuovere.Colore == Program.eColore.Bianco ? 1 : -1;


            if (Colonna == NuovaColonna) //Il pedone si sta spostando verticalmente
            {
                if (Scacchiera.Scacchiera[NuovaRiga, NuovaColonna].PezzoOspitato != null) //Il pedone non può mangiare verticalmente
                    return false;

                int DifferenzaRiga = NuovaPosizione.Riga.CompareTo(Posizione.Riga);
                if (DifferenzaRiga == Spostameto)
                {
                    if (NuovaPosizione.Riga == Posizione.Riga + (Spostameto * 2))
                    {
                        if (PedoneDaMuovere.MossaLungaDisponibile)
                            return true;
                        else
                            return false;
                    }
                    else if (NuovaRiga == Riga + Spostameto)
                        return true;
                    else
                        return false;
                }
                else
                    return false;
            }
            else if (Scacchiera.Scacchiera[NuovaRiga, NuovaColonna].PezzoOspitato != null)
            {
                
                if (Math.Abs(NuovaColonna - Colonna) == 1)
                {
                    if (NuovaRiga == Riga + Spostameto)
                        return true;
                    else
                        return false;
                }
                else
                    return false;
            }
            else
                return false;
        }

        #endregion
    }
}
