using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PasticceriaGourmet
{
    public partial class Form1 : Form
    {
        Dictionary<string, List<string>> ricette =
            new Dictionary<string, List<string>>();

        List<string> dispensa =
            new List<string>();

        List<string> carrello =
            new List<string>();

        public Form1()
        {
            InitializeComponent();

            CaricaDati();
            MostraDolci();
        }

        void CaricaDati()
        {
            // DISPENSA
            dispensa.Add("uova");
            dispensa.Add("mascarpone");
            dispensa.Add("farina");
            dispensa.Add("burro");
            dispensa.Add("cioccolato");

            // RICETTE

            ricette.Add(
                "Tiramisù Classico",
                new List<string>()
                {
                    "zucchero",
                    "uova",
                    "biscotti",
                    "mascarpone",
                    "caffè"
                });

            ricette.Add(
                "Cannolo Siciliano",
                new List<string>()
                {
                    "ricotta",
                    "farina",
                    "zucchero",
                    "cioccolato"
                });

            ricette.Add(
                "Torta Sacher",
                new List<string>()
                {
                    "cioccolato",
                    "uova",
                    "farina",
                    "burro",
                    "zucchero"
                });

            ricette.Add(
                "Cheesecake New York",
                new List<string>()
                {
                    "formaggio spalmabile",
                    "biscotti",
                    "burro",
                    "zucchero"
                });
        }

        void MostraDolci()
        {
            foreach (var dolce in ricette.Keys)
            {
                ListaDolci.Items.Add(dolce);
            }
        }

        private void btnAggiungi_Click(object sender, EventArgs e)
        {
            if (ListaDolci.SelectedItem != null)
            {
                string dolce =
                    ListaDolci.SelectedItem.ToString();

                carrello.Add(dolce);

                ListaCarrello.Items.Add(dolce);
            }
        }

        private void btnGenera_Click(object sender, EventArgs e)
        {
            ListaSpesa.Items.Clear();

            List<string> listaSpesa =
                new List<string>();

            string scontrino =
                "===== SCONTRINO =====\r\n\r\n";

            foreach (string dolce in carrello)
            {
                scontrino += "- " + dolce + "\r\n";

                List<string> ingredienti =
                    ricette[dolce];

                foreach (string ingrediente in ingredienti)
                {
                    if (!dispensa.Contains(ingrediente)
                        && !listaSpesa.Contains(ingrediente))
                    {
                        listaSpesa.Add(ingrediente);
                    }
                }
            }

            scontrino +=
                "\r\n===== LISTA SPESA =====\r\n\r\n";

            if (listaSpesa.Count > 0)
            {
                foreach (string ingrediente in listaSpesa)
                {
                    ListaSpesa.Items.Add(ingrediente);

                    scontrino +=
                        "- " + ingrediente + "\r\n";
                }
            }
            else
            {
                scontrino +=
                    "Niente da comprare";
            }

            TestoScontrino.Text = scontrino;

            File.WriteAllText(
                "scontrino.txt",
                scontrino);

            MessageBox.Show(
                "Scontrino salvato!");
        }

        private void BottoneAggiungi_Click(object sender, EventArgs e)
        {

        }
    }
}