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
    public partial class frmListaExemplo2 : Form
    {
        public frmListaExemplo2()
        {
            InitializeComponent();
        }

        

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        List<int> lstPares = new List<int>();
        List<int> lstImpares = new List<int>();

        private void VerificarAdd(int numero)
        {
            if (numero % 2 == 0)
            {
                AdicionarPares(numero);
                CarregarListaPares();

            }

            else
            {
                AdicionarImpares(numero);
                CarregarListaImpares();
            }
           
        }

        private void CarregarListaPares()
        {
            listPares.DataSource = null;
            listPares.DataSource = lstPares;
        }

        private void CarregarListaImpares()
        {
            listImpares.DataSource = null;
            listImpares.DataSource = lstImpares;
        }

        private void AdicionarPares(int numero)
        {
            lstPares.Add(numero);
        }

        private void AdicionarImpares(int numero)
        {
            lstImpares.Add(numero);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int numero = Convert.ToInt32(txtNumeros.Text);
            VerificarAdd(numero);
        }
    }
}
