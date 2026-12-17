

// Um array tem tamanho fixo, definido na criação. Os índices vão de zero a Lenght -1
string[] dias = { "Seg", "Ter", "Qua", "Qui", "Sex", "Sáb", "Dom"}; // array já inicializado
double[] temp = new double[dias.Length]; // 7 posoções todas a 0

// 1. Ler uma temperatura por dia
for (int i = 0; i < temp.Length; i++) // i começa em 0 e pára ANTES de Lenght
{
    bool ok;
    do
    {
        Console.Write($"Temperatura de {dias[i]} (-20 a 50): ");
        ok = double.TryParse(Console.ReadLine(), out temp[i]) // lê directamente para a posição i
                && temp[i] >= -20 && temp[i] <= 50;
        if(!ok)
        {
            Console.WriteLine("Valor inválido.");
        }
    }
    while (!ok);
}

// 2. Média: soma com foreach (quando só precisamos do VALOR, não da posição)
double soma = 0;
foreach (double t in temp)
{
    soma += t;
}
double media = soma / temp.Length;

// Máxima e o respetivo dia: precisamos da POSIÇÃO, por isso usamos for
int posMax = 0; // começamos por supor que o maior está na posição 0
for (int i = 1; i < temp.Length; i++)
{
    if (temp[i] > temp[posMax])
    {
        posMax = i; // guardamos a posição, não o valor
    }
}

// 4. Dias acima da média (contador + lista na mesma linha)
int acima = 0;
Console.WriteLine();
Console.Write("Acima da média: ");
for (int i = 0; i < temp.Length; i++)
{
    if (temp[i] > media)
    {
        Console.Write($"{dias[i]}");
        acima++;
    }
}
Console.WriteLine();

Console.WriteLine($"Média: {media:F1}");
Console.WriteLine($"Máxima: {temp[posMax]:F1} ºC em {dias[posMax]}");
Console.WriteLine($"Dias acima da média: {acima}");