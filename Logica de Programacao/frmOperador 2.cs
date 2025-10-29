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
    public partial class frmOperador_2 : Form
    {
        public frmOperador_2()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtNr1.Text.Trim() == string.Empty || txtNr2.Text.Trim() == string.Empty || txtNr3.Text.Trim() == string.Empty ||
                txtNr4.Text.Trim() == string.Empty || txtNr5.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher todos os campos!");

            }


            else
            {
                double Nr1, Nr2, Nr3, Nr4, Nr5, Resultado;

                try
                {
                    Nr1 = Convert.ToDouble(txtNr1.Text);
                    Nr2 = Convert.ToDouble(txtNr2.Text);
                    Nr3 = Convert.ToDouble(txtNr3.Text);
                    Nr4 = Convert.ToDouble(txtNr4.Text);
                    Nr5 = Convert.ToDouble(txtNr5.Text);
                    Resultado = (Nr1 * Nr2) + (Nr3 * Nr4 * Nr5);
                    lblRes.Text = Resultado.ToString("C2");

                    if (Resultado > 100)
                    {
                        MessageBox.Show("O Resultado é maior que 100");
                    }
                    if (Resultado < 100)
                    {
                        MessageBox.Show("O Resultado é menor que 100");
                    }
                    if (Resultado == 100)
                    {
                        MessageBox.Show("O Resultado é Igual há 100");
                    }
                }

                catch
                {
                    MessageBox.Show("Preencher corretamente os campos");
                }
            }
        }

        private void frmOperador_2_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
