using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPetShop
{
    public class Ave : Animal
    {
        public override void ListarAnimal()
        {
            Console.WriteLine($"Nome: {Nome}, Idade: {Idade}, Espécie: {Especie}");
        }
        public override void CadastrarAnimal()
        {
            Console.WriteLine($"Cadastrando a ave {Nome}...");
        }
        public override void AtenderAnimal()
        {
            Console.WriteLine($"A ave {Nome} está sendo atendida. ");
        }
        public override void EmitirSom()
        {
            Console.WriteLine($"A ave {Nome} canta: Piu Piu!");
        }
    }
}
