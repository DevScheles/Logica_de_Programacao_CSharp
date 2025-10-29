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
    public partial class frmOperador1 : Form
    {
        public frmOperador1()
        {
            InitializeComponent();
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTerNum_Click(object sender, EventArgs e)
        {

        }

        private void frmOperador1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtPriNum.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo do Primeiro número");
                txtPriNum.Focus();
                txtPriNum.Clear();

            }

            else if (txtSegNum.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo do Segundo número");
                txtSegNum.Focus();
                txtSegNum.Clear();

            }

            else if (txtTerNum.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo do Terceiro número");
                txtTerNum.Focus();
                txtTerNum.Clear();

            }

            else if (txtQuaNum.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo do Quarto número");
                txtQuaNum.Focus();
                txtQuaNum.Clear();

            }

            else if (txtQuiNum.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo do Quinto número");
                txtQuiNum.Focus();
                txtQuiNum.Clear();

            }

            else
            {
                try
                {
                    double N1, N2, N3, N4, N5, Resultado;

                    N1 = Convert.ToDouble(txtPriNum.Text);
                    N2 = Convert.ToDouble(txtSegNum.Text);
                    N3 = Convert.ToDouble(txtTerNum.Text);
                    N4 = Convert.ToDouble(txtQuaNum.Text);
                    N5 = Convert.ToDouble(txtQuiNum.Text);

                    Resultado = (N1 * N2) + (N3 * N4 * N5);
                    lblResultado.Text = Resultado.ToString("C2");

                    if (Resultado > 100)
                    {
                        MessageBox.Show("Numero acima de 100");
                    }

                    else if (Resultado < 100)
                    {
                        MessageBox.Show("Numero abaixo de 100");
                    }
                    else if (Resultado == 100)
                    {
                        MessageBox.Show("Numero igual a 100");
                    }
                }

                catch
                {
                    MessageBox.Show("Preenhcer corretamente os campos");
                }
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtPriNum.Clear();
            txtSegNum.Clear();
            txtTerNum.Clear();
            txtQuaNum.Clear();
            txtQuiNum.Clear();
        }
    }
}
           
                    