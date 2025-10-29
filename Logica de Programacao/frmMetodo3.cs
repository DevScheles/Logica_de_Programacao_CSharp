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
    public partial class frmMetodo3 : Form
    {
        public frmMetodo3()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmMetodo3_Load(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        #region
        private bool ValidarCampos()
        {
            bool flag = true;

            if (txtProduto1.Text.Trim() == string.Empty ||
                txtProduto2.Text.Trim() == string.Empty ||
                txtProduto3.Text.Trim() == string.Empty ||
                txtProduto4.Text.Trim() == string.Empty ||
                txtProduto5.Text.Trim() == string.Empty ||
                txtQtd1.Text.Trim() == string.Empty ||
                txtQtd1.Text.Trim() == string.Empty ||
                txtQtd2.Text.Trim() == string.Empty ||
                txtQtd3.Text.Trim() == string.Empty ||
                txtQtd4.Text.Trim() == string.Empty ||
                txtQtd5.Text.Trim() == string.Empty ||
                txtValor1.Text.Trim() == string.Empty ||
                txtValor2.Text.Trim() == string.Empty ||
                txtValor3.Text.Trim() == string.Empty ||
                txtValor4.Text.Trim() == string.Empty ||
                txtValor5.Text.Trim() == string.Empty)

            {
                //Se algum campo estiver vazio ira aparecer um erro na messagebox
                MessageBox.Show("Preencher todos o campos corretamente");
            }
            return flag;
        }


        #endregion
            //Metodo para calcular o Total de um Item
        private double Calcular(double quantidade, double valorUnitario)
        {
            return quantidade * valorUnitario;
        }

        // Botão Para Calcular os Campos

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                // Calcula cada item
                double item1 = Calcular(Convert.ToDouble(txtQtd1.Text), Convert.ToDouble(txtValor1.Text));
                double item2 = Calcular(Convert.ToDouble(txtQtd2.Text), Convert.ToDouble(txtValor2.Text));
                double item3 = Calcular(Convert.ToDouble(txtQtd3.Text), Convert.ToDouble(txtValor3.Text));
                double item4 = Calcular(Convert.ToDouble(txtQtd4.Text), Convert.ToDouble(txtValor4.Text));
                double item5 = Calcular(Convert.ToDouble(txtQtd5.Text), Convert.ToDouble(txtValor5.Text));

                // Soma total
                double totalCompra = item1 + item2 + item3 + item4 + item5;

                // Exibe resultado
                MessageBox.Show(
                    $"Produto 1: {txtProduto1.Text} - Total: {item1:C}\n" +
                    $"Produto 2: {txtProduto2.Text} - Total: {item2:C}\n" +
                    $"Produto 3: {txtProduto3.Text} - Total: {item3:C}\n" +
                    $"Produto 4: {txtProduto4.Text} - Total: {item4:C}\n" +
                    $"Produto 5: {txtProduto5.Text} - Total: {item5:C}\n\n" +
                    $"TOTAL DA COMPRA: {totalCompra:C}",
                    "Resultado da Compra",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        //Botão para Limpar os Campos

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtProduto1.Clear();
            txtProduto2.Clear();
            txtProduto3.Clear();
            txtProduto4.Clear();
            txtProduto5.Clear();

            txtQtd1.Clear();
            txtQtd2.Clear();
            txtQtd3.Clear();
            txtQtd4.Clear();
            txtQtd5.Clear();

            txtValor1.Clear();
            txtValor2.Clear();
            txtValor3.Clear();
            txtValor4.Clear();
            txtValor5.Clear();

            txtProduto1.Focus(); // volta o cursor pro primeiro campo
        }
    }

}

