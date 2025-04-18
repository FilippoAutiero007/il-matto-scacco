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
        internal static List<Panel> TrovaListaPannelliBianco(ClsScacchieraDL Scacchiera)
        {
            List<Panel> ListaPannelli = new List<Panel>();
            int DimensioneX = Scacchiera.DimensioneX;
            int DimensioneY = Scacchiera.DimensioneY;
            char LetteraColonna = 'A';
            int NumeroRiga;
            bool AlternanzaRiga;
            bool AlternanzaColonna = true;

            for (int i = 0; i < DimensioneX; i++)
            {
                NumeroRiga = DimensioneY;
                AlternanzaRiga = AlternanzaColonna ? false : true;
                AlternanzaColonna = !AlternanzaColonna;
                for (int j = 0; j < DimensioneY; j++)
                {
                    Panel pnl = new Panel()
                    {
                        Name = "Casella" + LetteraColonna.ToString() + NumeroRiga.ToString(),
                        Size = new Size(80, 80),
                        Location = new Point(10 + i * 80, 10 + j * 80),
                        BackColor = AlternanzaRiga ? Color.Black : Color.White,
                    };
                    NumeroRiga--;
                    AlternanzaRiga = !AlternanzaRiga;

                    ListaPannelli.Add(pnl);
                }
                LetteraColonna++;
            }

            return ListaPannelli;
        }

        internal static ClsCasellaDL[,] CreaScacchieraClassica(int dimensioneX, int dimensioneY)
        {
            ClsCasellaDL[,] Scacchiera = CreaScacchieraCaselle(dimensioneX, dimensioneY);

            AggiungiPedoni(ref Scacchiera);
            AggiungiTorri(ref Scacchiera);
            AggiungiCavalli(ref Scacchiera);
            AggiungiAlfieri(ref Scacchiera);
            AggiungiRegine(ref Scacchiera);
            AggiungiRe(ref Scacchiera);
            return Scacchiera;
        }


        private static void AggiungiAlfieri(ref ClsCasellaDL[,] scacchiera)
        {
            Program.eColore ColoreAlfiere = Program.eColore.Bianco;

            for (int i = 0; i < 10; i = i += 7)
            {
                for (int j = 2; j < 7; j = j += 3)
                {
                    scacchiera[i, j].PezzoOspitato = new ClsAlfiereDL(true, ColoreAlfiere);
                }
                ColoreAlfiere = Program.eColore.Nero;
            }
        }

        private static void AggiungiCavalli(ref ClsCasellaDL[,] scacchiera)
        {
            Program.eColore ColoreCavallo = Program.eColore.Bianco;

            for (int i = 0; i < 10; i = i += 7)
            {
                for (int j = 1; j < 7; j = j += 5)
                {
                    scacchiera[i, j].PezzoOspitato = new ClsCavalloDL(true, ColoreCavallo);
                }
                ColoreCavallo = Program.eColore.Nero;
            }
        }

        private static void AggiungiTorri(ref ClsCasellaDL[,] scacchiera)
        {
            for (int i = 0; i < 10; i = i += 7)
            {
                Program.eColore ColoreTorre = Program.eColore.Bianco;
                for (int j = 0; j < 8; j = j += 7)
                {
                    scacchiera[i, j].PezzoOspitato = new ClsTorreDL(true, ColoreTorre);
                }
                ColoreTorre = Program.eColore.Nero;
            }
        }

        private static void AggiungiPedoni(ref ClsCasellaDL[,] scacchiera)
        {
            Program.eColore ColorePedone = Program.eColore.Bianco;
            for (int i = 1; i < 8; i += 5)
            {
                for (int j = 0; j < 8; j++)
                {
                    scacchiera[i, j].PezzoOspitato = new ClsPedoneDL(true, ColorePedone);
                }
                ColorePedone = Program.eColore.Nero;
            }
        }

        private static void AggiungiRegine(ref ClsCasellaDL[,] scacchiera)
        {
            Program.eColore ColoreRegina = Program.eColore.Bianco;

            for (int i = 0; i < 10; i = i += 7)
            {
                scacchiera[i, 4].PezzoOspitato = new ClsReginaDL(true, ColoreRegina);
                ColoreRegina = Program.eColore.Nero;
            }
        }

        private static void AggiungiRe(ref ClsCasellaDL[,] scacchiera)
        {
            Program.eColore ColoreRe = Program.eColore.Bianco;

            for (int i = 0; i < 10; i = i += 7)
            {
                scacchiera[i, 3].PezzoOspitato = new ClsReDL(true, ColoreRe);
                ColoreRe = Program.eColore.Nero;
            }
        }

        private static ClsCasellaDL[,] CreaScacchieraCaselle(int dimensioneX, int dimensioneY)
        {
            bool AlternanzaColonna = false;
            Program.eColore ColoreCasella;
            ClsCasellaDL[,] Scacchiera = new ClsCasellaDL[dimensioneX, dimensioneY];
            for (int i = 0; i < dimensioneX; i++)
            {
                ColoreCasella = AlternanzaColonna ? Program.eColore.Bianco : Program.eColore.Nero;
                AlternanzaColonna = !AlternanzaColonna;
                for (int j = 0; j < dimensioneY; j++)
                {
                    string Posizione = Program.ComponiPosizione(i, j);
                    Scacchiera[i, j] = new ClsCasellaDL(i, j, Posizione, Program.eTipoCasella.Normale, ColoreCasella);
                    ColoreCasella = ColoreCasella == Program.eColore.Nero ? Program.eColore.Bianco : Program.eColore.Nero; //Inverto il colore della casella
                }
            }

            return Scacchiera;
        }

        //internal static List<Panel> TrovaListaPannelliNero(ClsScacchieraDL Scacchiera)
        //{
        //    List<Panel> ListaPannelli = new List<Panel>();
        //    char _LetteraColonna = 'H';
        //    int DimensioneX = Scacchiera.DimensioneX;
        //    int DimensioneY = Scacchiera.DimensioneY;
        //    bool _AlternanzaColonna = false;
        //    bool _AlternanzaRiga = true;

        //    for (int i = DimensioneX - 1; i >= 0; i--)
        //    {
        //        for (int j = DimensioneY - 1; j >= 0; j--)
        //        {
        //            Panel pnl = new Panel()
        //            {
        //                Name = "Casella" + _LetteraColonna.ToString() + (i + 1).ToString(),
        //                Size = new Size(80, 80),
        //                Location = new Point(10 + j * 80, 10 + (DimensioneX - 1 - i) * 80)
        //            };

        //            if (_AlternanzaColonna)
        //            {
        //                pnl.BackColor = Color.Black;
        //                _AlternanzaColonna = false;
        //            }
        //            else
        //            {
        //                pnl.BackColor = Color.White;
        //                _AlternanzaColonna = true;
        //            }

        //            ListaPannelli.Add(pnl);
        //            _LetteraColonna--;
        //        }
        //        _LetteraColonna = 'H';
        //        if (_AlternanzaRiga)
        //        {
        //            _AlternanzaColonna = true;
        //            _AlternanzaRiga = false;
        //        }
        //        else
        //        {
        //            _AlternanzaRiga = true;
        //            _AlternanzaColonna = false;
        //        }
        //    }
        //    return ListaPannelli;
        //}
    }
}
