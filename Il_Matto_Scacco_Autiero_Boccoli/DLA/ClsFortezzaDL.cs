using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    class ClsClsFortezzaDL : ClsPezzoDL
    {
        public ClsClsFortezzaDL(ClsCasellaDL Posizione, bool InGioco, Program.eColore Colore) : base(Posizione, InGioco, Colore)
        {
            this.Posizione = Posizione;
            this.InGioco = InGioco;
            this.Colore = Colore;
        } 
    
        #region Variabili

        #endregion
        #region Proprieta

        #endregion
    }
}
