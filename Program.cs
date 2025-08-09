using System;


class Program
{

    static Hero heroi = new Hero("Arthas", 100, 20, 15, 1);

    static Random random = new Random();
    static int andarAtual = 1;

    enum Evento { Nada, Monstro, Bau, Escada }


    static string[] movDungeon =
    {
        "Você avança cautelosamente pelo corredor.",
        "Você ouve o som de água pingando ao longe.",
        "Você sente uma brisa fria vindo de uma sala próxima.",
        "Você vê marcas de garras no chão.",
        "Você encontra uma porta entreaberta.",
        "Você escuta o som de correntes arrastando-se.",
        "Você sente um cheiro estranho no ar.",
        "Você vê uma sombra se movendo rapidamente.",
        "Você encontra uma parede coberta de musgo.",
        "Você ouve o som de algo rosnando.",
        "Você escuta um rugido vindo de uma sala próxima.",
        "Você vê uma luz fraca ao longe."
    };
    static string[] descerEscada =
    {
        "Você desce a escadaria para o andar abaixo.",
        "Você sente o frio cortante da ausência do sol.",
        "A escuridão parece mais densa a cada passo.",
        "Você ouve o eco de passos distantes.",
        "Você adentra ainda mais no calabouço.",
        "Você sente uma presença estranha ao seu redor.",
        "Você sente um arrepio percorrer sua espinha enquanto desce."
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
                    bool explorando = true;
                    while (explorando)
                    {
                        Console.Clear();
                        Console.WriteLine("O que deseja fazer?");
                        Console.WriteLine("-----------------------------");
                        Console.WriteLine($"Heroi de level: {heroi.Level} | Andar atual: {andarAtual}");
                        Console.WriteLine("1. Andar pela Dungeon");
                        Console.WriteLine("2. Status do herói");
                        Console.WriteLine("3. Verificar inventário");
                        Console.WriteLine("4. Acampar");
                        Console.WriteLine("5. Sair");
                        Console.WriteLine("-----------------------------");
                        string comandoPrincipal = Console.ReadLine();

                        switch (comandoPrincipal)
                        {
                            case "1":
                                Movimento();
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
                                Acampar();
                                Pausar();
                                break;

                            case "5":
                                Console.WriteLine("\nSaindo da dungeon...");
                                explorando = false;
                                Pausar();
                                break;

                            default:
                                Console.WriteLine("\nOpção inválida, tente novamente.");
                                Pausar();
                                break;
                        }
                    }
                    break;


                case "2":
                    Console.WriteLine("\nConheça o herói:");
                    heroi.ExibirStatus();
                    Pausar();
                    break;

                case "3":
                    Console.WriteLine("\nObjetivo do jogo:");
                    foreach (var item in heroi.Inventario)
                    {
                        Console.WriteLine($"– {item}");
                    }
                    Pausar();
                    break;

                case "4":
                    Console.WriteLine("\nConheça o projeto:");
                    break;

                case "5":
                    Console.WriteLine("\nSaindo do jogo...");
                    andarAtual = 1; // Reseta o andar atual
                    heroi = new Hero("Arthas", 100, 20, 15, 1); // Reseta o herói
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
        Console.ReadLine();
    }

    static void DescerEscadaria()
    {
        andarAtual++;
        int indice = random.Next(0, descerEscada.Length);
        Console.WriteLine(descerEscada[indice]);
    }

    static void Movimento()
    {
        int indice = random.Next(0, movDungeon.Length);
        Console.WriteLine(movDungeon[indice]);

        var ev = GerarEvento();
        AplicarEvento(ev);
    }

    static void Acampar()
    {
        Console.WriteLine("Você decide acampar para recuperar suas energias.");
        var ev = GerarEventoAcampamento();
        AplicarEventoAcampamento(ev);
    }


    static Evento GerarEvento()
    {
        double chance = random.NextDouble();
        if (chance < 0.50) return Evento.Nada; // 50%
        if (chance < 0.75) return Evento.Monstro; // 25%
        if (chance < 0.85) return Evento.Bau; // 15%
        return Evento.Escada; // 10%
    }

    static void AplicarEvento(Evento e)
    {
        switch (e)
        {
            case Evento.Monstro: EventoMonstro(); break;
            case Evento.Bau: EventoBau(); break;
            case Evento.Escada: EventoEscada(); break;
            default:
                Console.WriteLine("Tudo parece quieto.");
                break;
        }
    }

    /// Sorteio acampamento

    static Evento GerarEventoAcampamento()
    {
        return random.NextDouble() < 0.25 ? Evento.Monstro : Evento.Nada;
    }

    static void AplicarEventoAcampamento(Evento e)
    {
        switch (e)
        {
            case Evento.Monstro:
                Console.WriteLine("Você ouve um som estranho e percebe algo vindo em sua direção!");
                EventoMonstro();
                break;

            default:
                Console.WriteLine("Um descanso resvigorante.");
                break;
        }
    }

    /// Eventos

    static void EventoMonstro()
    {
        var monstro = MonsterSpawn.SpawnRandomMonster(andarAtual, random);
        Console.WriteLine($"Um {monstro.Nome} surge em sua frente!");
        Combat.Start(heroi, monstro, random);
    }


    static void EventoEscada()
    {
        Console.Write("Há uma escada que leva para o próximo andar. Deseja descer? (Sim/Não): ");
        string resposta = Console.ReadLine()?.Trim().ToLower();
        if (resposta == "sim")
        {
            DescerEscadaria();
            Console.WriteLine($"Agora você está no andar {andarAtual}.");
        }
        else
        {
            Console.WriteLine("Você ignora a escadaria e permanece no andar atual.");
        }
    }

    static void EventoBau()
    {
        Console.WriteLine("Você acaba de encontrar um baú. Deseja abri-lo? (Sim/Não):");
        string resposta = Console.ReadLine()?.Trim().ToLower();
        if (resposta == "sim")
        {
            AbrirBau();
        }
        else
        {
            Console.WriteLine("Você decide não abrir o baú e segue em frente.");
        }
    }

    /// Baú   


    static void AbrirBau()
    {
        double trap = random.NextDouble();
        if (trap < 0.5)
        {
            Console.WriteLine("O baú continha um mecanismo de defesa e você se fere ao abri-lo.");
            heroi.Vida -= Math.Max(1, heroi.Vida /10); // reduz vida em 10%
            Console.WriteLine($"Sua vida atual é: {heroi.Vida}");
        }
        else { Console.WriteLine("O baú abre facilmente."); }
        Pausar();

        double loot = random.NextDouble();
        if (loot < 0.3)
        {
            Console.WriteLine("Você encontrou uma Orbe Branca!");
            Console.WriteLine("A Orbe é absorvida pela sua alma, lhe dando mais poder.");
            heroi.Vida += 25; // aumenta vida em 25
        }
        else if (loot < 0.6)
        {
            Console.WriteLine("Você encontrou uma Orbe Negra!");
            Console.WriteLine("A Orbe é absorvida pela lâmina de sua espada e parece mais afiada.");
            heroi.Dano += 15;
        }
        else
        {
            Console.WriteLine("O baú está vazio, tanto trabalho para nada.");
        }
        Pausar();
        Console.WriteLine("Você fecha o baú e continua sua jornada.");
    }



}