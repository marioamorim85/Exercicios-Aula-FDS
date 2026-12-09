// FDS · PL02 · Ex. 3 · PIN com três tentativas 
// Conceitos: for com contador de tentativas, break para sair mais cedo,
// variável bool para saber como o ciclo terminou.

const string PinCorrecto = "2468";
const int MaxTentativas = 3;

bool acesso = false;

for (int tentativa = 1; tentativa <= MaxTentativas; tentativa++)
{
    Console.Write($"Pin (tentativa {tentativa} de {MaxTentativas}): ");
    string pin = (Console.ReadLine() ?? "").Trim();

    if (pin == PinCorrecto)
    {
        acesso = true;
        break;
    }

    int restantes = MaxTentativas - tentativa;
    if (restantes > 0)
    {
        Console.WriteLine($"Pin errado. Restam {restantes} tentativas.");
    }
}

if (acesso)
{
    Console.WriteLine("Acesso permitido.");
}
else
{
    Console.WriteLine("Cartão bloqueado");

}