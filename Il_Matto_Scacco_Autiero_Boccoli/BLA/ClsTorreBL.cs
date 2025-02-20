using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsTorreBL
    {
        //CONTROLARE SE LA TRAIETORIA CHE MI RESTITUISCE IL METODO SIA CORRETTA E IN BASE A QUESTO RITORNARE TRUE O FALSE
        #region Metodi
        private static bool MossaDellaTorrePossibile(ClsTorreDL TorreDaMuovere, ClsCasellaDL Posizione, ClsCasellaDL NuovaPosizione, ClsScacchieraDL Scacchiera)
        {
            int Riga = Posizione.Riga;
            int NuovaRiga = NuovaPosizione.Riga;
            int Colonna = Posizione.Colonna;
            int NuovaColonna = NuovaPosizione.Colonna;

            if (Colonna != NuovaColonna && Riga != NuovaRiga)
                return false;

            Program.eTraiettoria _traiettoria = Program.TrovaTraiettoria(Posizione.Posizione, NuovaPosizione.Posizione);


            switch (_traiettoria)
            {
                case Program.eTraiettoria.Alto:
                case Program.eTraiettoria.Basso:
                case Program.eTraiettoria.Sinistra:
                case Program.eTraiettoria.Destra:
                    return true;
                default:
                    return false;
            }
        }
        #endregion
    }
}
