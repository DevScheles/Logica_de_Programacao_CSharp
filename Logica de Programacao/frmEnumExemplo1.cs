using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logica_de_Programacao
{
    public partial class frmEnumExemplo1 : Form
    {
        public frmEnumExemplo1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private enum TipoCalculo
        {
            Desconto,
            Aumento
        }

        private double CalcularValor(double valor, double porcentagem, TipoCalculo tipoCalculo)
        {
            double resultado = 0;

            switch (tipoCalculo)
            {
                case TipoCalculo.Aumento:
                    resultado = valor + (valor * porcentagem) / 100;
                    break;

                case TipoCalculo.Desconto:
                    resultado = valor - (valor * porcentagem) / 100;
                    break;


            }

                return resultado;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            MostrarResultado();
        }

        private bool ValidarCampos()
        {
            bool flag = true;

            if(txtPercentual.Text.Trim() == string.Empty || txtValor.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher os campos para calculo!");
                flag = false;

            }

            if(!rbAumento.Checked && rbDesconto.Checked)
            {
                MessageBox.Show("Escolher uma das opções!");
                flag = false;
                  
            }
            return flag;
        }

        private void MostrarResultado()
        {

            try
            {
                double valor, porcentagem, resultadoFinal = 0;

                valor = Convert.ToDouble(txtValor.Text);
                porcentagem = Convert.ToDouble(txtPercentual.Text);

                if (rbAumento.Checked)
                {
                    resultadoFinal = CalcularValor(valor, porcentagem, TipoCalculo.Aumento);
                }

                else if (rbDesconto.Checked)
                {
                    resultadoFinal = CalcularValor(valor, porcentagem, TipoCalculo.Desconto);

                }
                lblResultado.Text = resultadoFinal.ToString("C2");
            }
            catch 
            {
                MessageBox.Show("Preencher corretamente!");
               
            }
            
        }

      
    }
}
