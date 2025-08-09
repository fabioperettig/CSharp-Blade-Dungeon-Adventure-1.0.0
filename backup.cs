/*
class Program
{

    static Hero heroi = new Hero("Arthas", 100, 20, 15, 1);

    static Random random = new Random();
    static int andarAtual = 1;


    /// frases 
    static string[] comandos =
    {
        $"Heroi de level: {heroi.Level}",
        "1. Andar pela Dungeon",
        "2. Status do herói",
        "3. Verificar inventário",
        "4. Acampar",
        "5. Sair"
    };
    static string[] movDungeon =
    {
        "Você avança cautelosamente pelo corredor.",
        "Você encontra uma porta trancada à sua frente.",
        "Você escuta um rugido vindo de uma sala próxima.",
        "Você vê uma luz fraca ao longe.",
        "Você encontra um baú misterioso no chão."
    };
    static string[] descerEscada =
    {
        "Você desce a escadaria para o andar abaixo.",
        "Você sente o frio cortante da ausência do sol.",
        "A escuridão parece mais densa a cada passo.",
        "Você ouve o eco de passos distantes.",
        "Você adentra ainda mais no calabouço."
    };


    ///

    static void Main(string[] args)
    {
        bool jogoAtivo = true;


        while (jogoAtivo)
        {
            Console.Clear();
            Console.WriteLine("CSharp Blade Dungeon Adventure 1.0.0");
            Console.WriteLine("-----------------------------");
            Console.WriteLine("1. Iniciar aventura");
            Console.WriteLine("2. Conheça o heroi");
            Console.WriteLine("3. Objetivo");
            Console.WriteLine("4. Por que estou jogando isto?");
            Console.WriteLine("5. Sair do jogo");
            Console.WriteLine("-----------------------------");
            Console.Write("Escolha uma opção: ");

            string escolha = Console.ReadLine();

            switch (escolha)
            {
                case "1":
                    Console.WriteLine("\nVocê entra na dungeon... monstros te aguardam!");
                    Console.WriteLine("O que deseja fazer?");
                    Console.WriteLine("-----------------------------");
                    foreach (string cmd in comandos)
                    {
                        Console.WriteLine(cmd);
                    }
                    string movimentar = Console.ReadLine();
                    Movimento(movimentar);
                    Pausar();
                    break;

                case "2":
                    Console.WriteLine("\nStatus do herói:");
                    heroi.ExibirStatus();
                    Pausar();
                    break;

                case "3":
                    Console.WriteLine("\nVocê verifica seu inventário:");
                    foreach (var item in heroi.Inventario)
                    {
                        Console.WriteLine($"– {item}");
                    }
                    Pausar();
                    break;

                case "4":
                    Console.WriteLine("\nVocê para para acampar e recuperar as energias.");
                    break;

                case "5":
                    Console.WriteLine("\nSaindo do jogo...");
                    jogoAtivo = false;
                    break;


                default:
                    Console.WriteLine("\nOpção inválida, tente novamente.");
                    break;
            }
        }
    }

    static void Pausar()
    {
        Console.WriteLine("\n[ENTER] para continuar");
        Console.ReadKey();
    }

    static void DescerEscadaria()
    {
        andarAtual++;
        int indice = random.Next(0, descerEscada.Length);
        Console.WriteLine(descerEscada[indice]);
    }

    static void Movimento(string movimentar)
    {
        int indice = random.Next(0, movDungeon.Length);
        Console.WriteLine(movDungeon[indice]);
    }
}*/