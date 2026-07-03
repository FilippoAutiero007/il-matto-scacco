using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
     public class ClsGiocatoreDL
    {

        public ClsGiocatoreDL(string Nome, int PartiteVinte, int Energia)
        {
            this.Nome = Nome;
            this.PartiteVinte = PartiteVinte;
            this.Energia = Energia;
        }
        #region VARIABILI
        string _nome;
        int _energia;
        int _partiteVinte;
        #endregion

        #region PROPRIETA'
        public string Nome
        {
            get
            {
                return _nome;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _nome = value;
                else
                    throw new Exception("Il nome non può essere vuoto");
            }
        }

        public int PartiteVinte
        {
            get { return _partiteVinte; }
            set { _partiteVinte = value; }
        }
        public int Energia
        {
            get { return _energia; }
            set { _energia = value; }
        }
        #endregion
    }
}
