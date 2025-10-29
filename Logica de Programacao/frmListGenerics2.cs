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
    public partial class frmListGenerics2 : Form
    {
        public frmListGenerics2()
        {
            InitializeComponent();
            this.BackgroundImageLayout = ImageLayout.Zoom; // Ajusta sem distorcer
        }

        

        private enum Classificacao
        {
            MoscaLigeiro,
            Mosca,
            Galo,
            Pena,
            Leve,
            Desclassificado

        }
        
        List<double> lstMoscaLigeiro = new List<double>();
        List<double> lstMosca = new List<double>();
        List<double> lstGalo = new List<double>();
        List<double> lstPena = new List<double>();
        List<double> lstLeve = new List<double>();
        List<double> lstDesclassificado = new List<double>();

        private void VerificarClassificacao(double peso)
        {
            if (peso >= 0 && peso <= 48)
            {
                AdicionarLista(peso, Classificacao.MoscaLigeiro);
                CarregarLista(Classificacao.MoscaLigeiro);
            }
            else if (peso > 48 && peso <= 51)
            {
                AdicionarLista(peso, Classificacao.Mosca);
                CarregarLista(Classificacao.Mosca);
            }
            else if (peso > 51 && peso <= 54)
            {
                AdicionarLista(peso, Classificacao.Galo);
                CarregarLista(Classificacao.Galo);
            }
            else if (peso > 54 && peso <= 57)
            {
                AdicionarLista(peso, Classificacao.Pena);
                CarregarLista(Classificacao.Pena);
            }
            else if (peso > 57 && peso <= 60)
            {
                AdicionarLista(peso, Classificacao.Leve);
                CarregarLista(Classificacao.Leve);
            }
            else if (peso > 60)
            {
                AdicionarLista(peso, Classificacao.Desclassificado);
                CarregarLista(Classificacao.Desclassificado);
            }
        }

        private void AdicionarLista(double peso, Classificacao classificacao)
        {
            switch (classificacao)
            {
                case Classificacao.MoscaLigeiro:
                    lstMoscaLigeiro.Add(peso);
                    break;
                case Classificacao.Mosca:
                    lstMosca.Add(peso);
                    break;
                case Classificacao.Galo:
                    lstGalo.Add(peso);
                    break;
                case Classificacao.Pena:
                    lstPena.Add(peso);
                    break;
                case Classificacao.Leve:
                    lstLeve.Add(peso);
                    break;
                case Classificacao.Desclassificado:
                    lstDesclassificado.Add(peso);
                    break;
            }
        }

        private void CarregarLista(Classificacao classificacao)
        {
            switch (classificacao)
            {
                case Classificacao.MoscaLigeiro:
                    listBoxMoscaLigeiro.DataSource = null;
                    listBoxMoscaLigeiro.DataSource = lstMoscaLigeiro;
                    break;
                case Classificacao.Mosca:
                    listBoxMosca.DataSource = null;
                    listBoxMosca.DataSource = lstMosca;
                    break;
                case Classificacao.Galo:
                    listBoxGalo.DataSource = null;
                    listBoxGalo.DataSource = lstGalo;
                    break;
                case Classificacao.Pena:
                    listBoxPena.DataSource = null;
                    listBoxPena.DataSource = lstPena;
                    break;
                case Classificacao.Leve:
                    listBoxLeve.DataSource = null;
                    listBoxLeve.DataSource = lstLeve;
                    break;
                case Classificacao.Desclassificado:
                    listBoxDesclassificado.DataSource = null;
                    listBoxDesclassificado.DataSource = lstDesclassificado;
                    break;
            }
        }

        private void LimparCampos()
        {
            txtPeso.Clear();
            txtPeso.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double peso;
            peso = Convert.ToDouble(txtPeso.Text);

            VerificarClassificacao(peso);
        }

    }
}
