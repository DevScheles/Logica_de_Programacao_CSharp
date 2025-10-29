using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica_de_Programacao.Classes
{
    public class CalculoVeiculo
    {

        public double CalcularConsumoMedio(double distancia, double consumo)
        {
            double consumoMedio;
            consumoMedio = distancia / consumo;
            return consumoMedio;

        }

        public string VerClassificacao(double consumoMedio)
        {
            string msg = string.Empty;

            if (consumoMedio < 9)
            {
                msg = "GASTADOR";
            }

            else if (consumoMedio >= 10 && consumoMedio < 15)
            {
                msg = "INTERMEDIÁRIO";
            }

            else if (consumoMedio >= 15)
            {
                msg = "ECÔNOMICO";
            }
            return msg;
        }
    }
}
