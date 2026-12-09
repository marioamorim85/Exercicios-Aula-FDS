using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

// 1. Escolher o serviço
Console.WriteLine("1 - Diagnóstico    18,00 EUR");
Console.WriteLine("2 - Configuração   25,00 EUR");
Console.WriteLine("3 - Instalação     40,00 EUR");
Console.Write("Serviço: ");

if (!int.TryParse(Console.ReadLine(), out int codigo))
{
    Console.WriteLine("Serviço inválido: escreve 1, 2 ou 3.");
    return;
}

string servico;
decimal precoBase;

switch (codigo)
{
    case 1:
        servico = "Diagnóstico";
        precoBase = 18.00m;
        break;
    case 2:
        servico = "Configuração";
        precoBase = 25.00m;
        break;
    case 3:
        servico = "Instalação";
        precoBase = 40.00m;
        break;
    default:
        Console.WriteLine("Serviço inexistente: usa 1, 2 ou 3.");
        return;
}

// 2. Estudante (S/N): normalizar e validar
Console.Write("Estudante (S/N): ");
string respEstudante = Console.ReadLine() ?? "";
respEstudante = respEstudante.Trim().ToUpperInvariant();

if (respEstudante != "S" && respEstudante != "N")
{
    Console.WriteLine("Resposta inválida: usa S ou N.");
    return;
}

// 3. Urgente (S/N): o mesmo processo
Console.Write("Urgente (S/N): ");
string respUrgente = Console.ReadLine() ?? "";
respUrgente = respUrgente.Trim().ToUpperInvariant();

if (respUrgente != "S" && respUrgente != "N")
{
    Console.WriteLine("Resposta inválida: usa S ou N.");
    return;
}

// 4. Calcular
decimal desconto = 0m;
if (respEstudante == "S")
{
    desconto = precoBase * 0.10m;          // só sobre o preço base
}

decimal suplemento = 0m;
if (respUrgente == "S")
{
    suplemento = 12.00m;                   // sem desconto
}

decimal total = precoBase - desconto + suplemento;

// 5. Resumo do pedido
Console.WriteLine();
Console.WriteLine($"Serviço:    {servico}");
Console.WriteLine($"Preço base: {precoBase:F2} EUR");
Console.WriteLine($"Desconto:   {desconto:F2} EUR");
Console.WriteLine($"Urgência:   {suplemento:F2} EUR");
Console.WriteLine($"Total:      {total:F2} EUR");
