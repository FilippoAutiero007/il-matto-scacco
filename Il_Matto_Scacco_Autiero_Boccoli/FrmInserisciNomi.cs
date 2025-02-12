using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO; //Aggiunta per File
using System.Windows.Forms;//Aggiunta per MessageBox


namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmInserisciNomi : Form
    {
        string NomeGiocatore1;
        string NomeGiocatore2;
        int PartiteVinte1;
        int PartiteVinte2;
        public FrmInserisciNomi()
        {
            InitializeComponent();
        }

        private void btsalva_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(tbGiocatore1.Text) &&
                !string.IsNullOrEmpty(tbGiocatore2.Text))
            {
                NomeGiocatore1 = tbGiocatore1.Text;
                NomeGiocatore2 = tbGiocatore2.Text;
                try
                {

                }
                catch (Exception ex)
                {

                    throw;
                }
                PartiteVinte1 = TrovaPartiteVinteGiocatore(NomeGiocatore1);
                PartiteVinte2 = TrovaPartiteVinteGiocatore(NomeGiocatore2);
                ClsScacchieraDL Scacchiera = new ClsScacchieraDL(8, 8);//Per ora li metto così ma dopo deve essere dinamico, forse server una nuova form
                ClsGiocatoreDL Giocatore1 = new ClsGiocatoreDL(NomeGiocatore1, PartiteVinte1, 0);
                ClsGiocatoreDL Giocatore2 = new ClsGiocatoreDL(NomeGiocatore2, PartiteVinte2, 0);
                //FrmSpazioDiGioco frmSpazioDiGioco = new FrmSpazioDiGioco();
                //frmSpazioDiGioco.ShowDialog();
            }
            else
            {

            }
        }

        private int TrovaPartiteVinteGiocatore(string NomeGiocatore)
        {        
            string NomeFile = "ListaGiocatori.txt";
            StreamReader sr = new StreamReader(NomeFile);
            while(!sr.EndOfStream)
            {
                string RigaLetta = sr.ReadLine();
                if(RigaLetta != "")
                {
                    string[] PartiRiga = RigaLetta.Split(',');
                    //PartiRiga[0] == NomeGiocatore
                    //PartiRiga[1] == PartiteVinte
                    if (PartiRiga[0] == NomeGiocatore)
                    {

                    }
                    //Faccio un'altra prova stavolta tolgo gli spazi e rendo tutte le lettere grandi 
                    //così da riconoscere un nome anche se non è stato esattamente riscritto come memorizzato
                    else if (PartiRiga[0].ToUpper().Replace(" ", "") == NomeGiocatore.ToUpper().Replace(" ", ""))
                    {
                        DialogResult dr = MessageBox.Show("Forse intedenvi " + PartiRiga[0] + " ?", "Nome simile trovato", MessageBoxButtons.YesNo);
                        if(dr == DialogResult.Yes)
                        {

                        }
                        else
                        {

                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }
            sr.Close();
            return 0;
        }
    }
}
