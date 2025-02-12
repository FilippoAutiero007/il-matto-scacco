using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    class ClsPezzoDL
    {
        public ClsPezzoDL(ClsCasellaDL Posizione, bool InGioco, Program.eColore Colore)
        {
            this.Posizione = Posizione;
            //Dovrei aggiorna la casella che do in input
            //Perchè ora che la il pezzo è su quella casella, la casella ospita quel pezzo
            //Devono essere parallele
            this.InGioco = InGioco;
            this.Colore = Colore;
        }
        #region VARIABILI
        ClsCasellaDL _posizione;
        bool _inGioco;
        Program.eColore _colore;
        #endregion

        #region PROPRIETA'
        public bool InGioco { get => _inGioco; set => _inGioco = value; }
        internal Program.eColore Colore { get => _colore; set => _colore = value; }
        public ClsCasellaDL Posizione
        {
            get
            {
                return _posizione;
            }
            set
            {
                _posizione = value;
                //Forse da cambiare, mettere un controllo se la mossa sarà possibile
            }
        }
        #endregion
    }
}
