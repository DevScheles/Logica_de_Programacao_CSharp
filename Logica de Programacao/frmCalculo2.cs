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
    public partial class frmCalculo2 : Form
    {
        public frmCalculo2()
        {
            InitializeComponent();
        }

        private void lblGanJan_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtGanJan.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Ganhos do mês de Janeiro");
                txtGanJan.Focus();
                txtGanJan.Clear();
            }

            else if (txtGanFev.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Ganhos do mês de Fevereiro");
                txtGanFev.Focus();
                txtGanFev.Clear();
            }

            else if (txtGanMar.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Ganhos do mês de Março");
                txtGanMar.Focus();
                txtGanMar.Clear();
            }

            else if (txtGanAbr.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Ganhos do mês de Abril");
                txtGanAbr.Focus();
                txtGanAbr.Clear();
            }

            else if (txtGanMai.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Ganhos do mês de Maio");
                txtGanMai.Focus();
                txtGanMai.Clear();
            }

            else if (txtGanJun.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Ganhos do mês de Maio");
                txtGanJun.Focus();
                txtGanJun.Clear();
            }

            else if (txtGanJul.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Ganhos do mês de Julho");
                txtGanJul.Focus();
                txtGanJul.Clear();
            }

            else if (txtGanAgo.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Ganhos do mês de Agosto");
                txtGanAgo.Focus();
                txtGanAgo.Clear();
            }

            else if (txtGanSet.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Ganhos do mês de Setembro");
                txtGanSet.Focus();
                txtGanSet.Clear();
            }

            else if (txtGanOut.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Ganhos do mês de Outubro");
                txtGanOut.Focus();
                txtGanOut.Clear();
            }

            else if (txtGanNov.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Ganhos do mês de Novembro");
                txtGanNov.Focus();
                txtGanNov.Clear();
            }

            else if (txtGanDez.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Ganhos do mês de Dezembro");
                txtGanDez.Focus();
                txtGanDez.Clear();
            }

            //Preenchimento dos campos "Gastos"\\
            else if (txtGasJan.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Gastos do mês de Janeiro");
                txtGasDez.Focus();
                txtGasDez.Clear();
            }

            else if (txtGasFev.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Gastos do mês de Fevereiro");
                txtGasFev.Focus();
                txtGasFev.Clear();
            }
            else if (txtGasMar.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Gastos do mês de Março");
                txtGasMar.Focus();
                txtGasMar.Clear();
            }
            else if (txtGasAbr.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Gastos do mês de Abril");
                txtGasAbr.Focus();
                txtGasAbr.Clear();
            }
            else if (txtGasMai.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Gastos do mês de Maio");
                txtGasMai.Focus();
                txtGasMai.Clear();
            }
            else if (txtGasJun.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Gastos do mês de Junho");
                txtGasJun.Focus();
                txtGasJun.Clear();
            }
            else if (txtGasJul.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Gastos do mês de Julho");
                txtGasJul.Focus();
                txtGasJul.Clear();
            }

            else if (txtGasAgo.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Gastos do mês de Agosto");
                txtGasAgo.Focus();
                txtGasAgo.Clear();
            }

            else if (txtGasSet.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Gastos do mês de Setembro");
                txtGasSet.Focus();
                txtGasSet.Clear();
            }

            else if (txtGasOut.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Gastos do mês de Outubro");
                txtGasOut.Focus();
                txtGasOut.Clear();
            }

            else if (txtGasNov.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Gastos do mês de Novembro");
                txtGasNov.Focus();
                txtGasNov.Clear();
            }

            else if (txtGasDez.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Gastos do mês de Dezembro");
                txtGasDez.Focus();
                txtGasDez.Clear();
            }

            else
            {
                double GanJan, GanFev, GanMar, GanAbr, GanMai, GanJun, GanJul, GanAgo, GanSet, GanOut, GanNov, GanDez,
                    GasJan, GasFev, GasMar, GasAbr, GasMai, GasJun, GasJul, GasAgo, GasSet, GasOut, GasNov, GasDez,
                    lucro1, lucro2, lucro3, lucro4, lucro5, lucro6, lucro7, lucro8, lucro9, lucro10, lucro11, lucro12, ResTotalGanho, ResTotalGasto,
                    ResTotalLucro;

                try
                {
                    GanJan = Convert.ToDouble(txtGanJan.Text);
                    GanFev = Convert.ToDouble(txtGanFev.Text);
                    GanMar = Convert.ToDouble(txtGanMar.Text);
                    GanAbr = Convert.ToDouble(txtGanAbr.Text);
                    GanMai = Convert.ToDouble(txtGanMai.Text);
                    GanJun = Convert.ToDouble(txtGanJun.Text);
                    GanJul = Convert.ToDouble(txtGanJul.Text);
                    GanAgo = Convert.ToDouble(txtGanAgo.Text);
                    GanSet = Convert.ToDouble(txtGanSet.Text);
                    GanOut = Convert.ToDouble(txtGanOut.Text);
                    GanNov = Convert.ToDouble(txtGanNov.Text);
                    GanDez = Convert.ToDouble(txtGanDez.Text);

                    //Gastos\\
                    GasJan = Convert.ToDouble(txtGasJan.Text);
                    GasFev = Convert.ToDouble(txtGasFev.Text);
                    GasMar = Convert.ToDouble(txtGasMar.Text);
                    GasAbr = Convert.ToDouble(txtGasAbr.Text);
                    GasMai = Convert.ToDouble(txtGasMai.Text);
                    GasJun = Convert.ToDouble(txtGasJun.Text);
                    GasJul = Convert.ToDouble(txtGasJul.Text);
                    GasAgo = Convert.ToDouble(txtGasAgo.Text);
                    GasSet = Convert.ToDouble(txtGasSet.Text);
                    GasOut = Convert.ToDouble(txtGasOut.Text);
                    GasNov = Convert.ToDouble(txtGasNov.Text);
                    GasDez = Convert.ToDouble(txtGasDez.Text);

                    //Lucros\\
                    lucro1 = GanJan - GasJan;
                    lucro2 = GanFev - GasFev;
                    lucro3 = GanMar - GasMar;
                    lucro4 = GanAbr - GasAbr;
                    lucro5 = GanMai - GasMai;
                    lucro6 = GanJun - GasJun;
                    lucro7 = GanJul - GasJul;
                    lucro8 = GanAgo - GasAgo;
                    lucro9 = GanSet - GasSet;
                    lucro10 = GanOut - GasOut;
                    lucro11 = GanNov - GasNov;
                    lucro12 = GanDez - GasDez;

                    txtLucro1.Text = lucro1.ToString("C2");
                    txtLucro2.Text = lucro2.ToString("C2");
                    txtLucro3.Text = lucro3.ToString("C2");
                    txtLucro4.Text = lucro4.ToString("C2");
                    txtLucro5.Text = lucro5.ToString("C2");
                    txtLucro6.Text = lucro6.ToString("C2");
                    txtLucro7.Text = lucro7.ToString("C2");
                    txtLucro8.Text = lucro8.ToString("C2");
                    txtLucro9.Text = lucro9.ToString("C2");
                    txtLucro10.Text = lucro10.ToString("C2");
                    txtLucro11.Text = lucro11.ToString("C2");
                    txtLucro12.Text = lucro12.ToString("C2");


                    //Resultados Mensais e gastos mensais

                    ResTotalGanho = GanJan + GanFev + GanMar + GanAbr + GanMai + GanJun + GanJul + GanAgo + GanSet + GanOut + GanNov + GanDez;

                    txtTotalGanho.Text = ResTotalGanho.ToString("C2");

                    ResTotalGasto = GasJan + GasFev + GasMar + GasAbr + GasMai + GasJun + GasJul + GasAgo + GasSet + GasOut + GasNov + GasDez;

                    txtTotalGasto.Text = ResTotalGasto.ToString("C2");

                    ResTotalLucro = (GanJan + GanFev + GanMar + GanAbr + GanMai + GanJun + GanJul + GanAgo + GanSet + GanOut + GanNov + GanDez) - GasJan - GasFev - GasMar - GasAbr - GasMai - GasJun - GasJul - GasAgo - GasSet - GasOut - GasNov - GasDez;

                    txtTotalLucro.Text = ResTotalLucro.ToString("C2");














                }

                catch
                {
                    MessageBox.Show("Preencher corretamente os campos");
                }
            }
        }

        private void frmCalculo2_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGasJun_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
