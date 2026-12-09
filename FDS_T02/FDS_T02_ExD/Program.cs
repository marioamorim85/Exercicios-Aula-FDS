// FDS · T02 · Exemplo D · Conversor de unidades com menu
// RESOLUÇÃO (docente) · exemplo guiado, feito em aula em conjunto com os alunos.
// Objectivo: juntar tudo num menu que repete até o utilizador escolher Sair.
//   do-while  → mantém o menu activo
//   switch    → executa a opção escolhida
//   do-while  → valida cada valor lido
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

int opcao;
int conversoes = 0;     // contador: quantas conversões foram feitas

do
{
    Console.WriteLine();
    Console.WriteLine("=== CONVERSOR ===");
    Console.WriteLine("1 - Celsius → Fahrenheit");
    Console.WriteLine("2 - Quilómetros → Milhas");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");

    // Se a conversão falhar, usamos -1: cai no default e o menu volta a aparecer.
    if (!int.TryParse(Console.ReadLine(), out opcao))
    {
        opcao = -1;
    }

    switch (opcao)
    {
        case 1:
            double celsius;
            Console.Write("Temperatura em °C: ");
            while (!double.TryParse(Console.ReadLine(), out celsius))
            {
                // Aqui o while basta: a 1.ª leitura já foi feita na condição.
                Console.Write("Valor inválido. Temperatura em °C: ");
            }
            double fahrenheit = celsius * 9 / 5 + 32;
            Console.WriteLine($"{celsius:F1} °C = {fahrenheit:F1} °F");
            conversoes++;
            break;

        case 2:
            double km;
            bool kmValido;
            do
            {
                Console.Write("Distância em km (maior ou igual a 0): ");
                kmValido = double.TryParse(Console.ReadLine(), out km) && km >= 0;
                if (!kmValido)
                {
                    Console.WriteLine("Valor inválido.");
                }
            }
            while (!kmValido);
            double milhas = km / 1.609344;
            Console.WriteLine($"{km:F2} km = {milhas:F2} milhas");
            conversoes++;
            break;

        case 0:
            Console.WriteLine("A sair...");
            break;

        default:
            Console.WriteLine("Opção inexistente. Escolhe 0, 1 ou 2.");
            break;
    }
}
while (opcao != 0);     // o menu repete enquanto não for escolhida a opção 0

Console.WriteLine($"Conversões feitas: {conversoes}");

// Notas para a aula:
// - break dentro do switch sai do switch, NÃO sai do do-while.
// - A variável opcao é declarada fora do do-while porque a condição do while precisa dela.
// - Variáveis declaradas dentro de um case (celsius, km...) só existem nesse switch.

// Testes feitos em aula
// 1 / 100 / 0           → 100,0 °C = 212,0 °F; conversões: 1
// 2 / -5 / abc / 42,195 / 0 → dois erros; 42,20 km = 26,22 milhas; conversões: 1
// 7 / x / 0             → duas vezes "Opção inexistente"; conversões: 0
