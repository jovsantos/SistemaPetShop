using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPetShop
{
    public class Gato : Animal
    {
        public override void ListarAnimal()
        {
            Console.WriteLine($"Nome: {Nome}, Idade: {Idade}, Espécie: {Especie}");
        }
        public override void CadastrarAnimal()
        {
            Console.WriteLine($"Cadastrando o gato {Nome}...");
        }
        public override void AtenderAnimal()
        {
            Console.WriteLine($"O gato {Nome} está sendo atendido. ");
        }
        public override void EmitirSom()
        {
            Console.WriteLine($"O gato {Nome} mia: Miau Miau!");
        }
    }
}
