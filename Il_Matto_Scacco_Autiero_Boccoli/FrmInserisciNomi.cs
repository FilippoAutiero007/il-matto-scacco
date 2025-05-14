using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO; //Aggiunta per File
using MySqlConnector;
using System.Windows.Forms;//Aggiunta per MessageBox


namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmInserisciNomi : Form
    {
        MySqlConnection dbConn;        // Connessione al DB
        MySqlDataAdapter dbDA;         // Ponte tra connection e dataset
        MySqlCommand dbSql;            // Istruzione SQL

        string NomeGiocatore1;
        string NomeGiocatore2;
        int PartiteVinte1;
        int PartiteVinte2;
        public FrmInserisciNomi()
        {
            InitializeComponent();
        }
        //private void TestDatabaseConnection()
        //{
        //    try
        //    {
        //        // Connessione al database
        //        using (MySqlConnection dbConn = new MySqlConnection(Properties.Settings.Default.DbConnStr))
        //        {
        //            dbConn.Open();

        //            // Se la connessione è stata stabilita con successo
        //            MessageBox.Show("Connessione al database stabilita con successo!");

        //            // Chiudi la connessione
        //            dbConn.Close();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Se c'è un errore nella connessione
        //        MessageBox.Show("Errore durante la connessione al database: " + ex.Message);
        //    }
        //}

        private void btsalva_Click(object sender, EventArgs e)
        {
            //TestDatabaseConnection(); vedere se il db e collegato 
            //if (!string.IsNullOrEmpty(tbGiocatore1.Text) &&
            //    !string.IsNullOrEmpty(tbGiocatore2.Text))
            //{
            //    NomeGiocatore1 = tbGiocatore1.Text;
            //    NomeGiocatore2 = tbGiocatore2.Text;
            //    try
            //    {

            //    }
            //    catch (Exception ex)
            //    {

            //        throw;
            //    }
            //    //PartiteVinte1 = TrovaPartiteVinteGiocatore(NomeGiocatore1);
            //    //PartiteVinte2 = TrovaPartiteVinteGiocatore(NomeGiocatore2);
            //    ClsScacchieraDL Scacchiera = new ClsScacchieraDL(8, 8);//Per ora li metto così ma dopo deve essere dinamico, forse server una nuova form
            //    ClsGiocatoreDL Giocatore1 = new ClsGiocatoreDL(NomeGiocatore1, PartiteVinte1, 0);
            //    ClsGiocatoreDL Giocatore2 = new ClsGiocatoreDL(NomeGiocatore2, PartiteVinte2, 0);
            //    ClsPartitaDL Partita = new ClsPartitaDL(Giocatore1, Giocatore2, Scacchiera);
            //    FrmSpazioDiGioco frmSpazioDiGioco = new FrmSpazioDiGioco(Partita);
            //    frmSpazioDiGioco.ShowDialog();
            //}
            //else
            //{

            //}


            // correggere ID PEZZO e una chiave esterna e prende il valore dal ID della tabella PEZZO ancora da fare quanod si salva la partita 
            // se da erorre sul id del giocatore sulla tabella muove mettere in sql:
            //ALTER TABLE `muove`
            //MODIFY `ID` int NOT NULL AUTO_INCREMENT;


            if (!string.IsNullOrEmpty(tbGiocatore1.Text) && !string.IsNullOrEmpty(tbGiocatore2.Text))
            {
                NomeGiocatore1 = tbGiocatore1.Text.Trim();
                NomeGiocatore2 = tbGiocatore2.Text.Trim();

                try
                {
                    //connessione al database
                    dbConn = new MySqlConnection(Properties.Settings.Default.DbConnStr);
                    dbConn.Open();

                    //funzione per gestire l'inserimento o l'aggiornamento di un giocatore
                    void GestisciGiocatore(string nomeGiocatore)
                    {
                        string checkQuery = "SELECT COUNT(*) FROM giocatore WHERE Nome = @nomeGiocatore";
                        dbSql = new MySqlCommand(checkQuery, dbConn);
                        dbSql.Parameters.AddWithValue("@nomeGiocatore", nomeGiocatore);
                        int count = Convert.ToInt32(dbSql.ExecuteScalar());

                        if (count == 0)
                        {
                            //inserisci il nuovo giocatore con Partite Vinte = 0
                            string insertQuery = "INSERT INTO giocatore (Nome, `Partite Vinte`) VALUES (@nomeGiocatore, 0)";
                            dbSql = new MySqlCommand(insertQuery, dbConn);
                            dbSql.Parameters.AddWithValue("@nomeGiocatore", nomeGiocatore);
                            dbSql.ExecuteNonQuery();
                        }

                        //verifica se esiste già un record nella tabella muove per il giocatore
                        string checkMuoveQuery = "SELECT COUNT(*) FROM muove WHERE giocatoreNome = @nomeGiocatore AND IDPezzo IS NULL";
                        dbSql = new MySqlCommand(checkMuoveQuery, dbConn);
                        dbSql.Parameters.AddWithValue("@nomeGiocatore", nomeGiocatore);
                        int muoveCount = Convert.ToInt32(dbSql.ExecuteScalar());

                        if (muoveCount == 0)
                        {
                            //inserisci un record nella tabella muove per il giocatore
                            string queryMuove = "INSERT INTO muove (giocatoreNome, IDPezzo) VALUES (@nomeGiocatore, NULL)";
                            dbSql = new MySqlCommand(queryMuove, dbConn);
                            dbSql.Parameters.AddWithValue("@nomeGiocatore", nomeGiocatore);
                            dbSql.ExecuteNonQuery();
                        }
                    }

                    //gestione dei giocatori
                    GestisciGiocatore(NomeGiocatore1);
                    GestisciGiocatore(NomeGiocatore2);

                    dbConn.Close();

                    MessageBox.Show("Giocatori registrati!");

               
                    ClsScacchieraDL Scacchiera = new ClsScacchieraDL(8, 8); // per ora fisso
                    ClsGiocatoreDL Giocatore1 = new ClsGiocatoreDL(NomeGiocatore1, 0, 0);
                    ClsGiocatoreDL Giocatore2 = new ClsGiocatoreDL(NomeGiocatore2, 0, 0);
                    ClsPartitaDL Partita = new ClsPartitaDL(Giocatore1, Giocatore2, Scacchiera);

                    FrmSpazioDiGioco frmSpazioDiGioco = new FrmSpazioDiGioco(Partita);
                    frmSpazioDiGioco.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Errore durante il salvataggio dei giocatori: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Inserisci i nomi di entrambi i giocatori.");
            }

        }


        private void Popolalb(List<string> nomiSimili)
        {
            lbNomiSimili.Items.Clear();
            for (int i = 0; i < nomiSimili.Count; i++)
            {
                lbNomiSimili.Items.Add(nomiSimili[i]);
            }
        }

        /// <summary>
        ///la funzione calcola il numero minimo di modifiche necessarie per trasformare una parola in un'altra. Queste modifiche possono essere:
        ///eliminazione: Rimuovere un carattere dalla parola.
        ///Inserimento: Aggiungere un carattere alla parola.
        ///sostituzione: Cambiare un carattere con un altro.
        ///l'idea è capire quanto due parole siano diverse tra loro più modifiche servono piu le parole sono "distanti"
        /// 
        /// 
        ///1) creazione di una matrice 
        ///le righe rappresentano i primi i caratteri della prima parola.
        ///le colonne rappresentano i primi j caratteri della seconda parola.
        ///ogni cella [i, j] della matrice rappresenta il numero minimo di operazioni per trasformare i primi i caratteri di stringa1 nei primi j caratteri di stringa2.
        ///ogni cella considera tutte le operazioni (inserimento, eliminazione e sostituzione) necessarie per confrontare e modificare le sequenze di caratteri fino alla posizione i di stringa1 e j di stringa2.
        /// 
        /// 
        ///2)  prima di confrontare le due parole dobbiamo considerare cosa accade se una delle due parole è vuota:
        ///trasformare una parola in una parola vuota:
        ///se una delle parole è vuota, dobbiamo eliminare tutti i caratteri dall'altra parola.
        ///ad esempio, se la parola in stringa2 è "casa" (che ha 4 caratteri), per trasformarla in una parola vuota,
        ///bisogna eliminare i 4 caratteri uno alla volta, quindi sono necessarie 4 operazioni di eliminazione.
        /// 
        ///trasformare una parola vuota in una parola:
        ///se vogliamo trasformare una parola vuota in una parola non vuota, dobbiamo inserire i caratteri uno alla volta.
        ///ad esempio, per trasformare una parola vuota in "casa" (4 caratteri), sono necessarie 4 operazioni di inserimento.
        /// 
        ///per gestire questi casi, la prima riga e la prima colonna della matrice vengono inizializzate come segue:
        ///la prima colonna (celle i,0) viene riempita con i numeri 0, 1, 2... perché per trasformare i caratteri di
        ///stringa1 in una parola vuota sono necessarie tante eliminazioni quanti sono i caratteri di stringa1.
        ///la prima riga (celle 0,j) viene riempita con i numeri 0, 1, 2... perché per trasformare una parola vuota
        /// in stringa2 sono necessarie tante inserzioni quanti sono i caratteri di stringa2.
        /// 
        /// 
        ///3) confronto Lettera per Lettera
        /// Dopo aver inizializzato la matrice per ogni coppia di caratteri (uno preso da stringa1 e uno da stringa2), la funzione considera tre operazioni possibili.
        ///eliminazione: se togliamo l'ultimo carattere di stringa1 dipende dalla cella (i-1, j) più 1
        ///inserimento: se dobbiamo aggiungere un carattere a stringa1, la cella (i, j) dipende dalla cella (i, j-1) più 1
        ///sostituzione: se i caratteri di stringa1 e stringa2 alla posizione i e j sono uguali non è necessario fare nulla (0 modifiche) se diversi dobbiamo sostituirli quindi aggiungiamo 1 al costo
        ///
        ///nella cella (i, j), assegniamo il valore minimo tra i tre costi (eliminazione, inserimento e sostituzione)
        ///si sceglie l'operazione che richiede il minor numero di modifiche per trasformare stringa1 in stringa2
        ///nella cella che troviamo in basso a destra della matrice è la cella (lunghezzaStringa1, lunghezzaStringa2)
        ///contiene il numero minimo di modifiche che bisogna fare per trasformare completamente stringa1 in stringa2
        ///
        /// </summary>
        /// <param name="stringa1">La prima parola da confrontare.</param>
        /// <param name="stringa2">La seconda parola da confrontare.</param>
        /// <returns>Il numero minimo di operazioni necessarie per trasformare la prima parola nella seconda.</returns>
        private int CalcolaDistanza(string stringa1, string stringa2)
        {
            // Troviamo la lunghezza delle due parole
            int lunghezza1 = stringa1.Length;
            int lunghezza2 = stringa2.Length;

            //creiamo una matrice per tenere traccia delle differenze
            //la matrice avrà un numero di righe pari alla lunghezza della prima parola + 1
            //e un numero di colonne pari alla lunghezza della seconda parola + 1
            int[,] matriceDistanza = new int[lunghezza1 + 1, lunghezza2 + 1];

            //iniziamo a riempire la matrice. La prima colonna rappresenta il numero di operazioni necessarie per trasformare una parola in una parola vuota
            for (int i = 0; i <= lunghezza1; i++)
                matriceDistanza[i, 0] = i; //la distanza per trasformare la parola1 in vuota è uguale alla lunghezza della parola1

            for (int j = 0; j <= lunghezza2; j++)
                matriceDistanza[0, j] = j; //la distanza per trasformare vuota in parola2 è uguale alla lunghezza di parola2


            // Ora calcoliamo la distanza tra le due parole, confrontando ogni lettera
            for (int i = 1; i <= lunghezza1; i++) // Per ogni lettera della prima parola
            {
                for (int j = 1; j <= lunghezza2; j++) // Per ogni lettera della seconda parola
                {
                    //determiniamo il costo della sostituzione
                    int costoSostituzione;
                    if (stringa1[i - 1] == stringa2[j - 1])
                    {
                        costoSostituzione = 0; // Nessun costo se i caratteri sono uguali
                    }
                    else
                    {
                        costoSostituzione = 1; // Costo di 1 se i caratteri sono diversi
                    }

                    //calcolo dei costi delle tre operazioni possibili
                    int costoEliminazione = matriceDistanza[i - 1, j] + 1;  //rimuovere un carattere da stringa1
                    int costoInserimento = matriceDistanza[i, j - 1] + 1;   //aggiungere un carattere a stringa1
                    int costoSostituzioneFinale = matriceDistanza[i - 1, j - 1] + costoSostituzione; //sostituire un carattere

                    // Troviamo il costo minimo tra le tre operazioni
                    int costoMinimo;
                    if (costoEliminazione <= costoInserimento && costoEliminazione <= costoSostituzioneFinale)
                    {
                        costoMinimo = costoEliminazione;
                    }
                    else if (costoInserimento <= costoEliminazione && costoInserimento <= costoSostituzioneFinale)
                    {
                        costoMinimo = costoInserimento;
                    }
                    else
                    {
                        costoMinimo = costoSostituzioneFinale;
                    }

                    //assegniamo il valore minimo alla cella della matrice
                    matriceDistanza[i, j] = costoMinimo;
                }
            }


            return matriceDistanza[lunghezza1, lunghezza2];
        }

        private void tbGiocatore1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbGiocatore1.Text))
            {
                lbNomiSimili.Items.Clear();
                return;
            }

            List<string> NomiSimili = new List<string>();

            try
            {
                
                if (dbConn == null)
                {
                    dbConn = new MySqlConnection(Properties.Settings.Default.DbConnStr);
                }

                // Se la connessione è chiusa, la apro
                if (dbConn.State != ConnectionState.Open)
                {
                    dbConn.Open();
                }

                // Query per ottenere tutti i nomi dei giocatori dal database
                string query = "SELECT DISTINCT giocatoreNome FROM muove";
                MySqlCommand cmd = new MySqlCommand(query, dbConn);

                // Utilizzo di MySqlDataAdapter e DataTable per recuperare i risultati
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                foreach (DataRow row in dataTable.Rows)
                {
                    string nomeLetto = row["giocatoreNome"].ToString();

                    // Calcola la distanza tra il nome digitato e quello dal database
                    int operazioni = CalcolaDistanza(tbGiocatore1.Text, nomeLetto);

                    // Se la distanza è piccola (entro 3 operazioni), aggiungilo ai suggerimenti
                    if (operazioni <= 3)
                    {
                        NomiSimili.Add(nomeLetto);
                    }
                }

                // Popola il listbox con i nomi simili
                Popolalb(NomiSimili);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Errore nel recupero dei suggerimenti: " + ex.Message);

                lbNomiSimili.Items.Clear();
            }
            finally
            {
                
                if (dbConn != null && dbConn.State == ConnectionState.Open)
                {
                    dbConn.Close();
                }
            }
        }

        private void lbNomiSimili_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbNomiSimili.SelectedIndices.Count == 1)
            {
                int NomeSelezionato = lbNomiSimili.SelectedIndex;
                tbGiocatore1.Text = lbNomiSimili.Items[NomeSelezionato].ToString();
            }
        }



    }
}
