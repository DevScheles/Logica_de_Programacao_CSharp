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
    public partial class frmEnum3 : Form
    {
        public frmEnum3()
        {
            InitializeComponent();
        }

        private enum TipoPagamento
        {
            Credito,
            Debito,
            Pix,
            Boleto

        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtValor.Text))
            {
                MessageBox.Show("Digite o valor do produto!");
                return false;
            }

            if (!rbCredito.Checked && !rbDebito.Checked && !rbPix.Checked && !rbBoleto.Checked)
            {
                MessageBox.Show("Selecione uma forma de pagamento!");
                return false;
            }

            return true;
        }


        private double CalcularValor(double valor, TipoPagamento tipopagamento)
        {
            double resultado = 0;

            switch (tipopagamento)
            {
                case TipoPagamento.Credito:
                    resultado = valor - (valor * 1.5) / 100; // desconto de 1,5%
                    break;

                case TipoPagamento.Debito:
                    resultado = valor - (valor * 2.5) / 100; //desconto de 2,5%
                    break;

                case TipoPagamento.Pix:
                    resultado = valor - (valor * 5) / 100; //desconto de 5%
                    break;

                case TipoPagamento.Boleto:
                    resultado = valor - (valor * 4) / 100; //desconto de 4%
                    break;

                default:
                    resultado = valor;
                    break;
            }

            return resultado;
        }

        private void MostrarResultado()
        {

            try
            {
                double valor, resultadoFinal = 0;

                valor = Convert.ToDouble(txtValor.Text);

                if (rbCredito.Checked)
                {
                    resultadoFinal = CalcularValor(valor, TipoPagamento.Credito);
                }

                else if (rbDebito.Checked)
                {
                    resultadoFinal = CalcularValor(valor, TipoPagamento.Debito);

                }

                else if (rbPix.Checked)
                {
                    resultadoFinal = CalcularValor(valor, TipoPagamento.Pix);

                }

                else if (rbBoleto.Checked)
                {
                    resultadoFinal = CalcularValor(valor, TipoPagamento.Boleto);

                }
                lblResultado.Text = resultadoFinal.ToString("C2");

            }
            catch
            {
                MessageBox.Show("Preencher corretamente!");

            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                MostrarResultado();
            }
        }
    }
}

