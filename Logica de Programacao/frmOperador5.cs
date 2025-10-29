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
    public partial class frmOperador5 : Form
    {
        public frmOperador5()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtPeso.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo PESO");
                txtPeso.Focus();
                txtPeso.Clear();

            }

            else if (txtAltura.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo ALTURA");
                txtAltura.Focus();
                txtAltura.Clear();

            }

            else
            {
                double peso, altura, resultado;

                try
                {
                    peso = Convert.ToDouble(txtPeso.Text);
                    altura = Convert.ToDouble(txtAltura.Text);

                    if (peso <= 0 || altura <= 0)
                    {
                        MessageBox.Show("Campo Peso e Altura não podem ser igual ou menor que 0");
                    }

                    resultado = peso / (altura * altura);

                    if (resultado >= 0 && resultado < 21)
                    {
                        picImagem.Image = (Image)Properties.Resources.ResourceManager.GetObject("imcAbaixo");
                        label1.Text = "Magro";
                    }

                    else if (resultado >= 21 && resultado < 26)
                    {
                        picImagem.Image = (Image)Properties.Resources.ResourceManager.GetObject("imcIdeal");
                        label1.Text = "Peso Ideal";
                    }

                    else if (resultado >= 26 && resultado <= 30)
                    {
                        picImagem.Image = (Image)Properties.Resources.ResourceManager.GetObject("imcObeso");
                        label1.Text = "Obeso";
                    }

                    else if (resultado > 30)
                    {
                        picImagem.Image = (Image)Properties.Resources.ResourceManager.GetObject("imcObeso2");
                        label1.Text = "Muito Obeso";
                    }
                    lblImc.Text = resultado.ToString("F2");
                }

                catch
                {
                    MessageBox.Show("Digite apenas números válidos!");
                }
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtAltura.Clear();
            txtPeso.Clear();
        }
    }
}
