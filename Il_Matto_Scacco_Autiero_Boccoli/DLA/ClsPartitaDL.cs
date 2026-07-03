using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public class ClsPartitaDL
    {
        public ClsPartitaDL(ClsGiocatoreDL Giocatore1, ClsGiocatoreDL Giocatore2, ClsScacchieraDL Scacchiera)
        {
            this.Giocatore1 = Giocatore1;
            this.Giocatore2 = Giocatore2;
            this.Scacchiera = Scacchiera;
        }
        #region Variabili
        ClsGiocatoreDL _giocatore1;
        ClsGiocatoreDL _giocatore2;
        ClsScacchieraDL _scacchiera;

        #endregion

        #region Proprieta
        public ClsScacchieraDL Scacchiera
        {
            get { return _scacchiera; }
            set { _scacchiera = value; }
        }
        internal ClsGiocatoreDL Giocatore1
        {
            get { return _giocatore1; }
            set { _giocatore1 = value; }
        }
        internal ClsGiocatoreDL Giocatore2
        {
            get { return _giocatore2; }
            set { _giocatore2 = value; }
        }
        #endregion
    }
}
