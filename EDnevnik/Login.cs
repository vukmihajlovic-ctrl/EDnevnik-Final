using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EDnevnik
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("email i password ne mogu biti prazni");
            }
            else
            {
                try
                {
                    using (var veza = Konekcija.Povezi())
                    using (var naredba = new SqlCommand("SELECT * FROM osoba WHERE email=@username", veza))
                    {
                        naredba.Parameters.AddWithValue("@username", textBox1.Text);

                        using (var da = new SqlDataAdapter(naredba))
                        {
                            var tabela = new DataTable();
                            da.Fill(tabela);
                            int count = tabela.Rows.Count;

                            if (count == 1)
                            {
                                var pass = tabela.Rows[0]["pass"]?.ToString();
                                if (string.Equals(pass, textBox2.Text))
                                {
                                    MessageBox.Show("Login Successful!");
                                    int prava = 0;
                                    int.TryParse(tabela.Rows[0]["uloga"]?.ToString(), out prava);
                                  
                                    Session.Role = prava;
                                    this.DialogResult = DialogResult.OK;
                                    this.Close();
                                }
                                else
                                {
                                    MessageBox.Show("Pogresna lozinka");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Taj email ne postoji");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Greška pri konekciji: " + ex.Message);
                }
            }
        }
    }
}
