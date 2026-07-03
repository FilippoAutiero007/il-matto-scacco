using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public class ClsScacchieraDL
    {
       
        #region VARIABILI
        ClsCasellaDL[,] _scacchiera;
        int _dimensioneX;
        int _dimensioneY;
        #endregion

        #region PROPRIETA'
        public int DimensioneY
        {
            get { return _dimensioneY; }
            set { _dimensioneY = value; }
        }
        public int DimensioneX
        {
            get { return _dimensioneX; }
            set { _dimensioneX = value; }
        }
        internal ClsCasellaDL[,] Scacchiera
        {
            get { return _scacchiera; }
            set { _scacchiera = value; }
        }
        #endregion

        public ClsScacchieraDL(int DimensioneX, int DimensioneY)
        {
            this.DimensioneX = DimensioneX;
            this.DimensioneY = DimensioneY;
            Scacchiera = ClsScacchieraBL.CreaScacchieraClassica(_dimensioneX, _dimensioneY);

        }
    }
}
