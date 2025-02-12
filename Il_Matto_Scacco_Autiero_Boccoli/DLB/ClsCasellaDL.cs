using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    class ClsCasellaDL
    {
        public ClsCasellaDL(int Riga, int Colonna, string Posizione, Program.eColore Colore, ClsPezzoDL PezzoOspitato = null)
        {
            this.Riga = Riga;
            this.Colonna = Colonna;
            this.Posizione = Posizione;
            this.Colore = Colore;
            this.PezzoOspitato = PezzoOspitato;
        }
        #region VARIABILI
        int _riga;
        int _colonna;
        string _posizione;
        ClsPezzoDL _pezzoOspitato;
        Program.eColore _colore;


        #endregion
        #region PROPRIETA'
        public int Riga { get => _riga; set => _riga = value; }
        public int Colonna { get => _colonna; set => _colonna = value; }
        public string Posizione { get => _posizione; set => _posizione = value; }
        internal Program.eColore Colore { get => _colore; set => _colore = value; }
        public ClsPezzoDL PezzoOspitato
        {
            set
            {
                _pezzoOspitato = value;
            }
            get
            {
                return _pezzoOspitato;
            }               
        }
        #endregion
    }
}
