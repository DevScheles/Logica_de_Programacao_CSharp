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
    public partial class frmListaExemplo1 : Form
    {
        public frmListaExemplo1()
        {
            InitializeComponent();
        }
        List<int> lstNumeros = new List<int>();

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int numero = Convert.ToInt32(txtNumeros.Text);
            AdicionarNumero(numero);
            CarregarLista();
        }

        private void AdicionarNumero(int numero)
        {
         

            lstNumeros.Add(numero);
        }
        
        private void CarregarLista()
        {
            listNumeros.DataSource = null;
            listNumeros.DataSource = lstNumeros;

        }
    }
}
