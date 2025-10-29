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
    public partial class frmOperador3 : Form
    {
        public frmOperador3()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validação dos campos vazios
            if (txtNr1.Text.Trim() == string.Empty ||
                txtNr2.Text.Trim() == string.Empty ||
                txtNr3.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher todos os campos!");
            }
            else
            {
                double Nr1, Nr2, Nr3, Resultado;

                try
                {
                    // Convertendo o conteúdo dos TextBox para número
                    Nr1 = Convert.ToDouble(txtNr1.Text);
                    Nr2 = Convert.ToDouble(txtNr2.Text);
                    Nr3 = Convert.ToDouble(txtNr3.Text);

                    // Divide o segundo número por 2
                    Resultado = Nr2 / 2;

                    // Exibe também no Label (se quiser)
                    lblResultado.Text = Resultado.ToString();

                    // Verificação se está ENTRE os valores (inclusive)
                    if (Resultado >= Nr1 && Resultado <= Nr3)
                    {
                        MessageBox.Show($"O número {Resultado} está entre o número INICIAL ({Nr1}) e FINAL ({Nr3}).");
                    }
                    else
                    {
                        MessageBox.Show($"O número {Resultado} NÃO está entre o número INICIAL ({Nr1}) e FINAL ({Nr3}).");
                    }
                }
                catch
                {
                    MessageBox.Show("Preencher corretamente os campos (apenas números)!");
                }
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNr1.Clear();
            txtNr2.Clear();
            txtNr3.Clear();
           
        }
    }
}
