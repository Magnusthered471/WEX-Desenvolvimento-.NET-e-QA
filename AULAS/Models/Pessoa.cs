using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
// Uma  simples classe pode sser dizer que uma planta de uma casa que sera aplica, por exemplo voce nao fas uma casa sem uma planta de costrucao.
namespace AULAS.Models
{
    public class Pessoa
    {
        public string Nome{ get; set; }
        public int Idade { get; set; }

        public void Apresentar(){
            Console.WriteLine($"Ola, meu nome seria {Nome},  e  tenho {Idade}");
        }
    }
} 