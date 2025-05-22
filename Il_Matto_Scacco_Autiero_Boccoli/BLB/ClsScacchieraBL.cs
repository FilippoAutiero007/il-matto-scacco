using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;
using System.Data;
using System.Drawing;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class ClsScacchieraBL
    {
        private static int idPezzoCounter = 1;
        private static MySqlConnection dbConn;

        internal static ClsCasellaDL[,] CreaScacchieraClassica(int dimensioneX, int dimensioneY)
        {
            ClsCasellaDL[,] Scacchiera = CreaScacchieraCaselle(dimensioneX, dimensioneY);
            AggiungiPedoni(ref Scacchiera);
            AggiungiCavalli(ref Scacchiera);
            AggiungiAlfieri(ref Scacchiera);
            AggiungiTorri(ref Scacchiera);
            AggiungiRegine(ref Scacchiera);
            AggiungiRe(ref Scacchiera);

            return Scacchiera;
        }

        /// <summary>
        /// Restituisce una matrice di ClsCasella le dimensioni
        /// </summary>
        /// <param name="dimensioneX">Dimensione orizzontale</param>
        /// <param name="dimensioneY">Dimensione verticale</param>        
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


        /// <summary>
        /// Restituisce la lista di pannelli con le corrette posizioni, devono solo essere aggiunti ad una Form        
        /// </summary>
        /// <param name="Scacchiera">Servono le dimensioni X e Y della scacchiera</param>
        /// <param name="Colore">Si distinguono i pannelli del bianco da quelli del nero perchè su prevede che quelli del nero saranno invertiti</param>
        /// <returns></returns>                
        internal static List<Panel> TrovaListaPannelli(ClsScacchieraDL Scacchiera, Program.eColore Colore)
        {
            //TO DO: Ritornare la lista dei pannelli dal POV del nero se il colore è nero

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



        #region GENERA_PEZZI_DA_CODICE
        private static void AggiungiPedoni(ref ClsCasellaDL[,] scacchiera/*, MySqlConnection dbConn*/)
        {
            Program.eColore ColorePedone = Program.eColore.Bianco;
            for (int i = 1; i < 8; i += 5)
            {
                for (int j = 0; j < 8; j++)
                {
                    scacchiera[i, j].PezzoOspitato = new ClsPedoneDL(true, ColorePedone);
                    //SalvaPezzoNelDatabase(dbConn, "Pedone", ColorePedone, $"({i},{j})");
                }
                ColorePedone = Program.eColore.Nero;
            }
        }

        private static void AggiungiAlfieri(ref ClsCasellaDL[,] scacchiera/*, MySqlConnection dbConn*/)
        {
            Program.eColore ColoreAlfiere = Program.eColore.Bianco;
            for (int i = 0; i < 10; i = i += 7)
            {
                for (int j = 2; j < 7; j = j += 3)
                {
                    scacchiera[i, j].PezzoOspitato = new ClsAlfiereDL(true, ColoreAlfiere);
                    //SalvaPezzoNelDatabase(dbConn, "Alfiere", ColoreAlfiere, $"({i},{j})");
                }
                ColoreAlfiere = Program.eColore.Nero;
            }
        }

        private static void AggiungiCavalli(ref ClsCasellaDL[,] scacchiera/*, MySqlConnection dbConn*/)
        {
            Program.eColore ColoreCavallo = Program.eColore.Bianco;
            for (int i = 0; i < 10; i = i += 7)
            {
                for (int j = 1; j < 7; j = j += 5)
                {
                    scacchiera[i, j].PezzoOspitato = new ClsCavalloDL(true, ColoreCavallo);
                    //SalvaPezzoNelDatabase(dbConn, "Cavallo", ColoreCavallo, $"({i},{j})");
                }
                ColoreCavallo = Program.eColore.Nero;
            }
        }

        private static void AggiungiTorri(ref ClsCasellaDL[,] scacchiera/*, MySqlConnection dbConn*/)
        {
            Program.eColore ColoreTorre = Program.eColore.Bianco;
            for (int i = 0; i < 10; i = i += 7)
            {
                for (int j = 0; j < 8; j = j += 7)
                {
                    scacchiera[i, j].PezzoOspitato = new ClsTorreDL(true, ColoreTorre);
                    //SalvaPezzoNelDatabase(dbConn, "Torre", ColoreTorre, $"({i},{j})");
                }
                ColoreTorre = Program.eColore.Nero;
            }
        }        

        private static void AggiungiRegine(ref ClsCasellaDL[,] scacchiera/*, MySqlConnection dbConn*/)
        {
            Program.eColore ColoreRegina = Program.eColore.Bianco;
            for (int i = 0; i < 10; i = i += 7)
            {
                scacchiera[i, 4].PezzoOspitato = new ClsReginaDL(true, ColoreRegina);
                //SalvaPezzoNelDatabase(dbConn, "Regina", ColoreRegina, $"({i},{4})");
                ColoreRegina = Program.eColore.Nero;
            }
        }

        private static void AggiungiRe(ref ClsCasellaDL[,] scacchiera/*, MySqlConnection dbConn*/)
        {
            Program.eColore ColoreRe = Program.eColore.Bianco;
            for (int i = 0; i < 10; i = i += 7)
            {
                scacchiera[i, 3].PezzoOspitato = new ClsReDL(true, ColoreRe);
                //SalvaPezzoNelDatabase(dbConn, "Re", ColoreRe, $"({i},{3})");
                ColoreRe = Program.eColore.Nero;
            }
        }
        #endregion

        

        #region SALVATAGGI_DATABASE        
        

        private static int SalvaScacchieraNelDatabase(MySqlConnection dbConn, int dimensioneX, int dimensioneY)
        {
            int idScacchiera = -1;
            try
            {
                string query = "INSERT INTO scacchiera (Nome, DataCreazione) VALUES (@nome, @dataCreazione); SELECT LAST_INSERT_ID();";
                MySqlCommand cmd = new MySqlCommand(query, dbConn);
                cmd.Parameters.AddWithValue("@dimensioneX", dimensioneX);
                cmd.Parameters.AddWithValue("@dimensioneY", dimensioneY);
                idScacchiera = Convert.ToInt32(cmd.ExecuteScalar());

                idScacchiera = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Errore durante la creazione della scacchiera: " + ex.Message);
            }
            return idScacchiera;
        }
        #endregion

    }
}
