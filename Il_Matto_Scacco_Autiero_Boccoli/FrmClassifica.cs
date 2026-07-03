using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmClassifica : Form
    {
        public FrmClassifica()
        {
            InitializeComponent();
            CaricaClassifica();
        }

        private void CaricaClassifica()
        {
            try
            {
                using (MySqlConnection dbConn = new MySqlConnection(Program.StringaConn))
                {
                    dbConn.Open();
                    string query = "SELECT Nome, Partite_Vinte FROM giocatore ORDER BY Partite_Vinte DESC";
                    MySqlCommand cmd = new MySqlCommand(query, dbConn);
                    MySqlDataReader dr = cmd.ExecuteReader();

                    listView1.Items.Clear();
                    while (dr.Read())
                    {
                        string nome = dr["Nome"].ToString();
                        string partiteVinte = dr["Partite_Vinte"].ToString();
                        ListViewItem item = new ListViewItem(nome);
                        item.SubItems.Add(partiteVinte);
                        listView1.Items.Add(item);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore nel caricamento della classifica: " + ex.Message);
            }
        }
    }
}
