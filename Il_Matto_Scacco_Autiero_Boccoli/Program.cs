using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using MySqlConnector;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    static class Program
    {
        //Stringa di connessione al DB
        internal static string StringaConn = Properties.Settings.Default.DbConnStr;

        /// <summary>
        /// Punto di ingresso principale dell'applicazione.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmMenu());
        }
        //Strutture dati
        #region ENUMERATORI
        public enum eColore
        {
            Bianco,
            Nero
        }

        public enum eTraiettoria
        {
            Alto,
            AltoDestra,
            Destra,
            BassoDestra,
            Basso,
            BassoSinistra,
            Sinistra,
            AltoSinistra
        }

        public enum eTipoCasella
        {
            Normale,
            Ghiacciata,
            Trappola,
            Portale,
            Protetta,
            Fango,
            Burrone,
            Oscura,
            Muro
        }
        #endregion

        public static Color ColoreInserito = Color.Black;

        //Metodi del program

        public static string GetTipoPezzo(ClsPezzoDL Pezzo)
        {
            if (Pezzo is ClsPedoneDL)
            {
                return "Pedone";
            }
            else if (Pezzo is ClsCavalloDL)
            {
                return "Cavallo";
            }
            else if (Pezzo is ClsAlfiereDL)
            {
                return "Alfiere";
            }
            else if (Pezzo is ClsTorreDL)
            {
                return "Torre";
            }
            else if (Pezzo is ClsReginaDL)
            {
                return "Regina";
            }
            else if (Pezzo is ClsReDL)
            {
                return "Re";
            }
            else if (Pezzo is ClsSoldatoDL)
            {
                return "Soldato";
            }
            else if (Pezzo is ClsPegasoDL)
            {
                return "Pegaso";
            }
            else
            {
                return "Sconosciuto";
            }
        }

        #region SALVATAGGIO_SU_DB

        internal static void SalvaCaselle(ClsScacchieraDL scacchiera, MySqlConnection dbConn, int idScacchiera, int idGiocatore1, int idGiocatore2)
        {
            foreach (ClsCasellaDL Casella in scacchiera.Scacchiera)
            {
                string queryPezzo = @"INSERT INTO casella (posizione, Colonna, Riga, colore, modificatore, Scacchiera_ID) VALUES (@posizione, @Colonna, @Riga, @colore, @modificatore, @scacchieraId)";

                MySqlCommand cmd = new MySqlCommand(queryPezzo, dbConn);
                cmd.Parameters.AddWithValue("@posizione", Casella.Posizione);
                cmd.Parameters.AddWithValue("@Colonna", Casella.Colonna);
                cmd.Parameters.AddWithValue("@Riga", Casella.Riga);
                cmd.Parameters.AddWithValue("@colore", Casella.Colore.ToString().ToLower());
                cmd.Parameters.AddWithValue("@modificatore", Casella.Tipo.ToString());
                cmd.Parameters.AddWithValue("@scacchieraId", idScacchiera);
                cmd.ExecuteNonQuery();

                if (Casella.PezzoOspitato != null)//Se ce un pezzo lo salvo
                    SalvaPezzo(Casella.PezzoOspitato, Casella.Posizione, idGiocatore1, idGiocatore2, dbConn);
            }
        }

        public static void SalvaPezzo(ClsPezzoDL Pezzo, string Posizione, int idGiocatore1, int idGiocatore2, MySqlConnection dbConn)
        {
            string queryPezzo = "INSERT INTO pezzo (Posizione, colore, in_gioco, Tipo, Visibile, Ricarica_abilitata, Giocatore_ID) VALUES (@posizione, @colore, @inGioco, @tipo, @visibile, @ricaricaAbilitata, @giocatoreId)";
            MySqlCommand cmd = new MySqlCommand(queryPezzo, dbConn);
            cmd.Parameters.AddWithValue("@posizione", Posizione);
            cmd.Parameters.AddWithValue("@colore", Pezzo.Colore.ToString().ToLower());
            cmd.Parameters.AddWithValue("@inGioco", Pezzo.InGioco ? 1 : 0);
            cmd.Parameters.AddWithValue("@tipo", GetTipoPezzo(Pezzo));
            cmd.Parameters.AddWithValue("@visibile", 1);
            cmd.Parameters.AddWithValue("@ricaricaAbilitata", 1);
            cmd.Parameters.AddWithValue("@giocatoreId", Pezzo.Colore == eColore.Bianco ? idGiocatore1 : idGiocatore2);
            cmd.ExecuteNonQuery();
        }



        public static int SalvaScacchiera(ClsScacchieraDL Scacchiera, MySqlConnection dbConn)
        {
            string queryPezzo = @"INSERT INTO scacchiera (Dimensione_x, Dimensione_y) VALUES (@Dimensione_x, @Dimensione_y)";

            MySqlCommand cmd = new MySqlCommand(queryPezzo, dbConn);
            cmd.Parameters.AddWithValue("@Dimensione_x", Scacchiera.DimensioneX);
            cmd.Parameters.AddWithValue("@Dimensione_y", Scacchiera.DimensioneY);
            cmd.ExecuteNonQuery();

            //Recupera l'ID appena inserito
            cmd = new MySqlCommand("SELECT LAST_INSERT_ID();", dbConn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        internal static void SalvaGiocatori(ref ClsGiocatoreDL giocatore1, ref ClsGiocatoreDL giocatore2, MySqlConnection dbConn, out int idGiocatore1, out int idGiocatore2)
        {
            ClsGiocatoreDL GiocatoreDaSalvare = giocatore1;

            for (int i = 0; i < 2; i++)
            {
                if (GiocatoreEsiste(GiocatoreDaSalvare, dbConn))
                    GiocatoreDaSalvare.PartiteVinte = GetPartiteVinte(GiocatoreDaSalvare, dbConn);
                GiocatoreDaSalvare = giocatore2;//Cambio del giocatore
            }

            idGiocatore1 = GetGiocatoreId(giocatore1, dbConn);
            idGiocatore2 = GetGiocatoreId(giocatore2, dbConn);
        }

        private static int GetGiocatoreId(ClsGiocatoreDL Giocatore, MySqlConnection dbConn)
        {
            //Trovo l'ID del giocatore1
            string queryid = "SELECT ID FROM giocatore WHERE Nome = @nome";
            MySqlCommand cmd = new MySqlCommand(queryid, dbConn);
            cmd.Parameters.AddWithValue("@Nome", Giocatore.Nome);
            MySqlDataReader dr = cmd.ExecuteReader();//Temporaneo spero
            dr.Read();//Temporaneo spero
            int IdGiocatore = Convert.ToInt32(dr[0]);
            dr.Close();
            return IdGiocatore;
        }

        private static int GetPartiteVinte(ClsGiocatoreDL Giocatore, MySqlConnection dbConn)
        {
            string PartiteVinteQuery = "SELECT Partite_Vinte FROM giocatore WHERE Nome = @Nome";
            MySqlCommand cmd = new MySqlCommand(PartiteVinteQuery, dbConn);
            cmd.Parameters.AddWithValue("@Nome", Giocatore.Nome);
            MySqlDataReader dr = cmd.ExecuteReader();//Temporaneo spero
            dr.Read();//Temporaneo spero
            int PartiteVinte = Convert.ToInt32(dr["Partite_Vinte"]); //Carico il numero delle partite che il giocatore aveva già vinto
            dr.Close();
            return PartiteVinte;
        }

        //Controlla se il giocatore esiste ed in caso cotrario lo crea
        private static bool GiocatoreEsiste(ClsGiocatoreDL Giocatore, MySqlConnection dbConn)
        {
            MySqlCommand cmd;

            //Controllo se il giocatore è nuovo o no
            string checkQuery = "SELECT COUNT(*) FROM giocatore WHERE Nome = @Nome";
            cmd = new MySqlCommand(checkQuery, dbConn);
            cmd.Parameters.AddWithValue("@Nome", Giocatore.Nome);
            int count = Convert.ToInt32(cmd.ExecuteScalar());

            //Se il suo nome ricorre 0 volte allora è un nuovo giocatore
            if (count == 0)
            {
                //Inserisci il nuovo giocatore con Partite Vinte = 0
                string insertQuery = "INSERT INTO giocatore (Nome, Partite_Vinte) VALUES (@Nome, 0)";
                cmd = new MySqlCommand(insertQuery, dbConn);
                cmd.Parameters.AddWithValue("@Nome", Giocatore.Nome);
                cmd.ExecuteNonQuery();
                return false;
            }
            else
                return true;

            
        }
        internal static void SalvaVittoria(ClsGiocatoreDL vincitore)
        {
            try
            {
                using (MySqlConnection dbConn = new MySqlConnection(StringaConn))
                {
                    dbConn.Open();
                    if (GiocatoreEsiste(vincitore, dbConn))
                    {
                        int partiteVinte = GetPartiteVinte(vincitore, dbConn) + 1;
                        string updateQuery = "UPDATE giocatore SET Partite_Vinte = @partiteVinte WHERE Nome = @nome";
                        MySqlCommand cmd = new MySqlCommand(updateQuery, dbConn);
                        cmd.Parameters.AddWithValue("@partiteVinte", partiteVinte);
                        cmd.Parameters.AddWithValue("@nome", vincitore.Nome);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }
        #endregion


        internal static void EseguiMossa(ClsCasellaDL PosizioneDiPartenza, ClsCasellaDL PosizioneDiArrivo, ClsGiocatoreDL Giocatore, ClsScacchieraDL Scacchiera)
        {
            PosizioneDiArrivo.PezzoOspitato = PosizioneDiPartenza.PezzoOspitato;
            PosizioneDiPartenza.PezzoOspitato = null;

            //SalvaSuFile(PosizioneDiPartenza, PosizioneDiArrivo, Giocatore, Scacchiera);
        }

        


        #region CONVERSIONE_POSIZIONI_STRINGHE_INT
        /// <summary>
        /// Con 2 numeri interi restituisce la stringa corrispondente del tipo A2, H8, F5
        /// </summary>
        /// <param name="Riga"></param>
        /// <param name="Colonna"></param>        
        static public string ComponiPosizione(int Riga, int Colonna)
        {
            char CharColonna = (char)(Colonna + 65);
            Riga++;
            return string.Concat(CharColonna, Riga.ToString());
        }
        static public void TrovaPosizioniInArray(string Par_Posizione, out int Riga, out int Colonna)
        {
            Riga = Convert.ToInt32(Par_Posizione.Substring(1, 1)) - 1;
            Colonna = Convert.ToChar(Par_Posizione.Substring(0, 1)) - 65;
        }
        internal static ClsCasellaDL TrovaCasellaDaNome(string NomeCasella, ClsScacchieraDL Scacchiera)
        {
            TrovaPosizioniInArray(NomeCasella, out int Riga, out int Colonna);
            return Scacchiera.Scacchiera[Riga, Colonna];
        }
        static public void ScomponiPosizione(string Posizione, out char Colonna, out int Riga)
        {
            Riga = Convert.ToInt32(Posizione.Substring(1, 1));
            Colonna = Convert.ToChar((Posizione.ToUpper()).Substring(0, 1));
        }

        public static bool DentroLaScacchiera(string Posizione)
        {
            TrovaPosizioniInArray(Posizione, out int RigaArray, out int ColonnaArray);
            ScomponiPosizione(Posizione, out char Colonna, out int Riga);

            if (Riga >= 1 && Riga <= 8 && Colonna >= 65 && Colonna <= 72)
                return true;
            else
                return false;

        }
        public static bool DentroLaScacchiera(int riga, int colonna)
        {
            if (riga <= 7 && colonna <= 7 && riga >= 0 && colonna >= 0)
                return true;
            else
                return false;
        }
        #endregion

        #region TRAIETTORIE
        internal static List<ClsCasellaDL> RestituisciPercorso(ClsCasellaDL CasellaPatenza, ClsCasellaDL CasellaArrivo, ClsScacchieraDL Scacchiera)
        {
            List<ClsCasellaDL> Path = new List<ClsCasellaDL>();
            int RigaDestinazione = CasellaArrivo.Riga;
            int ColonnaDestinazione = CasellaArrivo.Colonna;
            int RigaPuntatrice = CasellaPatenza.Riga;
            int ColonnaPuntatrice = CasellaPatenza.Colonna;
            ClsCasellaDL CasellaNelPath = null;

            eTraiettoria TraiettoriaPercorso = TrovaTraiettoria(CasellaPatenza.Posizione, CasellaArrivo.Posizione);
            RestituisciCombinazioniTraiettoria(TraiettoriaPercorso, out int SommaRiga, out int SommaColonna);
            do
            {
                RigaPuntatrice += SommaRiga;
                ColonnaPuntatrice += SommaColonna;
                CasellaNelPath = Scacchiera.Scacchiera[RigaPuntatrice, ColonnaPuntatrice];
                Path.Add(CasellaNelPath);
            } while (CasellaNelPath != CasellaArrivo);

            return Path;
        }
        public static eTraiettoria TrovaTraiettoria(string PosizionePartenza, string PosizioneArrivo)
        {
            ScomponiPosizione(PosizionePartenza, out char ColonnaPartenza, out int RigaPartenza);
            ScomponiPosizione(PosizioneArrivo, out char ColonnaArrivo, out int RigaArrivo);

            int Differenza_Colonna;
            int Differenza_Riga;

            Differenza_Colonna = ColonnaPartenza - ColonnaArrivo;
            Differenza_Riga = RigaPartenza - RigaArrivo;

            if (Differenza_Colonna < 0) //Spostamento a Destra
            {
                if (Differenza_Riga > 0)
                    return eTraiettoria.BassoDestra;
                else if (Differenza_Riga == 0)
                    return eTraiettoria.Destra;
                else
                    return eTraiettoria.AltoDestra;
            }
            else if (Differenza_Colonna == 0) //Spostamento Alto o Basso
            {
                if (Differenza_Riga > 0)
                    return eTraiettoria.Basso;
                else
                    return eTraiettoria.Alto;
            }
            else //Spostamento a Sinistra
            {
                if (Differenza_Riga > 0)
                    return eTraiettoria.BassoSinistra;
                else if (Differenza_Riga == 0)
                    return eTraiettoria.Sinistra;
                else
                    return eTraiettoria.AltoSinistra;
            }
        }
        public static void RestituisciCombinazioniTraiettoria(eTraiettoria Traiettoria, out int SommaRiga, out int SommaColonna)
        {
            SommaRiga = 0;
            SommaColonna = 0;

            switch (Traiettoria)
            {
                case eTraiettoria.Alto:
                    SommaRiga = 1;
                    break;
                case eTraiettoria.AltoDestra:
                    SommaRiga = 1;
                    SommaColonna = 1;
                    break;
                case eTraiettoria.Destra:
                    SommaColonna = 1;
                    break;
                case eTraiettoria.BassoDestra:
                    SommaColonna = 1;
                    SommaRiga = -1;
                    break;
                case eTraiettoria.Basso:
                    SommaRiga = -1;
                    break;
                case eTraiettoria.BassoSinistra:
                    SommaRiga = -1;
                    SommaColonna = -1;
                    break;
                case eTraiettoria.Sinistra:
                    SommaColonna = -1;
                    break;
                case eTraiettoria.AltoSinistra:
                    SommaColonna = -1;
                    SommaRiga = 1;
                    break;
            }
        }
        #endregion

        //public static bool MossaPossibile(string tipoPezzo, string posizione, string nuovaPosizione)
        //{
        //    //Trovo il colore del pezzo dalla posizione dov'era
        //    bool Colore;
        //    TrovaPosizioniInArray(posizione, out int RigaArray, out int ColonnaArray);
        //    Colore = ScacchieraColoriPezzi[RigaArray, ColonnaArray];

        //    //Controllo se mangio un pezzo e se si controllo se è dello stesso colore
        //    TrovaPosizioniInArray(nuovaPosizione, out RigaArray, out ColonnaArray);
        //    if (Scacchiera[RigaArray, ColonnaArray, 1] != null && Colore == ScacchieraColoriPezzi[RigaArray, ColonnaArray])
        //        return false;

        //    //Controllo se il pezzo è "inchiodato"
        //    //Lo è quando non si può spostare dato che farlo minaccerebbe il RE
        //    if (PezzoInchiodato(posizione, nuovaPosizione, tipoPezzo, Colore))
        //        return false;
        //    switch (tipoPezzo)
        //    {
        //        case "Pedone":
        //            if (MossaDelPedonePossibile(posizione, nuovaPosizione))
        //                return true;
        //            else
        //                return false;
        //        case "Cavallo":
        //            if (MossaDelCavalloPossibile(posizione, nuovaPosizione))
        //                return true;
        //            else
        //                return false;
        //        case "Alfiere":
        //            if (MossaDellAlfierePossibile(posizione, nuovaPosizione))
        //                return true;
        //            else
        //                return false;
        //        case "Torre":
        //            if (MossaDellaTorrePossibile(posizione, nuovaPosizione))
        //            {
        //                if (Colore)
        //                {
        //                    if (posizione == "A1")
        //                        TorreBiancaSinistraMossa = true;
        //                    else if (posizione == "H1")
        //                        TorreBiancaDestraMossa = true;
        //                }
        //                else
        //                {
        //                    if (posizione == "A8")
        //                        TorreNeraSinistraMossa = true;
        //                    else if (posizione == "H8")
        //                        TorreNeraDestraMossa = true;
        //                }
        //                return true;
        //            }
        //            else
        //                return false;
        //        case "Regina":
        //            if (MossaDellAlfierePossibile(posizione, nuovaPosizione) || MossaDellaTorrePossibile(posizione, nuovaPosizione))
        //                return true;
        //            else
        //                return false;
        //        case "Re":
        //            if (MossaDelRePossibile(posizione, nuovaPosizione))
        //                return true;
        //            else
        //                return false;
        //        default:
        //            return false;
        //    }
        //}
    }
}
