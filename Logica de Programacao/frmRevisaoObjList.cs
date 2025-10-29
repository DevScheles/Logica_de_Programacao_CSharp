using Logica_de_Programacao.Classes;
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
    public partial class frmRevisaoObjList : Form
    {
        public frmRevisaoObjList()
        {
            InitializeComponent();
        }

        List<Animal> lstAnimais = new List<Animal>();
        int posicaoIndex = 0;
        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            string nome, especie;
            double peso;


            nome = txtNome.Text;
            especie = txtEspecie.Text;
            peso = Convert.ToDouble(txtPeso.Text);

            Cadastrar(nome, especie, peso);
            CarregarAnimais();
            LimparCampos();
        
        }


        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
           
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            string nome, especie;
            double peso;


            nome = txtNome.Text;
            especie = txtEspecie.Text;
            peso = Convert.ToDouble(txtPeso.Text);

            Alterar(nome, especie, peso);
            CarregarAnimais();
            LimparCampos();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja Excluir o animal?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Excluir();
                CarregarAnimais();
                LimparCampos();
            }


        }
        private void grdResultado_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Verifica se existe linha
            if (grdResultado.RowCount > 0)
            {
                //Recupera o objeto da linha clicada
                var objLinhaCLicada = (Animal) grdResultado.CurrentRow.DataBoundItem;

                //Preencher os campos
                txtNome.Text = objLinhaCLicada.Nome;
                txtEspecie.Text = objLinhaCLicada.Especie;
                txtPeso.Text = objLinhaCLicada.Peso.ToString();

                //Marca o index

                posicaoIndex = e.RowIndex;
            }
        }
        private void CarregarAnimais()
        {
            grdResultado.DataSource = null;
            grdResultado.DataSource = lstAnimais;

        }

        private void Excluir()
        {
            lstAnimais.RemoveAt(posicaoIndex);
        }

        private void LimparCampos()
        {
            txtEspecie.Clear();
            txtNome.Clear();
            txtPeso.Clear();
        }


        private void Alterar(string nome, string especie, double peso)
        {
            lstAnimais[posicaoIndex].InserirPeso(peso);
            lstAnimais[posicaoIndex].Nome = nome;
            lstAnimais[posicaoIndex].InserirEspecie(especie);

        }

        private void Cadastrar(string nome, string especie, double peso)
        {
            Animal objAnimal = new Animal();

            objAnimal.Nome = nome;
            objAnimal.InserirEspecie (especie);
            objAnimal.InserirPeso (peso);

            lstAnimais.Add(objAnimal);
            
        }

       
    }
}
