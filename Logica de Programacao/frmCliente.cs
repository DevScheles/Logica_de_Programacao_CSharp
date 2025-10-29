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
    public partial class frmCliente : Form
    {
        public frmCliente()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                string nome, rua, bairro, cep;

                nome = txtNome.Text;
                rua = txtRua.Text;
                bairro = txtBairro.Text;
                cep = txtCep.Text;

                Cadastrar(nome, rua, bairro, cep);
            }
        }

        private bool ValidarCampos()
        {
            bool flag = true;

            if(txtNome.Text.Trim() == string.Empty || txtRua.Text.Trim() == string.Empty || txtBairro.Text.Trim() == string.Empty || txtCep.Text.Trim() == string.Empty)
            {
                flag = false;
                MessageBox.Show("Preencher todos os campos corretamente!");
            }

            flag = true;

            return flag;
        }

        private void Cadastrar(string nome, string rua, string bairro, string cep)
        {
            Cliente objCliente = new Cliente(nome, rua, bairro, cep);
           
            MessageBox.Show($"Nome: {objCliente.Nome}\nRua: {objCliente.Rua}\nBairro: {objCliente.Cep}");
        }
    }
}
