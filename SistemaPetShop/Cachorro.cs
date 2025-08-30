using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPetShop
{
    public class Cachorro : Animal
    {
        public override void ListarAnimal()
        {
            Console.WriteLine($"Nome: {Nome}, Idade: {Idade}, Espécie: {Especie}");
        }
        public override void CadastrarAnimal()
        {
            Console.WriteLine($"Cadastrando o cachorro {Nome}...");
        }

        public override void AtenderAnimal()
        {
            Console.WriteLine($"O cachorro {Nome} está sendo atendido. ");
        }
        public override void EmitirSom()
        {
            Console.WriteLine($"O cachorro {Nome} late: Au Au!");
        }
    }
}
