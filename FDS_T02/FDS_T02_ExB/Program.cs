// FDS - T02 - Exemplo B - Ler uma nota válida (0 a 20)
// Objectivo: repetir a pergunt com do-while até a entrada ser válida

using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

decimal nota; // declarada fora do ciclo: vai ser usada depois dele
bool valida = false; // contorola a repetição: só passa a true com nota válida
int tentativas = 0; // contador de tentativas (só para mostrar no fim)

do
{
    Console.Write("Nota (0 a 20):");
    tentativas++;

    // 1º passo: converter
    if (!decimal.TryParse(Console.ReadLine(), out nota))
    {
        Console.WriteLine("Não é um número. Tente outra vez.");
    }
    //2º passo: validar o intervalo
    else if (nota < 0 || nota > 20)
    {
        Console.WriteLine("Fora do intervalo 0 a 20. Tente outra vez.");
    }
    else
    {
        valida = true; // conversão e o intervalo estão correctos: o ciclo vai terminar.
    }
}
while (!valida);

// Aqui já temos a certeza de que a nota é válida
Console.WriteLine($"Nota aceite: {nota:F1} (em {tentativas} tentativa(s))");

if (nota >= 9.5m)
{
    Console.WriteLine("Aprovado");
}
else
{
    Console.WriteLine("Reprovado");
}