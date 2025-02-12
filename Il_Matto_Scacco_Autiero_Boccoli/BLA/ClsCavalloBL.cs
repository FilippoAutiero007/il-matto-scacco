using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsCavalloBL 
    {
        #region Metodi
        private static bool MossaDelCavalloPossibile(string PosizioneCavallo, string NuovaPosizioneCavallo)
        {
            //Mossa del cavallo
            char Colonna, NuovaColonna;
            int Riga, NuovaRiga;

            Program.ScomponiPosizione(PosizioneCavallo, out Colonna, out Riga);
            Program.ScomponiPosizione(NuovaPosizioneCavallo, out NuovaColonna, out NuovaRiga);

            if (NuovaRiga == Riga + 1 || NuovaRiga == Riga - 1)
            {
                if (NuovaColonna == Colonna + 2 || NuovaColonna == Colonna - 2)
                    return true;
                else
                    return false;
            }
            else if (NuovaRiga == Riga + 2 || NuovaRiga == Riga - 2)
            {
                if (NuovaColonna == Colonna + 1 || NuovaColonna == Colonna - 1)
                    return true;
                else
                    return false;
            }
            else
                return false;
        }
        #endregion
    }
}
