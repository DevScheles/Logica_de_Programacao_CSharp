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
    public partial class frmEnum4 : Form
    {
        public frmEnum4()
        {
            InitializeComponent();
        }

        private enum TipoVeiculos
        {
            Carro,
            Moto,
            Caminhao,
            Onibus
        }

        private bool ValidarCampos()
        {
            if (cmbVeiculos.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um tipo de veículo!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtDias.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Informe quantos dias ficará com o veículo!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!double.TryParse(txtDias.Text, out _))
            {
                MessageBox.Show("Digite um número válido de dias!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private double CalcularValor(double dias, TipoVeiculos tipo)
        {
            double resultado = 0;

            switch (tipo)
            {
                case TipoVeiculos.Carro:
                    resultado = dias * 35; // diária do carro
                    break;

                case TipoVeiculos.Moto:
                    resultado = dias * 25; // diária da moto
                    break;

                case TipoVeiculos.Caminhao:
                    resultado = dias * 60; // diária do caminhão
                    break;

                case TipoVeiculos.Onibus:
                    resultado = dias * 70; // diária do ônibus
                    break;
            }

            return resultado;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            double dias = Convert.ToDouble(txtDias.Text);
            TipoVeiculos tipo = (TipoVeiculos)cmbVeiculos.SelectedIndex;

            double total = CalcularValor(dias, tipo);
            lblResultado.Text = $"Valor total do aluguel: R$ {total:F2}";
        }
    }
}
    

