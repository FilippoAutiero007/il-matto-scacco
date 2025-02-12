using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public class ClsPartitaDL
    {
        #region Variabili
        ClsGiocatoreDL _giocatore1;
        ClsGiocatoreDL _giocatore2;
        ClsScacchieraDL _scacchiera;

        #endregion

        #region Proprieta
        public ClsScacchieraDL Scacchiera { get => _scacchiera; set => _scacchiera = value; }
        internal ClsGiocatoreDL Giocatore1 { get => _giocatore1; set => _giocatore1 = value; }
        internal ClsGiocatoreDL Giocatore2 { get => _giocatore2; set => _giocatore2 = value; }
        #endregion
    }
}
