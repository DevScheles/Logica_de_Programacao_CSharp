using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logica_de_Programacao
{
    public partial class frmFormulario2 : System.Windows.Forms.Form
    {
        public frmFormulario2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (txtJog1.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo do 1º Jogador");
            }

            else if (txtJog2.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo do 2º Jogador");
            }

            else if (txtJog3.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo do 3º Jogador");
            }

            else if (txtTecnico.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo do Técnico");
            }

            else if (txtCapitao.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo do Capitão");
            }

            else
            {
                string Jogador1 = txtJog1.Text;
                string Jogador2 = txtJog2.Text;
                string Jogador3 = txtJog3.Text;
                string Técnico = txtTecnico.Text;
                string Capitão = txtCapitao.Text;


                MessageBox.Show($"1º Jogador : {Jogador1}\n2º Jogador : {Jogador2}\n3ºJogador : {Jogador3}\nTécnico : {Técnico}\n Capitão : {Capitão}");
            }
        }
    }
}
