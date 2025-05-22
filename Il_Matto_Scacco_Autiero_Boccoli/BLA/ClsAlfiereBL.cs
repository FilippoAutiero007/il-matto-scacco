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
        public static bool MossaDellAlfierePossibile(ClsAlfiereDL AlfiereDaMuovere, ClsCasellaDL Posizione, ClsCasellaDL NuovaPosizione, ClsScacchieraDL Scacchiera)
        {
            int Colonna = Posizione.Colonna;
            int NuovaColonna = NuovaPosizione.Colonna;
            int Riga = Posizione.Riga;
            int NuovaRiga = NuovaPosizione.Riga;
            string PosizionePuntata = string.Empty;

            if (Colonna == NuovaColonna || Riga == NuovaRiga)
                return false;
            else
            {
                Program.eTraiettoria _traiettoria = Program.TrovaTraiettoria(Posizione.Posizione, NuovaPosizione.Posizione);
                Program.RestituisciCombinazioniTraiettoria(_traiettoria, out int SommaRiga, out int SommaColonna);

                while (PosizionePuntata!= NuovaPosizione.Posizione)
                {
                    Riga += SommaRiga;
                    Colonna += SommaColonna;
                    if (!Program.DentroLaScacchiera(Riga, Colonna))
                        return false;
                    PosizionePuntata = Scacchiera.Scacchiera[Riga,Colonna].Posizione;
                }
                return true;                
            }
        }

        #endregion
    }
}
