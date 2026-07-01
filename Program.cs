using System;

class Program
{
    static void Main(string[] args)
    {
        double[] notas = new double[5];
        double soma = 0;
        double media;

        // Leitura das notas
        for (int i = 0; i < notas.Length; i++)
        {
            Console.Write("Informe a nota: ");
            notas[i] = double.Parse(Console.ReadLine());

            soma += notas[i];
        }

        // Cálculo da média
        media = soma / notas.Length;

        // Saída
        Console.WriteLine();
        Console.WriteLine("Soma das notas: " + soma);
        Console.WriteLine("Média final: " + media);
    }
}