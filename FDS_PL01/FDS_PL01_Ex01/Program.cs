// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// Para escrever usamos Console.WriteLine
Console.WriteLine("Olá, Mundo!");

int caixas = 14;
int porGrupo = 4;

// / com dois int, o resultado é inteiro
Console.WriteLine(caixas / porGrupo);

// Para descobrir o resto da divisaõ, usamos o operador %
Console.WriteLine(caixas % porGrupo);

// Para fazer a divisão com resultado decimal, precisamos concerter
// um dos valores para decimal
Console.WriteLine((double)caixas / porGrupo);

int a = 14, b = 4;

// Previsão dos resultados (antes de executar):
// 1. a / b: 3
// 2. a % b: 2
// 3. "Total: " + a + b: Total: 144 
// 4. $"Total: {a + b}": 18
// 5. a > 10 && b < 5: true
// 6. !(a == b): true
// Diferença entre as linhas 3 e 4: A linha 3 concatena as strings, 
// enquanto a linha 4 usa interpolação de strings.

Console.WriteLine(a / b);
Console.WriteLine(a % b);
Console.WriteLine("Total: " + a + b);
// Correcto_ Console.WriteLine("Total: " + (a + b));
Console.WriteLine($"Total: {a + b}");
Console.WriteLine(a > 10 && b < 5);
Console.WriteLine(!(a == b));


// TryParse - tentar e verificar se a conversão é possível
Console.WriteLine("Digite um número inteiro:");

bool leu = int.TryParse
    (Console.ReadLine(), out int numero);

if (!leu)
{
    Console.WriteLine("Entrada inválida.");
    return;
}

if (numero < 1 || numero > 20)
{
    Console.WriteLine("Número fora do intervalo permitido (1 a 20).");
    return;
}

Console.WriteLine($" Digitou o número: {numero}");

