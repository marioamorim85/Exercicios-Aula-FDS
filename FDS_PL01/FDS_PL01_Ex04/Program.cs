Console.WriteLine("1 - Computador");
Console.WriteLine("2 - Portátil");
Console.WriteLine("3 - Impressora");
Console.Write("Opção: ");

if (!int.TryParse(Console.ReadLine(), out int opcao))
{
    Console.WriteLine("Opção inválida: escreve um número inteiro.");
    return;
}

switch (opcao)
{
    case 1:
        Console.WriteLine("Escolheste: Computador");
        break;
    case 2:
        Console.WriteLine("Escolheste: Portátil");
        break;
    case 3:
        Console.WriteLine("Escolheste: Impressora");
        break;
    default:
        Console.WriteLine("Opção inexistente: usa 1, 2 ou 3.");
        break;
}