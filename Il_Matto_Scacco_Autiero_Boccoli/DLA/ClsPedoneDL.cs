using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    class ClsPedoneDL : ClsPezzoDL
    {
        public ClsPedoneDL (ClsCasellaDL Posizione, bool InGioco, Program.eColore Colore) : base(Posizione, InGioco, Colore)
        {
            this.Posizione = Posizione;
            this.InGioco = InGioco;
            this.Colore = Colore;
            MossaLungaFatta = false; //La prima mossa del pedone può essere "lunga"
        }
        #region Variabili
        bool _mossaLungaFatta;

        #endregion

        #region Proprieta
        public bool MossaLungaFatta { get => _mossaLungaFatta; set => _mossaLungaFatta = value; }

        #endregion
    }
}
