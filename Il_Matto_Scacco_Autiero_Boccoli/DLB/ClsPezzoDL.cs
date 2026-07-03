using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    class ClsPezzoDL
    {
        public ClsPezzoDL(bool InGioco, Program.eColore Colore)
        {                        
            this.InGioco = InGioco;
            this.Colore = Colore;
        }
        #region VARIABILI
        
        bool _inGioco;
        Program.eColore _colore;
        #endregion

        #region PROPRIETA'
        public bool InGioco
        {
            get { return _inGioco; }
            set { _inGioco = value; }
        }
        internal Program.eColore Colore
        {
            get { return _colore; }
            set { _colore = value; }
        }

        #endregion
    }
}
