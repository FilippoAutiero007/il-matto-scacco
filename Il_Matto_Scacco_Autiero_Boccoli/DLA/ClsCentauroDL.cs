using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    class ClsCentauroDL : ClsCavalloDL
    {
        public ClsCentauroDL(bool InGioco, Program.eColore Colore) : base(InGioco, Colore)
        {

        }

        #region Variabili
        bool direzioneAvanti;

        #endregion
        #region Proprieta
        public bool DirezioneAvanti
        {
            get { return direzioneAvanti; }
            set { direzioneAvanti = value; }
        }

        #endregion
    }
}
