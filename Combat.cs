using System.Linq;

public static class Combat
{

    static void PausaBatalha()
    {
        Console.WriteLine("\n[ENTER] para continuar");
        Console.ReadLine();
    }
    public static void Start(Hero heroi, Monster monstro, Random rng)
    {
        while (heroi.Vida > 0 && monstro.EstaVivo)
        {
            Console.WriteLine($"\n{monstro.Nome} – HP: {monstro.VidaAtual}/{monstro.VidaMax}");
            Console.WriteLine($"{heroi.Nome} – HP: {heroi.Vida}");
            Console.WriteLine("O que vai fazer?");
            var acao = (Console.ReadLine() ?? " ").Trim().ToLower(); // Ação do jogador

            /// TURNO DO HEROI

            string[] ataquesBase = { "atacar", "golpear", "esfaquear" };
            string[] magias = { "usar magia", "lançar magia", "invocar magia" };
            string[] cura = { "usar poção", "usar item de cura", "cura" };
            string[] misc = { "analisar", "consultar bestiário", "ver bestiário" };
            string[] escapar = { "fugir", "correr", "escapar" };


            if (ataquesBase.Any(k => acao.Contains(k, StringComparison.OrdinalIgnoreCase)))
            {
                monstro.ReceberDanoFisico(heroi.Dano);
                Console.WriteLine($"Você golpeia o {monstro.Nome} com sua espada e causa {heroi.Dano} de dano.");
            }

            else if (magias.Any(k => acao.Contains(k, StringComparison.OrdinalIgnoreCase)))
            {
                Console.Write("Qual magia deseja usar?");
                var entradaMagia = (Console.ReadLine() ?? "").Trim().ToLower();

                var tipo = ExtrairTipoMagia(entradaMagia);
                var magia = SelecionarMagiaHeroi(heroi, tipo);

                if (magia == null)
                {
                    Console.WriteLine("Magia inassível.");
                }

                else
                {
                    monstro.ReceberDanoMagico(magia);
                    Console.WriteLine($"Você lança {magia.Nome} no {monstro.Nome}");
                }

            }

            else if (cura.Any(k => acao.Contains(k, StringComparison.OrdinalIgnoreCase)))
            {
                heroi.Vida += 20; // Cura 20 de vida
                Console.WriteLine("Você usa uma poção de cura.");
            }

            else if (misc.Any(k => acao.Contains(k, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Você consulta o bestiário.");
                Console.WriteLine($"O {monstro.Nome} é vulnerável a: {string.Join(", ", monstro.Fraquezas)}");
                Console.WriteLine($"O {monstro.Nome} é imune a: {string.Join(", ", monstro.Imunidades)}");
            }

            else if (acao.Contains("ajuda", StringComparison.OrdinalIgnoreCase) || acao.Contains("help", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Comandos disponíveis:");
                Console.WriteLine("- Atacar: Golpear o monstro com sua arma.");
                Console.WriteLine("- Usar magia: Lançar uma magia no monstro.");
                Console.WriteLine("- Usar poção: Curar-se usando uma poção.");
                Console.WriteLine("- Analisar: Consultar o bestiário para saber mais sobre o monstro.");
            }

            else if (escapar.Any(k => acao.Contains(k, StringComparison.OrdinalIgnoreCase)))
            {
                if (rng.NextDouble() < 0.5) // 50% de chance de sucesso
                {
                    Console.WriteLine("Você conseguiu fugir do combate!");
                    return; // Sai do combate
                }
                else
                {
                    Console.WriteLine("Você não conseguiu fugir e o monstro ataca!");
                }
            }

            else
            {
                Console.WriteLine("Você se sente confuso e não sabe o que fazer.");
            }

            PausaBatalha();

            /// CHECK MONSTRO
            if (!monstro.EstaVivo) break;

            /// TURNO DO MONSTRO
            int danoMonstro = monstro.DanoBase;
            heroi.Vida = Math.Max(0, heroi.Vida - danoMonstro);
            Console.WriteLine($"{monstro.Nome} ataca e causa {danoMonstro} de dano.");
            PausaBatalha();

        }

        if (heroi.Vida <= 0)
        {
            Console.WriteLine("Você foi derrotado...");
            // Aqui você pode adicionar lógica para terminar o jogo ou reiniciar
        }
        else if (!monstro.EstaVivo)
        {
            Console.WriteLine($"Você derrotou o {monstro.Nome}!");
            // Aqui você pode adicionar lógica para ganhar experiência, itens, etc.
        }

    }

    static Magic? SelecionarMagiaHeroi(Hero heroi, string tipo)
    {
        return tipo.ToLower() switch
        {
            "fogo" => new Magic("Bola de Fogo", "Fogo", 0.33, 0.025),
            "gelo" => new Magic("Lança Gélida", "Gelo", 0.33, 0.025),
            "raio" => new Magic("Raio", "Raio", 0.33, 0.025),
            "sagrada" => new Magic("Luz Sagrada", "Sagrada", 0.33, 0.025),
            _ => null
        };
    }

    static string ExtrairTipoMagia(string acao)
    {
        if (acao.Contains("fogo")) return "Fogo";
        if (acao.Contains("gelo")) return "Gelo";
        if (acao.Contains("raio")) return "Raio";
        if (acao.Contains("sagrado")) return "Sagrada";
        return "";
    }
}