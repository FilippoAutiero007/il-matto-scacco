using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsGiocatoreBL
    {
        /// <summary>
        /// La mossa che il giocatore prova ad eseguire
        /// </summary>
        /// <param name="PosizioneDiPartenza">Casella da dove la mossa parte</param>
        /// <param name="PosizioneDiArrivo">Casella di destinazione della mossa</param>
        /// <param name="Giocatore">Il giocatore che esegue la mossa</param>
        /// <param name="Scacchiera">La scacchiera dove la mossa viene fatta</param>
        static public bool Mossa(ClsCasellaDL PosizioneDiPartenza, ClsCasellaDL PosizioneDiArrivo, ClsGiocatoreDL Giocatore, ClsScacchieraDL Scacchiera)
        {
            ClsPezzoDL PezzoDaMuovere = PosizioneDiPartenza.PezzoOspitato;
            if (PezzoDaMuovere == null)
                throw new Exception("Nessun pezzo in questa casella");

            if (PezzoDaMuovere is ClsPedoneDL)
            {
                if (ClsPedoneBL.MossaDelPedonePossibile((ClsPedoneDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera))
                {
                    EseguiPercorso(PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera, PezzoDaMuovere);
                    ((ClsPedoneDL)PezzoDaMuovere).MossaLungaDisponibile = false;
                    Program.EseguiMossa(PosizioneDiPartenza, PosizioneDiArrivo, Giocatore, Scacchiera);
                    return true;
                }
            }
            else if (PezzoDaMuovere is ClsSoldatoDL)
            {
                if (ClsSoldatoBL.MossaDelSoldatoPossibile((ClsSoldatoDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera))
                {
                    EseguiPercorso(PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera, PezzoDaMuovere);
                    ((ClsSoldatoDL)PezzoDaMuovere).MossaLungaDisponibile = false;
                    Program.EseguiMossa(PosizioneDiPartenza, PosizioneDiArrivo, Giocatore, Scacchiera);
                    return true;
                }
            }
            else if (PezzoDaMuovere is ClsAlfiereDL)
            {
                if (ClsAlfiereBL.MossaDellAlfierePossibile((ClsAlfiereDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera))
                {
                    EseguiPercorso(PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera, PezzoDaMuovere);
                    Program.EseguiMossa(PosizioneDiPartenza, PosizioneDiArrivo, Giocatore, Scacchiera);
                    return true;
                }
            }
            else if (PezzoDaMuovere is ClsTorreDL)
            {
                if (ClsTorreBL.MossaDellaTorrePossibile((ClsTorreDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera))
                {
                    EseguiPercorso(PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera, PezzoDaMuovere);
                    Program.EseguiMossa(PosizioneDiPartenza, PosizioneDiArrivo, Giocatore, Scacchiera);
                    return true;
                }
            }
            else if (PezzoDaMuovere is ClsReginaDL)
            {
                if (ClsReginaBL.MossaDellaReginaPossibile((ClsReginaDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera))
                {
                    EseguiPercorso(PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera, PezzoDaMuovere);
                    Program.EseguiMossa(PosizioneDiPartenza, PosizioneDiArrivo, Giocatore, Scacchiera);
                    return true;
                }
            }
            else if (PezzoDaMuovere is ClsCavalloDL)
            {
                if (ClsCavalloBL.MossaDelCavalloPossibile((ClsCavalloDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera))
                {
                    VerificaDestinazione(PosizioneDiArrivo, PezzoDaMuovere);
                    Program.EseguiMossa(PosizioneDiPartenza, PosizioneDiArrivo, Giocatore, Scacchiera);
                    return true;
                }
            }
            else if (PezzoDaMuovere is ClsReDL)
            {
                if (ClsReBL.MossaDelRePossibile((ClsReDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera))
                {
                    VerificaDestinazione(PosizioneDiArrivo, PezzoDaMuovere);
                    Program.EseguiMossa(PosizioneDiPartenza, PosizioneDiArrivo, Giocatore, Scacchiera);
                    return true;
                }
            }
            else if (PezzoDaMuovere is ClsPegasoDL)
            {
                if (ClsPegasoBL.MossaDelPegasoPossibile((ClsPegasoDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera))
                {
                    VerificaDestinazione(PosizioneDiArrivo, PezzoDaMuovere);
                    Program.EseguiMossa(PosizioneDiPartenza, PosizioneDiArrivo, Giocatore, Scacchiera);
                    return true;
                }
            }
            else
                throw new Exception("Pezzo non riconosciuto");

            return false;
        }

        private static void VerificaDestinazione(ClsCasellaDL PosizioneDiArrivo, ClsPezzoDL PezzoDaMuovere)
        {
            if (PosizioneDiArrivo.PezzoOspitato != null)
            {
                if (PosizioneDiArrivo.PezzoOspitato.Colore == PezzoDaMuovere.Colore)
                    throw new Exception("Alleato");
            }
        }

        private static void EseguiPercorso(ClsCasellaDL PosizioneDiPartenza, ClsCasellaDL PosizioneDiArrivo, ClsScacchieraDL Scacchiera, ClsPezzoDL PezzoDaMuovere)
        {
            List<ClsCasellaDL> Path = Program.RestituisciPercorso(PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera);
            bool MossaFinale;
            foreach (ClsCasellaDL Casella in Path)
            {
                MossaFinale = Casella == Path.Last();
                try
                {
                    Casella.PezzoOspitato = PezzoDaMuovere;
                }
                catch (Exception ex)
                {
                    switch (ex.Message)
                    {
                        case "Scivola":
                            break;
                        case "Nemico":
                            if (!MossaFinale)
                                throw new Exception("Bloccato");
                            break;
                        case "Alleato":
                            if (!MossaFinale)
                                throw new Exception("Bloccato");
                            else
                                throw new Exception("Alleato");
                        default:
                            throw new Exception("Errore");
                    }
                }
                Casella.PezzoOspitato = null;
            }
        }
    }
}
