using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    class ClsReDL : ClsPezzoDL
    {
        public ClsReDL(bool InGioco, Program.eColore Colore) : base(InGioco, Colore)
        {
            this.InGioco = InGioco;
            this.Colore = Colore;
        }
        #region Variabili
        int _numeroVite;
        #endregion

        #region Proprieta
        public int NumeroVite
        {
            get
            {
                return _numeroVite;
            }
            set
            {
                if (value <= 0)
                    throw new Exception("Re sconfitto");
                _numeroVite = value;
            }
        }
        #endregion
    }
}
