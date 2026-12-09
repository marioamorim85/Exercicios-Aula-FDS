Console.Write("Introduza a sua idade: ");
string? input = Console.ReadLine();

if (!int.TryParse(input, out int idade))
{
    Console.WriteLine("Erro: introduza uma idade inteira.");
}
else if (idade < 0 || idade > 120)
{
    Console.WriteLine("Erro: a idade deve estar entre 0 e 120, inclusive.");
}
else if (idade < 18)
{
    Console.WriteLine("Menor de idade.");
}
else
{
    Console.WriteLine("Maior de idade.");
}
