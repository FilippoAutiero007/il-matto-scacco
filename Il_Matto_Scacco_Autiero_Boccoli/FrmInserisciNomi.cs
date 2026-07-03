using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using MySqlConnector;
using System.Windows.Forms;//Aggiunta per MessageBox


namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmInserisciNomi : Form
    {
        MySqlConnection dbConn;
        string _modalita;
        string NomeGiocatore1;
        string NomeGiocatore2;


        public FrmInserisciNomi()
        {
            InitializeComponent();
            _modalita = "Classica";
        }

        public FrmInserisciNomi(string modalita) : this()
        {
            _modalita = modalita;
        }

        private void btsalva_Click(object sender, EventArgs e)
        {            
            if (!string.IsNullOrEmpty(tbGiocatore1.Text) && !string.IsNullOrEmpty(tbGiocatore2.Text))
            {
                NomeGiocatore1 = tbGiocatore1.Text.Trim();
                NomeGiocatore2 = tbGiocatore2.Text.Trim();

                ClsScacchieraDL Scacchiera = new ClsScacchieraDL(8, 8); // per ora fisso
                ClsGiocatoreDL Giocatore1 = new ClsGiocatoreDL(NomeGiocatore1, 0, 0);
                ClsGiocatoreDL Giocatore2 = new ClsGiocatoreDL(NomeGiocatore2, 0, 0);
                ClsPartitaDL Partita = new ClsPartitaDL(Giocatore1, Giocatore2, Scacchiera);
                //Salvataggio su DB
                try
                {
                    dbConn = new MySqlConnection(Program.StringaConn);
                    dbConn.Open();

                    int idScacchiera = Program.SalvaScacchiera(Scacchiera, dbConn);                    
                    Program.SalvaGiocatori(ref Giocatore1, ref Giocatore2, dbConn, out int idGiocatore1, out int idGiocatore2);
                    Program.SalvaCaselle(Scacchiera, dbConn, idScacchiera, idGiocatore1, idGiocatore2);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Errore durante il salvataggio dei giocatori: " + ex.Message);
                }
                finally
                {
                    dbConn.Close();
                }
                FrmSpazioDiGioco frmSpazioDiGioco = new FrmSpazioDiGioco(Partita, _modalita);
                frmSpazioDiGioco.ShowDialog();
            }
            else
            {
                MessageBox.Show("Inserisci i nomi di entrambi i giocatori.");
                this.DialogResult = DialogResult.None;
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
        /// Riconosce quanto 2 parole siano simili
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
            }

            //List<string> NomiSimili = new List<string>();

            //try
            //{
                
            //    if (dbConn == null)
            //    {
            //        dbConn = new MySqlConnection(Properties.Settings.Default.DbConnStr);
            //    }

            //    // Se la connessione è chiusa, la apro
            //    if (dbConn.State != ConnectionState.Open)
            //    {
            //        dbConn.Open();
            //    }

            //    // Query per ottenere tutti i nomi dei giocatori dal database
            //    string query = "SELECT DISTINCT giocatoreNome FROM muove";
            //    MySqlCommand cmd = new MySqlCommand(query, dbConn);

            //    // Utilizzo di MySqlDataAdapter e DataTable per recuperare i risultati
            //    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            //    DataTable dataTable = new DataTable();
            //    adapter.Fill(dataTable);

            //    foreach (DataRow row in dataTable.Rows)
            //    {
            //        string nomeLetto = row["giocatoreNome"].ToString();

            //        // Calcola la distanza tra il nome digitato e quello dal database
            //        int operazioni = CalcolaDistanza(tbGiocatore1.Text, nomeLetto);

            //        // Se la distanza è piccola (entro 3 operazioni), aggiungilo ai suggerimenti
            //        if (operazioni <= 3)
            //        {
            //            NomiSimili.Add(nomeLetto);
            //        }
            //    }

            //    // Popola il listbox con i nomi simili
            //    Popolalb(NomiSimili);
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("Errore nel recupero dei suggerimenti: " + ex.Message);

            //    lbNomiSimili.Items.Clear();
            //}
            //finally
            //{
                
            //    if (dbConn != null && dbConn.State == ConnectionState.Open)
            //    {
            //        dbConn.Close();
            //    }
            //}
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
