using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Il_Matto_Scacco_Autiero_Boccoli
{
    public partial class FrmClassifica : Form
    {
        public FrmClassifica()
        {
            InitializeComponent();
            this.Load += FrmClassifica_Load;
        }

        private void FrmClassifica_Load(object sender, EventArgs e)
        {
            CaricaClassifica();
        }

        private void CaricaClassifica()
        {
            string filePath = "PartiteFatte.txt";
            if (!File.Exists(filePath))
                return;

            Dictionary<string, int> vittorie = new Dictionary<string, int>();
            string[] righe = File.ReadAllLines(filePath);

            foreach (string riga in righe)
            {
                if (string.IsNullOrEmpty(riga))
                    continue;

                string[] parti = riga.Split(',');
                if (parti.Length >= 4)
                {
                    string vincitore = parti[3];
                    if (!string.IsNullOrEmpty(vincitore))
                    {
                        if (vittorie.ContainsKey(vincitore))
                            vittorie[vincitore]++;
                        else
                            vittorie[vincitore] = 1;
                    }
                }
            }

            var ordinata = vittorie.OrderByDescending(kvp => kvp.Value);

            listView1.Items.Clear();
            foreach (var kvp in ordinata)
            {
                ListViewItem item = new ListViewItem(kvp.Key);
                item.SubItems.Add(kvp.Value.ToString());
                listView1.Items.Add(item);
            }
        }
    }
}
