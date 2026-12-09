// FDS · PL02 · Ex. 2 · Adivinha o número · RESOLUÇÃO (docente)
// Conceitos: while com condição composta, contador, continue, mensagem final
// que depende da forma como o ciclo terminou.

const int MaxTentativas = 7;

int secreto = Random.Shared.Next(1, 101);   // 1 a 100 (o 101 fica de fora)
// Para testar com resultados previsíveis, descomentar a linha seguinte:
// secreto = 42;

Console.WriteLine($"Adivinha o número (1 a 100)! Tens {MaxTentativas} tentativas.");

int tentativas = 0;
int palpite = 0; // 0 nunca é secreto, por isso o cilco começa

while (palpite != secreto && tentativas < MaxTentativas)
{
    Console.WriteLine($"Tentativa {tentativas+1}: ");

    if (!int.TryParse(Console.ReadLine(), out palpite) || palpite < 1 || palpite > 100)
    {
        Console.WriteLine("Escreve um número inteiro de 1 a 100. Esta não conta");
        palpite = 0;
        continue;
    }

    tentativas++;

    if (palpite < secreto)
    {
        Console.WriteLine("O número é maior.");
    }
    else if (palpite > secreto)
    {
        Console.WriteLine("O número é menor.");
    }
}

// O ciclo pode ter terminado por duas razões: acetou ou esgotou as tentativas
if (palpite == secreto)
{
    Console.WriteLine($"Acertaste em {tentativas} tentativas(s).");
    Console.WriteLine($"O número secreto era {secreto}.");
}
else
{
    Console.WriteLine($"Perdeste. O número secreto era {secreto}.");
}