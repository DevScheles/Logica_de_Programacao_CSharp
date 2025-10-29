using System;
using System.Drawing;
using System.Windows.Forms;

namespace Logica_de_Programacao
{
    public partial class frmEnum1 : Form
    {
        public frmEnum1()
        {
            InitializeComponent();
        }

        // Enum para representar as cores
        private enum Cor
        {
            Verde,
            Amarelo,
            Vermelho
        }

        private void frmEnum1_Load(object sender, EventArgs e)
        {
            // Popula a ComboBox com as opções
            cmbCores.Items.Add("Verde");
            cmbCores.Items.Add("Amarelo");
            cmbCores.Items.Add("Vermelho");
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                int tempoInicial = int.Parse(txtTempo.Text);
                Cor corSelecionada = (Cor)cmbCores.SelectedIndex;

                int tempoFinal = CalcularTempoTotal(corSelecionada, tempoInicial);

                ExibirResultado(tempoFinal);
            }
        }

        // ------ SEUS MÉTODOS AJUSTADOS ------

        private bool ValidarCampos()
        {
            bool flag = true;

            // Valida tempo
            if (txtTempo.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o tempo inicial!");
                flag = false;
            }
            else if (!int.TryParse(txtTempo.Text, out _))
            {
                MessageBox.Show("Digite um valor numérico válido!");
                flag = false;
            }

            // Valida cor
            if (cmbCores.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione uma cor!");
                flag = false;
            }

            return flag;
        }

        private int CalcularTempoTotal(Cor cor, int tempoInicial)
        {
            int resultado = tempoInicial;

            switch (cor)
            {
                case Cor.Verde:
                    resultado += 12;
                    break;
                case Cor.Amarelo:
                    resultado += 16;
                    break;
                case Cor.Vermelho:
                    resultado += 42;
                    break;
            }

            return resultado;
        }

        private void ExibirResultado(int tempoFinal)
        {
            MessageBox.Show("O tempo total é: " + tempoFinal + " minutos.");
        }
    }
}
