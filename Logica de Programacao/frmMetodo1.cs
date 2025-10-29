using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logica_de_Programacao
{
    public partial class frmMetodo1 : Form
    {
        public frmMetodo1()
        {
            InitializeComponent();
        }

        private void frmMetodo1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //- 1 Validar os campos
            bool flagRetorno = ValidarCampos();

            if(!flagRetorno)
            {
                MessageBox.Show("Preencher todos campos !");
            }

            else
            {
                double Numero1, Numero2, Numero3,Numero4,Numero5, somaTres, Resultado;
                    
                  Numero1 =  Convert.ToDouble(txtNr1.Text);
                  Numero2 =  Convert.ToDouble(txtNr2.Text);
                  Numero3 =  Convert.ToDouble(txtNr3.Text);
                  Numero4 = Convert.ToDouble(txtNr4.Text);
                  Numero5 = Convert.ToDouble(txtNr5.Text);

                // 3 - Chamar método que calcula a soma dos 3 primeiros
                 somaTres = CalcularCampos(Numero1, Numero2, Numero3);


                Resultado = MultiplicarCampos(somaTres, Numero4, Numero5);
                txtResultado.Text = Convert.ToString(Resultado);
            }
            //- 2 Calcular os campos
        }

        private bool ValidarCampos()
        {
            bool flag = true;

            if(txtNr1.Text.Trim() == string.Empty || txtNr2.Text.Trim() == string.Empty || 
               txtNr3.Text.Trim() == string.Empty || txtNr4.Text.Trim() == string.Empty|| txtNr5.Text.Trim() == string.Empty)
            {
                flag = false;
            }
            return flag;

            
        }

        private double CalcularCampos(double Nr1, double Nr2, double Nr3)
        {
            double resultado; 
            resultado = Nr1 + Nr2 + Nr3;
            
            return resultado;
        }

        private double MultiplicarCampos(double somaTres, double Nr4, double Nr5)
        {
            double resultado = somaTres * Nr4 * Nr5;
            return resultado;
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNr1.Clear();
            txtNr2.Clear();
            txtNr3.Clear();
            txtNr4.Clear();
            txtNr5.Clear();
        }
    }
}
