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
        private static bool MossaDellaReginaPossibile(ClsReginaDL ReginaDaMuovere, ClsCasellaDL Posizione, ClsCasellaDL NuovaPosizione, ClsScacchieraDL Scacchiera)
        {
            int Riga = Posizione.Riga;
            int NuovaRiga = NuovaPosizione.Riga;
            int Colonna = Posizione.Colonna;
            int NuovaColonna = NuovaPosizione.Colonna;
            string PosizionePuntata = string.Empty;
            Program.eTraiettoria traiettoria = Program.TrovaTraiettoria(Posizione.Posizione, NuovaPosizione.Posizione);
            switch (traiettoria)
            {
                case Program.eTraiettoria.Alto:
                        return true;
                case Program.eTraiettoria.Basso:
                        return true;
                case Program.eTraiettoria.Destra:
                        return true;
                case Program.eTraiettoria.Sinistra:
                        return true;
                default:
                    if (Colonna == NuovaColonna || Riga == NuovaRiga)
                        return false;
                    else
                    {
                        Program.RestituisciCombinazioniTraiettoria(traiettoria, out int SommaRiga, out int SommaColonna);

                        while (PosizionePuntata != NuovaPosizione.Posizione)
                        {
                            Riga += SommaRiga;
                            Colonna += SommaColonna;
                            if (!Program.DentroLaScacchiera(Riga, Colonna))
                                return false;
                            PosizionePuntata = Scacchiera.Scacchiera[Riga, Colonna].Posizione;
                        }
                        return true;
                    }
            }
        }
        #endregion
    }
}
