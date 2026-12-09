// FDS - T02 - Exemplo C - Tabuado com for
// Objectivo: usar for quando sabemos o número de repetições

int numero;
bool valido;

// Validação com do-while (o mesmo padrão do exemplo B,  agora com int)
do
{
    Console.Write("Tabuada do número (1 a 10): ");
    valido = int.TryParse(Console.ReadLine(), out numero)
                && numero >= 1 && numero <= 10;
    if (!valido)
    {
        Console.WriteLine("Escreve um inteiro entre 1 e 10.");
    }
}
while (!valido);

// for (inicio; condição; passo)
// i começa em 1; repete enquanto i <=10; soma 1 em cada volta.

int soma = 0;
for (int i = 1; i <= 10; i++)
{
    int resultado = numero * i;
    Console.WriteLine($"{numero} x {i} = {resultado}");
    soma += resultado;
}
Console.WriteLine($"Soma dos resultados: {soma}");  

// Variante: só os números múltiplos pares, a contar para trás de 10 até 2
Console.WriteLine();
Console.WriteLine("Pares, de trás para a frente: ");

for (int i = 10; i >= 2; i -= 2)
{
    Console.WriteLine($"{numero * i}");
}
Console.WriteLine();