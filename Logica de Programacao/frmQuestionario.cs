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
    public partial class frmQuestionario : Form
    {
        public frmQuestionario()
        {
            InitializeComponent();
        }
        #region ENUM
        private enum Questionario
        {
            Pergunta1,
            Pergunta2,
            Pergunta3

        }

        private enum Classificacao
        {
            Excelenete,
            Bom,
            Ruim,
            Pessimo
        }

        private enum Resposta
        {
            Acerto,
            Erro
        }
        #endregion


        #region METODOS PRIVADOS
        private void IrParaPergunta(Questionario pergunta)
        {
            switch (pergunta)
            {
                case Questionario.Pergunta1:
                    gbPergunta1.Visible = true;
                    gbPergunta2.Visible = false;
                    gbPergunta3.Visible = false;
                    break;
                case Questionario.Pergunta2:
                    gbPergunta1.Visible = false;
                    gbPergunta2.Visible = true;
                    gbPergunta3.Visible = false;
                    break;
                case Questionario.Pergunta3:
                    gbPergunta1.Visible = false;
                    gbPergunta2.Visible = false;
                    gbPergunta3.Visible = true;
                    break;
            }
        }
        #endregion

        #region EVENTOS
       


        private void frmQuestionario_Load(object sender, EventArgs e)
        {
            IrParaPergunta(Questionario.Pergunta1);
        }

        private void btnResponder1_Click(object sender, EventArgs e)
        {

        }

        private void btnResponder2_Click(object sender, EventArgs e)
        {

        }

        private void btnResponder3_Click(object sender, EventArgs e)
        {

        }
        #endregion
    }
}
