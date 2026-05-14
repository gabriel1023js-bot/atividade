// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        // Solicita o nome
        Console.Write("Digite seu nome: ");
        string nome = Console.ReadLine();

        // Solicita a idade
        Console.Write("Digite sua idade: ");
        int idade = Convert.ToInt32(Console.ReadLine());

        // Solicita a altura
        Console.Write("Digite sua altura (ex: 1,75): ");
        double altura = Convert.ToDouble(Console.ReadLine());

        // Solicita se possui CNH
        Console.Write("Possui CNH? (true/false): ");
        bool possuiCNH = Convert.ToBoolean(Console.ReadLine());

        // Exibe informações formatadas
        Console.WriteLine("\n===== DADOS DO USUÁRIO =====");
        Console.WriteLine($"Nome: {nome}");
        Console.WriteLine($"Idade: {idade} anos");
        Console.WriteLine($"Altura: {altura:F2} m");
        Console.WriteLine($"Possui CNH: {(possuiCNH ? "Sim" : "Não")}");
    }
}
