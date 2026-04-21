using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EDnevnik
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

           
            try
            {
                using (var conn = Konekcija.Povezi())
                {
                    conn.Open();
             
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri konekciji: " + ex.Message);
            }
        }

       private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Osobe forma = new Osobe();
            forma.Show();
            this.Hide();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Upisnica forma = new Upisnica();
            forma.Show();
            this.Hide();
        }

        private void odeljenjeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sifarnik forma = new sifarnik("Odeljenje");
            forma.Show();
            this.Hide();
        }

        private void sMerrToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sifarnik forma = new sifarnik("Smer");
            forma.Show();
            this.Hide();
        }

        private void ocenaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sifarnik forma = new sifarnik("Ocena");
            forma.Show();
            this.Hide();
        }

        private void predmetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sifarnik forma = new sifarnik("Predmet");
            forma.Show();
            this.Hide();
        }

        private void raspodelaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sifarnik forma = new sifarnik("Raspodela");
            forma.Show();
            this.Hide();
        }

        private void skolskagodinaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sifarnik forma = new sifarnik("Skolska_godina");
            forma.Show();
            this.Hide();
        }

        private void Glavna_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        // Designer expects these handlers; implement them to open the corresponding forms.
        private void smerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sifarnik forma = new sifarnik("Smer");
            forma.Show();
            this.Hide();
        }

        private void godinaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sifarnik forma = new sifarnik("Skolska_godina");
            forma.Show();
            this.Hide();
        }

        private void upisnicaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Osobe forma = new Osobe();
            forma.Show();
            this.Hide();
        }

        private void upisnicaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Upisnica forma = new Upisnica();
            forma.Show();
            this.Hide();
        }
    }
}
