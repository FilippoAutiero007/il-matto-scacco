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
            List<Panel> listaPannelli = TrovaListaPannelliBianco(new ClsScacchieraDL(dimensioneX, dimensioneY));
            try
            {
                if (dbConn == null && dbConn.State != ConnectionState.Open)
                {
                    dbConn = new MySqlConnection(Properties.Settings.Default.DbConnStr);
                    dbConn.Open();
                }

                int idScacchiera = SalvaScacchieraNelDatabase(dbConn, dimensioneX, dimensioneY);
                AggiungiAlfieri(ref Scacchiera, dbConn);
                AggiungiCavalli(ref Scacchiera, dbConn);
                AggiungiTorri(ref Scacchiera, dbConn);
                AggiungiPedoni(ref Scacchiera, dbConn);
                AggiungiRegine(ref Scacchiera, dbConn);
                AggiungiRe(ref Scacchiera, dbConn);
                SalvaCaselleNelDB(listaPannelli, idScacchiera, dbConn);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore durante il salvataggio dei pezzi: " + ex.Message);
            }
            finally
            {
                if (dbConn != null && dbConn.State == ConnectionState.Open)
                {
                    dbConn.Close();
                }
            }
            return Scacchiera;
        }
        private static void SalvaPezzoNelDatabase(MySqlConnection dbConn, string tipo, Program.eColore colore, string posizione)
        {
            try
            {
                string queryPezzo = "INSERT INTO pezzo (ID, Posizione, colore, `in gioco`, Tipo, Visibile, `Ricarica abilitata`) VALUES (@id, @posizione, @colore, @inGioco, @tipo, @visibile, @ricaricaAbilitata)";
                MySqlCommand cmd = new MySqlCommand(queryPezzo, dbConn);
                cmd.Parameters.AddWithValue("@id", idPezzoCounter++);
                cmd.Parameters.AddWithValue("@posizione", posizione);
                cmd.Parameters.AddWithValue("@colore", colore.ToString());
                cmd.Parameters.AddWithValue("@inGioco", 1);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@visibile", 1);
                cmd.Parameters.AddWithValue("@ricaricaAbilitata", 1);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Errore durante il salvataggio del pezzo: " + ex.Message);
            }
        }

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
        internal static void SalvaCaselleNelDB(List<Panel> listaPannelli, int idScacchiera, MySqlConnection connessione)
        {
            foreach (Panel pannello in listaPannelli)
            {
                string posizione = pannello.Name.Replace("Casella", "");
                char colonnaChar = posizione[0];
                int riga = int.Parse(posizione.Substring(1));
                int colonna = colonnaChar - 'A' + 1;
                string colore = pannello.BackColor == Color.White ? "bianco" : "nero";
                string modificatore = "Normale";

                using (MySqlCommand cmd = new MySqlCommand())
                {
                    cmd.Connection = connessione;

                    // Inserimento nella tabella `casella`
                    cmd.CommandText = @"INSERT INTO casella (posizione, Colonna, Riga, colore, modificatore) VALUES (@posizione, @colonna, @riga, @colore, @modificatore)";
                    cmd.Parameters.AddWithValue("@posizione", posizione);
                    cmd.Parameters.AddWithValue("@colonna", colonna);
                    cmd.Parameters.AddWithValue("@riga", riga);
                    cmd.Parameters.AddWithValue("@colore", colore);
                    cmd.Parameters.AddWithValue("@modificatore", modificatore);
                    cmd.ExecuteNonQuery();

                    // Inserimento nella tabella `comporre`
                    cmd.CommandText = @"INSERT INTO comporre (ScacchieraID, casellaPosizione) VALUES (@scacchieraID, @posizione)";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@scacchieraID", idScacchiera);
                    cmd.Parameters.AddWithValue("@posizione", posizione);
                    cmd.ExecuteNonQuery();
                }
            }
        }



        private static void AggiungiAlfieri(ref ClsCasellaDL[,] scacchiera, MySqlConnection dbConn)
        {
            Program.eColore ColoreAlfiere = Program.eColore.Bianco;
            for (int i = 0; i < 10; i = i += 7)
            {
                for (int j = 2; j < 7; j = j += 3)
                {
                    scacchiera[i, j].PezzoOspitato = new ClsAlfiereDL(true, ColoreAlfiere);
                    SalvaPezzoNelDatabase(dbConn, "Alfiere", ColoreAlfiere, $"({i},{j})");
                }
                ColoreAlfiere = Program.eColore.Nero;
            }
        }

        private static void AggiungiCavalli(ref ClsCasellaDL[,] scacchiera, MySqlConnection dbConn)
        {
            Program.eColore ColoreCavallo = Program.eColore.Bianco;
            for (int i = 0; i < 10; i = i += 7)
            {
                for (int j = 1; j < 7; j = j += 5)
                {
                    scacchiera[i, j].PezzoOspitato = new ClsCavalloDL(true, ColoreCavallo);
                    SalvaPezzoNelDatabase(dbConn, "Cavallo", ColoreCavallo, $"({i},{j})");
                }
                ColoreCavallo = Program.eColore.Nero;
            }
        }

        private static void AggiungiTorri(ref ClsCasellaDL[,] scacchiera, MySqlConnection dbConn)
        {
            Program.eColore ColoreTorre = Program.eColore.Bianco;
            for (int i = 0; i < 10; i = i += 7)
            {
                for (int j = 0; j < 8; j = j += 7)
                {
                    scacchiera[i, j].PezzoOspitato = new ClsTorreDL(true, ColoreTorre);
                    SalvaPezzoNelDatabase(dbConn, "Torre", ColoreTorre, $"({i},{j})");
                }
                ColoreTorre = Program.eColore.Nero;
            }
        }

        private static void AggiungiPedoni(ref ClsCasellaDL[,] scacchiera, MySqlConnection dbConn)
        {
            Program.eColore ColorePedone = Program.eColore.Bianco;
            for (int i = 1; i < 8; i += 5)
            {
                for (int j = 0; j < 8; j++)
                {
                    scacchiera[i, j].PezzoOspitato = new ClsPedoneDL(true, ColorePedone);
                    SalvaPezzoNelDatabase(dbConn, "Pedone", ColorePedone, $"({i},{j})");
                }
                ColorePedone = Program.eColore.Nero;
            }
        }

        private static void AggiungiRegine(ref ClsCasellaDL[,] scacchiera, MySqlConnection dbConn)
        {
            Program.eColore ColoreRegina = Program.eColore.Bianco;
            for (int i = 0; i < 10; i = i += 7)
            {
                scacchiera[i, 4].PezzoOspitato = new ClsReginaDL(true, ColoreRegina);
                SalvaPezzoNelDatabase(dbConn, "Regina", ColoreRegina, $"({i},{4})");
                ColoreRegina = Program.eColore.Nero;
            }
        }

        private static void AggiungiRe(ref ClsCasellaDL[,] scacchiera, MySqlConnection dbConn)
        {
            Program.eColore ColoreRe = Program.eColore.Bianco;
            for (int i = 0; i < 10; i = i += 7)
            {
                scacchiera[i, 3].PezzoOspitato = new ClsReDL(true, ColoreRe);
                SalvaPezzoNelDatabase(dbConn, "Re", ColoreRe, $"({i},{3})");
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
