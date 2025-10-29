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
    public partial class frmMetodo2 : Form
    {
        public frmMetodo2()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool flagRetorno = ValidarCampos();

            if (!flagRetorno)
            {
                MessageBox.Show("Preencher todos campos !");
            }

            else
            {
                double Metro, Valor, Resultado;

                Metro = Convert.ToDouble(txtMetro.Text);
                Valor = Convert.ToDouble(txtValor.Text);
                Resultado = CalcularCampos(Valor, Metro);
                // Exibe na label
                lblResultado.Text = Resultado.ToString("C2");
            }
        }

        private bool ValidarCampos()
        {
            bool flag = true;

            if (txtMetro.Text.Trim() == string.Empty || txtValor.Text.Trim() == string.Empty)
            {
                flag = false;
            }
            return flag;
;

        }

        private double CalcularCampos(double Metro, double Valor)
        {
            double resultado;
            resultado = Metro * Valor;
            return resultado;
        }
    }
}
