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
    public partial class frmFormulario1 : System.Windows.Forms.Form
    {
        public frmFormulario1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblProduto_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            if (txtProduto.Text.Trim() == "")
            {
                MessageBox.Show("Preencher o campo PRODUTO");
            }

            else if (txtCompra.Text.Trim() == "")
            {
                MessageBox.Show("Preencher o campo COMPRA");
            }

            else if (txtVenda.Text.Trim() == "")
            {
                MessageBox.Show("Preencher o campo VENDA");
            }

            else if (txtDescricao.Text.Trim() == "")
            {
                MessageBox.Show(" Preencher o campo DESCRIÇÂO");
            }

            else
            {
                string produto = txtProduto.Text;
                string compra = txtCompra.Text;
                string venda = txtVenda.Text;
                string descricao = txtDescricao.Text;

                MessageBox.Show($"Produto: {produto}\nValor da Compra: {compra}\nValor da Venda: {venda}\nDescrição: {descricao}",
                   "Informações do Produto");
            }
        }
    }
}
