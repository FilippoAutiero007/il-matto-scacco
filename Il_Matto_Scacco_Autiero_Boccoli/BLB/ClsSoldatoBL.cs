using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsSoldatoBL
    {
        public static bool MossaDelSoldatoPossibile(ClsSoldatoDL SoldatoDaMuovere, ClsCasellaDL Posizione, ClsCasellaDL NuovaPosizione, ClsScacchieraDL Scacchiera)
        {
            int Colonna = Posizione.Colonna;
            int NuovaColonna = NuovaPosizione.Colonna;
            int Riga = Posizione.Riga;
            int NuovaRiga = NuovaPosizione.Riga;

            int Spostamento = SoldatoDaMuovere.Colore == Program.eColore.Bianco ? 1 : -1;

            if (Colonna == NuovaColonna)
            {
                if (Scacchiera.Scacchiera[NuovaRiga, NuovaColonna].PezzoOspitato != null)
                    return false;

                int DifferenzaRiga = NuovaPosizione.Riga.CompareTo(Posizione.Riga);
                if (DifferenzaRiga != Spostamento)
                    return false;

                if (NuovaRiga == Riga + (Spostamento * 2))
                    return SoldatoDaMuovere.MossaLungaDisponibile;
                else if (NuovaRiga == Riga + Spostamento)
                    return true;
                else
                    return false;
            }
            else if (Math.Abs(NuovaColonna - Colonna) == 1 && NuovaRiga == Riga + Spostamento && Scacchiera.Scacchiera[NuovaRiga, NuovaColonna].PezzoOspitato != null)
            {
                return true;
            }
            else
                return false;
        }
    }
}
