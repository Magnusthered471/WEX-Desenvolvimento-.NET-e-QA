using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
// Uma  simples classe pode ser dizer que uma planta de uma casa que sera aplica, por exemplo voce nao fas uma casa sem uma planta de costrucao.
namespace AULAS.Models
{
    public class Person
    {   
        /*       ** Ortografia **
        // PascalCase (Ex: MyClass, MyProperty, MyMethod)
        // CamelCase (Ex: myVariable, myParameter)
        // _CamelCase (Ex: _myPrivate, _myField)
        */
        public string Name{ get; set; }
        public int Age { get; set; }

        public void Present(){
            Console.WriteLine($"Ola, meu nome seria {Name}\nE tenho {Age} Anos");
        }
    }
} 