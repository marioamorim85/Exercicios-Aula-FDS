using System.Globalization;

// Configuração fornecida na PL01: vírgula decimal na entrada (12,50)
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

// 1. Ler e validar o preço (0 a 500 EUR, inclusive)
Console.Write("Preço unitário (ex.: 12,50): ");
if (!decimal.TryParse(Console.ReadLine(), out decimal preco))
{
    Console.WriteLine("Preço inválido: escreve um número, por exemplo 12,50.");
    return;
}
if (preco < 0 || preco > 500)
{
    Console.WriteLine("Preço fora do intervalo: usa 0 a 500 EUR.");
    return;
}

// 2. Ler e validar a quantidade (1 a 20, inclusive)
Console.Write("Quantidade: ");
if (!int.TryParse(Console.ReadLine(), out int quantidade))
{
    Console.WriteLine("Quantidade inválida: escreve um número inteiro.");
    return;
}
if (quantidade < 1 || quantidade > 20)
{
    Console.WriteLine("Quantidade fora do intervalo: usa 1 a 20 unidades.");
    return;
}

// 3. Calcular (só chegamos aqui com os dois dados válidos)
decimal subtotal = preco * quantidade;

decimal desconto;
if (subtotal >= 100m)
{
    desconto = subtotal * 0.10m;
}
else
{
    desconto = 0m;
}

decimal total = subtotal - desconto;

// 4. Mostrar o resultado
Console.WriteLine($"Subtotal: {subtotal:F2} EUR");
Console.WriteLine($"Desconto: {desconto:F2} EUR");
Console.WriteLine($"Total:    {total:F2} EUR");