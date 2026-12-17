// Arrays paralelos: codigos [i] corresponde a precos[i]
int[] codigos = {101, 205, 330, 412, 518};
decimal[] precos = { 2.50m, 1.20m, 4.75m, 0.90m, 3.10m };

// Listar com foreach: so precisamos de cada código
Console.Write("Códigos disponíveis: ");
foreach (int c in codigos)
{
    Console.Write($"{c}, ");
}
Console.WriteLine();

Console.Write("Código a procurar: ");
if (!int.TryParse(Console.ReadLine(), out int procurado))
{
    Console.WriteLine("Código inválido.");
}

int posicao = -1; // -1 significa "ainda não encontrei" (não é um índice válido)
for (int i = 0; i < codigos.Length; i++)
{
    if (codigos[i] == procurado)
    {
        posicao = i;

        break; // já encontramos: não vale a pena continuar a procurar
    }
}

if (posicao >= 0)
{
    Console.WriteLine($"Encontrado na posição {posicao}: preco {precos[posicao]:C2}.");
}
else
{
    Console.WriteLine("Código inexistente.");
}


