using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Logica_de_Programacao.Classes;

namespace Logica_de_Programacao
{
    public partial class frmPooMetodo1 : Form
    {
        public frmPooMetodo1()
        {
            InitializeComponent();
        }

        List<string> lstModelo = new List<string>();
        List<double> lstConsumo = new List<double>();
        List<string> lstClassificacao = new List<string>();

        private void CarregarLista()
        {
            ListmodeloBox.DataSource = null;
            ListmodeloBox.DataSource = lstModelo;

            listconsumoBox.DataSource = null;
            listconsumoBox.DataSource = lstConsumo;

            listclassificacaoBox.DataSource = null;
            listclassificacaoBox.DataSource = lstClassificacao;
        }

        private void Cadastrar(string modelo, double consumo, string classificacao)
        {
            lstModelo.Add(modelo);
            lstConsumo.Add(consumo);
            lstClassificacao.Add(classificacao);
        }
        private bool ValidarCampos()
        {
            bool flag = true;
            if(txtModelo.Text.Trim() == string.Empty || txtDistancia.Text.Trim() == string.Empty|| txtCombustivel.Text.Trim() == string.Empty)
            {
                return false;
            }

            return flag;
        }

        private void LimparCampos()
        {
            txtModelo.Clear();
            txtDistancia.Clear();
            txtCombustivel.Clear();

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                double distancia, combustivel, consumoMedio;
                string modelo, classificacao;
                CalculoVeiculo objCalculo = new CalculoVeiculo();

                try
                {
                    modelo = txtModelo.Text;
                    distancia = Convert.ToDouble(txtDistancia.Text);
                    combustivel = Convert.ToDouble(txtCombustivel.Text);

                    consumoMedio = objCalculo.CalcularConsumoMedio( distancia, combustivel);

                    if (consumoMedio >= 15)
                        classificacao = "Econômico";
                    else if (consumoMedio >= 10)
                        classificacao = "Intermediário";
                    else
                        classificacao = "Gastão";

                    Cadastrar(modelo, consumoMedio, classificacao);
                    CarregarLista();
                    LimparCampos();
                }

                catch
                {
                    MessageBox.Show("Preencha Corretamente os Campos");
                }
            }

        }

    }
}
