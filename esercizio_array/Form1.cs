using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace esercizio_array
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_nomi_Click(object sender, EventArgs e)
        {
            string[] nomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
            string[] conti = { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };

            for (int i = 0; i < nomi.Length; i++)
            {
                lst_nomi.Items.Add(nomi[i]);
                lst_conti.Items.Add(conti[i]);
                lst_saldi.Items.Add(saldi[i]);
            }
            btn_nomi.Enabled = false;
        }

       

        private void btn_persaldo_Click(object sender, EventArgs e)
        {
            string[] nomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
            string[] conti = { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            string  conto = txt_conto.Text;
            bool trovato = false;
            int i = 0;
            while (i < 7 && !trovato)
            {
                if (conti[i] == conto)
                {
                    trovato = true;
                }
                else
                {
                    i++;
                }
               
            }
            if (trovato)
            {
                lbl_nomisaldo.Text = ("persona: " + nomi[i] + "\nsaldo: " + saldi[i]);
            }
            else
            {
                MessageBox.Show("numero di conto non valido");
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            string[] nomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
            string[] conti = { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            string persona = txt_nome.Text;
            bool trovato = false;
            int i = 0;
            while (i < 7 && !trovato)
            {
                if (nomi[i] == persona)
                {
                    trovato = true;
                }
                else
                {
                    i++;
                }

            }
            if (trovato)
            {
                lbl_contosaldo.Text = ("conto: " + conti[i] + "\nsaldo: " + saldi[i]);
            }
            else
            {
                MessageBox.Show("nome e cognome della persona non valido");
            }
        }

        private void btn_neg_Click(object sender, EventArgs e)
        {
            string[] nomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            lbl_neg.Text = "persone: ";

            for ( int i = 0; i < saldi.Length; i++)
            {
                if (saldi[i] < 0)
                {
                    lbl_neg.Text += "\n" + nomi[i];
                }
            }

        }

        private void btn_max_Click(object sender, EventArgs e)
        {
            string[] nomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            int max = 0;
     

            for ( int i = 0; i < saldi.Length; i++)
            {
                if (i == 0)
                {
                    max = saldi[i];
                }
                else if (saldi[i] > max)
                {
                    max = saldi[i];
                    lbl_max.Text = "persona: \n" + nomi[i];
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            int tot = 0;
            double media;
            for ( int i = 0; i < saldi.Length; i++)
            {
                tot = tot + saldi[i];
            }
            media = tot / saldi.Length;
            lbl_media.Text ="media: " + media.ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string[] nomi = { "Rossi", "Bianchi", "Belli", "Dotti", "Merli", "Zeri", "Botti" };
            string[] conti = { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            int n = saldi.Length;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (saldi[i] > saldi[j])
                    {
                        
                        int tempSaldo = saldi[i];
                        saldi[i] = saldi[j];
                        saldi[j] = tempSaldo;

                       
                        string tempNome = nomi[i];
                        nomi[i] = nomi[j];
                        nomi[j] = tempNome;

                      
                        string tempConto = conti[i];
                        conti[i] = conti[j];
                        conti[j] = tempConto;
                    }
                }
            }

            
            lbl_crescente.Text = "";

            for (int i = 0; i < n; i++)
            {
                lbl_crescente.Text += nomi[i] + "\n";
            }
        }

        private void btn_su_Click(object sender, EventArgs e)
        {
            if (lst_nomi.SelectedIndex > 0)
            {
                lst_nomi.SelectedIndex--;
            }
        }

        private void btn_giu_Click(object sender, EventArgs e)
        {
            if (lst_nomi.SelectedIndex < lst_nomi.Items.Count - 1)
            {
                lst_nomi.SelectedIndex++;
            }
        }

        private void btn_conferma_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int indice = lst_nomi.SelectedIndex;

            // Controlla che ci sia una riga selezionata e che la TextBox non sia vuota
            if (indice == -1)
            {
                MessageBox.Show("Seleziona prima un cliente dalla lista!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_nuovonome.Text))
            {
                MessageBox.Show("Inserisci un nome valido!");
                return;
            }

            // 1. Genera un conto casuale di 5 cifre (da 00000 a 99999)
            // .ToString("D5") aggiunge gli zeri davanti se il numero è minore di 10000 (es. 342 -> "00342")
            string nuovoConto = rnd.Next(0, 100000).ToString("D5");

            // 2. Genera un saldo casuale (esempio: tra -5000 e +50000)
            int nuovoSaldo = rnd.Next(-5000, 50001);

            // 3. Aggiorna tutte e tre le ListBox alla stessa posizione (indice)
            lst_nomi.Items[indice] = txt_nuovonome.Text;
            lst_conti.Items[indice] = nuovoConto;
            lst_saldi.Items[indice] = nuovoSaldo.ToString();
        }

        private void lst_nomi_SelectedIndexChanged(object sender, EventArgs e)
        {
            int indice = lst_nomi.SelectedIndex;

            // Controlla che ci sia effettivamente una riga selezionata
            if (indice != -1)
            {
                // Seleziona la stessa riga anche nelle altre due ListBox
                lst_conti.SelectedIndex = indice;
                lst_saldi.SelectedIndex = indice;

               
            }
        }
    }
    }

