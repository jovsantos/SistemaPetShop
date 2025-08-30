using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPetShop
{
    public class Animal
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string Especie { get; set; }

        public virtual void ListarAnimal()
        {
            Console.WriteLine($"Nome: {Nome}, Idade: {Idade}, Espécie: {Especie}");
        }
        public virtual void CadastrarAnimal()
        {
            Console.WriteLine($"Cadastrando o animal {Nome} ...");
        }
        public virtual void AtenderAnimal()
        {
            Console.WriteLine($"O animal {Nome} está sendo atendido. ");
        }
        public virtual void EmitirSom()
        {
            Console.WriteLine($"O animal {Nome} emite um som.");
        }
    }
}