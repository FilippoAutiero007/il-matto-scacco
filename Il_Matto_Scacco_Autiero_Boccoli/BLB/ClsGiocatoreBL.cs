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
        /// 
        /// </summary>
        /// <param name="PosizioneDiPartenza">Casella da dove la mossa parte</param>
        /// <param name="PosizioneDiArrivo">Casella di destinazione della mossa</param>
        /// <param name="Giocatore">Il giocatore che esegue la mossa</param>
        /// <param name="Scacchiera">La scacchiera dove la mossa viene fatta</param>
        static public void Mossa(ClsCasellaDL PosizioneDiPartenza, ClsCasellaDL PosizioneDiArrivo, ClsGiocatoreDL Giocatore, ClsScacchieraDL Scacchiera)
        {
            ClsPezzoDL PezzoDaMuovere = PosizioneDiPartenza.PezzoOspitato;
            bool MossaPossibile = false;
            if(PezzoDaMuovere is ClsPedoneDL)
            {
                MossaPossibile = ClsPedoneBL.MossaDelPedonePossibile((ClsPedoneDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera);
            }
            else if(PezzoDaMuovere is ClsCavalloDL)
            {
                MossaPossibile = ClsCavalloBL.MossaDelCavalloPossibile((ClsCavalloDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera);
            }
            else if (PezzoDaMuovere is ClsAlfiereDL)
            {
                MossaPossibile = ClsAlfiereBL.MossaDellAlfierePossibile((ClsAlfiereDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera);
            }
            else if (PezzoDaMuovere is ClsTorreDL)
            {
                MossaPossibile = ClsTorreBL.MossaDellaTorrePossibile((ClsTorreDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera);
            }
            else if (PezzoDaMuovere is ClsReginaDL)
            {
                MossaPossibile = ClsReginaBL.MossaDellaReginaPossibile((ClsReginaDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera);
            }
            else if(PezzoDaMuovere is ClsReDL)
            {
                MossaPossibile = ClsReBL.MossaDelRePossibile((ClsReDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera);
            }
            else if (PezzoDaMuovere is ClsPegasoDL)
            {
                MossaPossibile = ClsPegasoBL.MossaDelPegasoPossibile((ClsPegasoDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera);
            }
            else if (PezzoDaMuovere is ClsSoldatoDL)
            {
                MossaPossibile = ClsSoldatoBL.MossaDelSoldatoPossibile((ClsSoldatoDL)PezzoDaMuovere, PosizioneDiPartenza, PosizioneDiArrivo, Scacchiera);
            }

            if (MossaPossibile)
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
                            case "Occupata":
                                break;
                            default:
                                throw new Exception("Errore");

                        }
                    }
                    Casella.PezzoOspitato = null;
                }
                
                Program.EseguiMossa(PosizioneDiPartenza, PosizioneDiArrivo, Giocatore, Scacchiera);
            }
            else
            {
                throw new Exception("Regole"); 
                throw new Exception("Casella murata");
                throw new Exception("Trappola");
            }
        }
    }
}
