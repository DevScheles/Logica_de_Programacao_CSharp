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
    public partial class frmOperador4 : Form
    {
        public frmOperador4()
        {
            InitializeComponent();
        }

        private void txtSalario_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmOperador4_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtAumento.Clear();
            txtSalario.Clear();
            txtResultado.Clear();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtAumento.Text.Trim() == string.Empty || txtSalario.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher os campos corretamente");
            }

            else
            {
                double Salario, Aumento, Resultado;

                try
                {
                    Salario = Convert.ToDouble(txtSalario.Text);
                    Aumento = Convert.ToDouble(txtAumento.Text);

                    //resultado
                    Resultado = (Salario * Aumento) / 100;
                    txtResultado.Text = Resultado.ToString("C2");

                    if (Resultado <= 100)
                    {
                        MessageBox.Show("Aumento nivel 1 0 - 100 reais");
                    }

                    else if (Resultado >= 101 & Resultado <= 200)
                    {
                        MessageBox.Show("Aumento nivel 2 101 - 200 reais");
                    }

                    else if (Resultado >= 201 & Resultado <= 300)
                    {
                        MessageBox.Show("Aumento nivel 3 201 - 300 reais");
                    }

                    else if (Resultado >= 301 & Resultado <= 400)
                    {
                        MessageBox.Show("Aumento nivel 4 301 - 400 reais");
                    }

                    else if (Resultado >= 400) 
                    {
                        MessageBox.Show("Aumento nivel 5 400 reais +");
                    }

                }
                catch
                {
                    MessageBox.Show("Preencher corretamente os campos (apenas números)!");
                }
            }
        }
    }
}
