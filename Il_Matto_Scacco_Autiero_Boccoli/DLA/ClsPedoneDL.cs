using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    class ClsPedoneDL : ClsPezzoDL
    {
        public ClsPedoneDL (bool InGioco, Program.eColore Colore) : base(InGioco, Colore)
        {
            MossaLungaDisponibile = true; //La prima mossa del pedone può essere "lunga"
        }
        #region Variabili
        bool _mossaLungaDisponibile;

        #endregion

        #region Proprieta
        public bool MossaLungaDisponibile
        {
            get { return _mossaLungaDisponibile; }
            set { _mossaLungaDisponibile = value; }
        }

        #endregion
    }
}
