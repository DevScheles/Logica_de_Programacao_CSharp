using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica_de_Programacao.Classes
{
    public class Cliente
    {
        public Cliente(string nome, string rua, string bairro, string cep)
        {
            this.Nome = nome;
            this.Rua = rua;
            this.Bairro = bairro;
            this.Cep = cep;
        }
        public Cliente()
        {
       
        }



        public string Nome { get; set; }
        public string Rua { get; set; }
        public string Bairro { get; set; }
        public string Cep { get; set; }
    }
}
