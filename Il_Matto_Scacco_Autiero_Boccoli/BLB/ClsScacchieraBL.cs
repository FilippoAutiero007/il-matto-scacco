using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsScacchieraBL
    {
        internal static List<Panel> TrovaListaPannelli(ClsScacchieraDL Scacchiera)
        {
            List<Panel> ListaPannelli = new List<Panel>();
            char _LetteraColonna = 'A';
            int DimesioneX = Scacchiera.DimensioneX;
            int DimensioneY = Scacchiera.DimensioneY;
            bool _AlternanzaColonna = false;
            bool _AlternanzaRiga = true;
            
            for (int i = 0; i < DimesioneX; i++)//Ciclo riga
            {
                for (int j = 0; j < DimensioneY; j++)//Ciclo colonna
                {
                    Panel pnl = new Panel()
                    {
                        Name = "Casella" + _LetteraColonna.ToString() + i.ToString(),
                        Size = new Size(80, 80),
                        Location = new Point(10 + j * 80, 10 + i * 80)
                    };
                    if (_AlternanzaColonna)
                    {
                        pnl.BackColor = Color.Black;
                        _AlternanzaColonna = false;
                    }
                    else
                    {
                        pnl.BackColor = Color.White;
                        _AlternanzaColonna = true;
                    }
                    ListaPannelli.Add(pnl);
                    _LetteraColonna++;
                }
                _LetteraColonna = 'A';
                if (_AlternanzaRiga)
                {
                    _AlternanzaColonna = true;
                    _AlternanzaRiga = false;
                }
                else
                {
                    _AlternanzaRiga = true;
                    _AlternanzaColonna = false;
                }

            }
            return ListaPannelli;
        }
    }
}
