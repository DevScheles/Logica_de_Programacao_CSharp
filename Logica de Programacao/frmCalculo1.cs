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
    public partial class frmCalculo1 : System.Windows.Forms.Form
    {
        public frmCalculo1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtNum1.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Numero 1 da Soma");
            }

            else if (txtNum2.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Numero 2 da Soma");
            }

            else if (txtNum3.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Numero 3 da Soma");
            }

            else
            {
                try
                {
                    double numero1, numero2, numero3, resultado;

                    //Variaveis
                    numero1 = Convert.ToDouble(txtNum1.Text);
                    numero2 = Convert.ToDouble(txtNum2.Text);
                    numero3 = Convert.ToDouble(txtNum3.Text);

                    //Resultado
                    resultado = numero1 + numero2 + numero3 / 3;
                    txtResultado.Text = Convert.ToString(resultado);
                }

                catch
                {
                    MessageBox.Show("PReencher corretamente os Campos");
                }


            }
        }
    }
}
