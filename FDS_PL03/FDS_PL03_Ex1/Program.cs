// FDS · PL03 · Ex. 1 · Notas guardadas num array
// Conceitos: criar um array com tamanho lido do teclado, preencher com for,
// percorrer de novo para calcular e listar.
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

// 1. Quantos alunos (1 a 20)
int n;
bool ok;
do
{
    Console.Write("Número de alunos (1 a 20): ");
    ok = int.TryParse(Console.ReadLine(), out n) && n >= 1 && n <= 20;
    if (!ok)
    {
        Console.WriteLine("Inválido: escreve um inteiro entre 1 e 20.");
    }
}
while (!ok);

decimal[] notas = new decimal[n];       // o tamanho só é conhecido agora

// 2. Ler as notas (índice 0..n-1; para o utilizador mostramos 1..n)
for (int i = 0; i < notas.Length; i++)
{
    bool notaOk;
    do
    {
        Console.Write($"Nota do aluno {i + 1} (0 a 20): ");
        notaOk = decimal.TryParse(Console.ReadLine(), out notas[i]) && notas[i] >= 0 && notas[i] <= 20;
        if (!notaOk)
        {
            Console.WriteLine("Nota inválida.");
        }
    }
    while (!notaOk);
}

// 3. Média (só depois de ter todas as notas)
decimal soma = 0m;
foreach (decimal x in notas)
{
    soma += x;
}
decimal media = soma / notas.Length;

// 4. Listagem e contagem acima da média (precisa da média: por isso é um segundo ciclo)
Console.WriteLine();
int acima = 0;
for (int i = 0; i < notas.Length; i++)
{
    string marca = notas[i] > media ? " *" : "";
    if (notas[i] > media)
    {
        acima++;
    }
    Console.WriteLine($"Aluno {i + 1}: {notas[i]:F1}{marca}");
}
Console.WriteLine($"Média: {media:F2}");
Console.WriteLine($"Acima da média (*): {acima}");

// Testes
// 3 alunos: 12 / 8 / 16     → média 12,00; acima: 1 (aluno 3)
// 4 alunos: 10 / 10 / 10 / 10 → média 10,00; acima: 0
// 1 aluno: 20               → média 20,00; acima: 0 (ninguém está acima de si próprio)
// 0 / 21 / 2 / 25 / 14 / 6  → avisos no número de alunos e numa nota; média 10,00; acima: 1
