// FDS - PL=" - EX05 - Cartão de Cantina

using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

const decimal PrecoPrato = 3.20m;
const decimal PrecoVegetariano = 3.00m;
const decimal PrecoSopa = 0.80m;

// Etapa 1: menu vazio

// Estado do cartão: declaração antes do clico para se manter entre voltas do menu
decimal saldo = 0m; //saldo do cartão
int refeicoes = 0; // contador de refeições compradas
decimal gasto = 0m; // acumulaodr do total gasto

int opcao;

do
{
    // 1. Mostrar o menu
    Console.WriteLine();
    Console.WriteLine("=== CARTÃO DA CANTINA ===");
    Console.WriteLine("1 - Carregar");
    Console.WriteLine("2 - Comprar");
    Console.WriteLine("3 - Consultar");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");

    // 2. Ler a opção: se nao for número, usamos -1, para cair no default
    if (!int.TryParse(Console.ReadLine(), out opcao))
    {
        opcao = -1;
    }

    // 3. Executar a opção escolhida
    switch (opcao)
    {
        case 1:
            //  Carregar: pedir um valor de 0 a 50 EUT, repetir até ser válido
            decimal valor;
            bool valorValido;
            do
            {
                Console.Write("Valor a carregar (1 a 50 EUR): ");
                valorValido = decimal.TryParse(Console.ReadLine(), out valor)
                                    && valor >= 1 && valor <= 50;
                if (!valorValido)
                {
                    Console.WriteLine("Valor inválido.");
                }
            }
            while (!valorValido);

            saldo += valor; // saldo = saldo + valor
            Console.WriteLine($"Carregado. Saldo: {saldo:F2} EUR");
        
            break;
        
        case 2:
            // Comprar: mostrar as refeições e ler uma escolha
            Console.WriteLine("Escolha a refeição:");
            Console.WriteLine("1 - Prato (3.20 EUR)");
            Console.WriteLine("2 - Vegetariano (3.00 EUR)");
            Console.WriteLine("3 - Sopa (0.80 EUR)");
            Console.Write("Refeição: ");

            int opcaoRefeicao;
            if (!int.TryParse(Console.ReadLine(), out opcaoRefeicao))
            {
                opcaoRefeicao = -1;
            }

            decimal preco = 0m;
            switch (opcaoRefeicao)
            {
                case 1:
                    preco = PrecoPrato;
                    break;
                case 2:
                    preco = PrecoVegetariano;
                    break;
                case 3:
                    preco = PrecoSopa;
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            if (preco > 0 && saldo >= preco)
            {
                saldo -= preco;
                refeicoes++;
                gasto += preco;
                Console.WriteLine($"Refeição comprada. Saldo: {saldo:F2} EUR");
            }
            else if (preco > 0)
            {
                Console.WriteLine("Saldo insuficiente.");
            }

            break;

        case 3:
            Console.WriteLine("=== CONSULTA ===");
            Console.WriteLine($"Saldo: {saldo:F2} EUR");
            Console.WriteLine($"Refeições compradas: {refeicoes}");
            Console.WriteLine($"Total gasto: {gasto:F2} EUR");
            break;
        case 0:
            Console.WriteLine("A sair..."); // na etapa 5 passar a pedir confirmação S/N
            break;
        default:
            Console.WriteLine("Opção inexistente");
            break;        
    }
}
while (opcao != 0);