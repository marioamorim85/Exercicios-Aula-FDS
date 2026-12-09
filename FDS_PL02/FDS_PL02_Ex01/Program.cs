// Exercício 1 da PL02
// Contar até N
// do-while para validar + for


int n;
bool valido;

// 1. Ler N entre 1 e 50, petetindo enquando for inválido

do
{
    Console.WriteLine("N (1 a 50): ");
    valido = int.TryParse(Console.ReadLine(), out n) && 
        n >= 1 && n <= 50;
    if (!valido)
    {
        Console.WriteLine("Inválido: escreve um número entre 1 e 50.");
    }
}
while(!valido);

int soma = 0;
int multiplo3 = 0; 

for (int i =1; i <= n; i++)
{
    Console.Write($"{i} ");

    // Somador
    soma += i; // ou soma = soma + i

    if (i % 3 == 0)
    {
        multiplo3++; // ou multiplo3 = multiplo3 + 1
    }
}

Console.WriteLine();

Console.WriteLine($"Soma: {soma}");
Console.WriteLine($"Múltiplo de 3: {multiplo3}");