using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    class ClsCasellaDL
    {
        public ClsCasellaDL(int Riga, int Colonna, string Posizione, Program.eTipoCasella Tipo, Program.eColore Colore, ClsPezzoDL PezzoOspitato = null)
        {
            this.Riga = Riga;
            this.Colonna = Colonna;
            this.Posizione = Posizione;
            this.Tipo = Tipo;
            this.Colore = Colore;
            this.PezzoOspitato = PezzoOspitato;
        }
        #region VARIABILI
        int _riga;
        int _colonna;
        string _posizione;
        Program.eTipoCasella _tipo;
        ClsPezzoDL _pezzoOspitato;
        Program.eColore _colore;


        #endregion
        #region PROPRIETA'
        public int Riga
        {
            get { return _riga; }
            set { _riga = value; }
        }
        public int Colonna
        {
            get { return _colonna; }
            set { _colonna = value; }
        }
        internal Program.eTipoCasella Tipo
        {
            get { return _tipo; }
            set { _tipo = value; }
        }
        public string Posizione
        {
            get { return _posizione; }
            set { _posizione = value; }
        }
        internal Program.eColore Colore
        {
            get { return _colore; }
            set { _colore = value; }
        }
        public ClsPezzoDL PezzoOspitato
        {
            set
            {
                //switch (_tipo)
                //{
                //    case Program.eTipoCasella.Normale:
                //        _pezzoOspitato = value;
                //        break;
                //    case Program.eTipoCasella.Ghiacciata:
                //        _pezzoOspitato = value;
                //        throw new Exception("Scivola");
                //    case Program.eTipoCasella.Trappola:
                //        _pezzoOspitato = value;
                //        throw new Exception("Trappola");
                //    case Program.eTipoCasella.Portale:
                //        _pezzoOspitato = value;
                //        throw new Exception("Portale");
                //    case Program.eTipoCasella.Protetta:
                //        _pezzoOspitato = value;
                //        throw new Exception("Protetta");
                //    case Program.eTipoCasella.Fango:
                //        _pezzoOspitato = value;
                //        throw new Exception("Fango");
                //    case Program.eTipoCasella.Burrone:
                //        _pezzoOspitato = value;
                //        throw new Exception("Burrone");
                //    case Program.eTipoCasella.Oscura:
                //        _pezzoOspitato = value;
                //        throw new Exception("Oscura");
                //    case Program.eTipoCasella.Muro:
                //        _pezzoOspitato = value;
                //        throw new Exception("Muro");
                //    default:
                //        break;
                //}
                if (value == null)
                    _pezzoOspitato = value;

                if (_pezzoOspitato == null)
                    _pezzoOspitato = value;
                else
                {                    
                    if (_pezzoOspitato.Colore == value.Colore)
                        throw new Exception("Alleato");
                    else
                        throw new Exception("Nemico");
                }

            }
            get
            {
                return _pezzoOspitato;
            }               
        }

        #endregion
    }
}
