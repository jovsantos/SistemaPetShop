using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using SistemaPetShop;

class Program
{
  
   static List<Animal> listaAnimais = new List<Animal>(); // Lista para armazenar os animais cadastrados, como se fosse uma caixa de brinquedos onde você guarda todos os seus brinquedos e pode pegar quando quiser

    private static int opcao; // é privado para ser acessado apenas dentro da classe Program e estático para pertencer à classe em si, e não a uma instância específica da classe
    static void Main(string[] args) // Método principal que inicia o programa, como se fosse a porta de entrada de uma casa
    {
        Animal[] animais = new Animal[2]; 

        do
        {
            
            Console.WriteLine("Sistema de Pet Shop");
            Console.WriteLine("1 - Cadastro de Animal");
            Console.WriteLine("2 - Listar Animais");
            Console.WriteLine("3 - Atender ");
            Console.WriteLine("4 - Sair");

            Console.Write("Escolha uma opção: ");
            int opcao =Convert.ToInt16(Console.ReadLine());

            Console.Clear();

            if (opcao == 1)
            {
                CadastarAnimal();
            }
            else if (opcao == 2)
            {
                ListarAnimal();
            }
            else if (opcao == 3)
            {
                AtenderAnimal();
            }
            else if (opcao == 4)
            {
                Console.WriteLine(" Saindo...");
            }
            else
            {
                Console.WriteLine("Opção inválida. Tente novamente.");
            }
            Console.WriteLine("Pressione Enter para continuar...");
            Console.ReadLine();

            Console.Clear();

        } while (opcao != 4);
    }
    public static void CadastarAnimal()
    {
        Animal[] animais = new Animal[2];
        for (int i = 0; i < animais.Length; i++) // Laço de repetição para cadastrar dois animais, como se fosse uma esteira que leva os produtos para serem embalados e vai fazendo isso duas vezes
        {
            Console.WriteLine("Digite o nome do animal: ");
            string nome = Console.ReadLine();
            Console.WriteLine("Digite a idade do animal: ");
            int idade = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite a espécie do animal (Cachorro/Gato/Ave): ");
            string especie = Console.ReadLine();

            Animal animal1;

            if (especie.Equals("cachorro", StringComparison.OrdinalIgnoreCase))
            {
                animal1 = new Cachorro();
            }
            else if (especie.Equals("gato", StringComparison.OrdinalIgnoreCase))
            {
                animal1 = new Gato();
            }
            else if (especie.Equals("ave", StringComparison.OrdinalIgnoreCase))
            {
                animal1 = new Ave();
            }
            else
            {
                Console.WriteLine("Espécie inválida. Tente novamente.");
                return;
            }

            animal1.Nome = nome;
            animal1.Idade = idade;
            animal1.Especie = especie;

            listaAnimais.Add(animal1); // Adiciona o animal à lista de animais, como se fosse colocar um brinquedo novo em uma caixa de brinquedos que já está cheia de outros brinquedos

            Console.Clear();
            Console.WriteLine("Animal cadastrado com sucesso!");

        }
    }
               public static void ListarAnimal()
    {
        if (!listaAnimais.Any()) // Verifica se a lista está vazia, como se fosse um filtro que checa se tem algo dentro
        {
            Console.WriteLine("Nenhum animal cadastrado.");
        }
        else
        {
            Console.WriteLine("Lista de Animais:");
            foreach (var animal1 in listaAnimais) // Percorre a lista de animais e chama o método ListarAnimal para cada um deles, como se fosse uma caixa com vários botões e ele vai apertando um por um
            {
                animal1.ListarAnimal();
            }
        }

    }
    public static void AtenderAnimal()
    {
        
        if (!listaAnimais.Any())
        {
            Console.WriteLine("Nenhum animal cadastrado.");
            return; // Sai do método se a lista estiver vazia, como se fosse um botão de "voltar" que te leva para a tela anterior
        }
        Console.WriteLine("Digite o nome do animal que deseja atender: ");
        string nome = Console.ReadLine();
        var animal1 = listaAnimais.FirstOrDefault(animal1 => animal1.Nome.Equals(nome)); // Procura o animal pelo nome, ignorando maiúsculas e minúsculas, como se fosse uma busca no Google e traz o primeiro resultado que encontrar
        if (animal1 == null) // Verifica se o animal foi encontrado, como se fosse um detector de metais que apita quando encontra algo
        {
            Console.WriteLine("Animal não encontrado.");
        }
        else
        {
            animal1.AtenderAnimal(); // Chama o método AtenderAnimal do animal encontrado
            animal1.EmitirSom(); // Chama o método EmitirSom do animal encontrado
        }
    }
}


// animal.1.Nome.Equals(nome) // Verifica se o nome do animal é igual ao nome digitado pelo usuário
// FirstOrDefault // Retorna o primeiro elemento da coleção que satisfaz a condição especificada ou um valor padrão se nenhum elemento for encontrado
// Any() // Verifica se a coleção contém algum elemento
// Add() // Adiciona um elemento ao final da coleção
// null // Representa um valor nulo ou ausente
// especie.Equals("cachorro", StringComparison.OrdinalIgnoreCase) // Se o usuario digitar em maiusculo ou minusculo o cachorro ele vai entender que é cachorro do mesmo jeito, tipo "CACHORRO" ou "cachorro" ou "CaChOrRo"