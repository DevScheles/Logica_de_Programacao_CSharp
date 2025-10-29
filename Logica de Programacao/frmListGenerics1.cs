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
    public partial class frmListGenerics1 : Form
    {
        public frmListGenerics1()
        {
            InitializeComponent();
        }

        List<string> lstPratos = new List<string>();

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            string pratos;
            if (txtPratos.Text.Trim() != string.Empty) // Validação para não adicionar vazio
            {
                AdicionarPratos(txtPratos.Text.Trim()); // Adiciona na lista
                CarregarLista(); // Atualiza ListBox
                txtPratos.Clear(); // Limpa campo
                txtPratos.Focus(); // Volta o foco para digitar novamente
            }
            else
            {
                MessageBox.Show("Digite o nome de um prato antes de adicionar!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }

        private void AdicionarPratos(string pratos)
        {
            lstPratos.Add(pratos);
        }

        private void CarregarLista()
        {
            listPratos.DataSource = null;
            listPratos.DataSource = lstPratos;

        }
    }
}
