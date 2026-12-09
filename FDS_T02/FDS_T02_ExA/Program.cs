// FDS - T02 - Exemplo A - Registo de Despesas

using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-PT");

Console.WriteLine("Registo de despesas (0 para terminar)");

int contador = 0;         // quantas despesas válidas foram registadas
decimal total = 0m;      // soma das despesas válidas (acumulador)

// 1ª leitura ANTES do ciclo: a condição do while precisa de um valor
Console.Write("Despesa: ");
decimal.TryParse(Console.ReadLine(), out decimal despesa);

// Se a conversão falhar, despesa fica 0 e o ciclo nem começa
// Para este exemplo aceitamos isso; no exemplo B tratamos a validação a sério

while(despesa != 0) // 0 é o valor sentinela: indica "acabei"
{
    if (despesa < 0)
    {
        Console.WriteLine("Valor negativo ignorado");
    }
    else
    {
        contador++; // o mesmo que ter contador = contador + 1
        total += despesa; // o mesmo que ter total = total + despesa
    }

    Console.Write("Despesa: ");
    decimal.TryParse(Console.ReadLine(), out despesa);
}

Console.WriteLine();
Console.WriteLine($"Despesas registadas: {contador}");
Console.WriteLine($"Total: {total:F2} EUR");

// Proteger a divisão: sem despesas, não há média
if (contador > 0)
{
    decimal media = total / contador;
    Console.WriteLine($"Média: {media:F2} EUR");
}
else
{
    Console.WriteLine("Sem despesas, não há média.");
}