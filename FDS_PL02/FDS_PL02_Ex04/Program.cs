// FDS · PL02 · Ex. 4 · Notas de uma turma 
// Conceitos: for exterior (um aluno de cada vez) com do-while interior (validar a nota),
// acumulador, contador, maior e menor.

using System.Globalization;
using Microsoft.VisualBasic;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

// 1. número de alunos: 1 a 30
int alunos;
bool valido;

do
{
    Console.Write("Número de alunos (1 a 30): ");
    valido = int.TryParse(Console.ReadLine(), out alunos) && alunos >= 1 && alunos <= 30;
    if (!valido)
    {
        Console.WriteLine("Inválido: escreve um inteiro entre a 1 e 30.");
    }

}
while (!valido);

decimal soma = 0m;
int aprovados = 0;
decimal maior = 0m;
decimal menor = 20m;

// 2. Ler as notas, uma por aluno
for (int i = 1; i <= alunos; i++)
{
    decimal nota;
    bool notaValida;
    
    do
    {
        Console.Write($"Nota do aluno {i} (0 a 20): ");
        notaValida = decimal.TryParse(Console.ReadLine(), out nota) && nota >= 0 && nota <= 20;
        if (!notaValida)
        {
            Console.WriteLine("Nota inválida");
        }
    }
    while (!notaValida);

    soma += nota;

    if (nota >= 9.5m)
    {
        aprovados++;
    }

    if (nota > maior)
    {
        maior = nota;
    }

    if (nota < menor)
    {
        menor = nota;
    }
}

// 3. Resultados 
decimal media = soma / alunos;
Console.WriteLine();
Console.WriteLine($"Média: {media:F2}");
Console.WriteLine($"Aprovados: {aprovados}");
Console.WriteLine($"Reprovados: {alunos - aprovados}");
Console.WriteLine($"Maior nota: {maior:F1}");
Console.WriteLine($"Menor nota: {menor:F1}");