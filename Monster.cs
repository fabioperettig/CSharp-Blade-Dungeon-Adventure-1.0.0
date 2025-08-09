using System;
using System.Collections.Generic;
using System.Linq;

public class Monster
{
    public string Nome;
    public int VidaMax;
    public int VidaAtual;
    public int DanoBase;
    public List<string> Fraquezas = new List<string>();
    public List<string> Imunidades = new List<string>();



    // Constructor
    public Monster(string nome, int vidaMax, int danoBase, IEnumerable<string> fraquezas, IEnumerable<string> imunidades)
    {
        Nome = nome;
        VidaMax = vidaMax;
        VidaAtual = vidaMax;
        DanoBase = danoBase;

        /// o null serve caso o monstro não tenha fraquezas ou imunidades
        Fraquezas = fraquezas != null ? new List<string>(fraquezas) : new List<string>();
        Imunidades = imunidades != null ? new List<string>(imunidades) : new List<string>();

    }

    public bool EstaVivo => VidaAtual > 0;

    public void ReceberDanoFisico(int dano)
    {
        VidaAtual -= dano;
        if (VidaAtual < 0) VidaAtual = 0;
        Console.WriteLine($"{Nome} recebeu {dano} de dano físico. Vida atual: {VidaAtual}/{VidaMax}");
    }

    public void ReceberDanoMagico(Magic magia)
    {
        double porcent = magia.DanoImune;

        int dano;

        if (Fraquezas.Contains(magia.Tipo, StringComparer.OrdinalIgnoreCase))
        {
            dano = (int)Math.Max(1, Math.Round(VidaAtual * porcent));
            Console.WriteLine($"{Nome} é vulnerável a {magia.Tipo} e recebeu {dano} de dano!");
            porcent = magia.DanoVulneravel;
        }
        else if (Imunidades.Contains(magia.Tipo, StringComparer.OrdinalIgnoreCase))
        {
            dano = (int)Math.Max(1, Math.Round(VidaAtual * porcent));
            Console.WriteLine($"{Nome} é imune a {magia.Tipo} e recebe apenas {dano} de dano.");
            porcent = magia.DanoImune;
        }
        else
        {
            dano = (int)Math.Max(1, Math.Round(VidaAtual * porcent));
            porcent = (magia.DanoVulneravel + magia.DanoImune) / 2.0;
        }

    
        VidaAtual = Math.Max(0, VidaAtual - dano);
    }

    public String MonstroStatus()
    {
        return $"Monstro: {Nome}, Vida: {VidaAtual}/{VidaMax}";
    }

}

public static class MonsterSpawn
{
    private static readonly Monster[] catalogoBase = new[]
    {
        new Monster ("Slime", 15, 2, new[] { "Fogo", "Gelo" }, new[] { "Raio" }),
        new Monster("Goblin", 25, 4, new[] { "Fogo" }, null),
        new Monster("Esqueleto", 35, 10, new[] { "Gelo" }, new[] { "Raio" }),
        new Monster("Mímico", 60, 15, new[] { "Sagrado" }, new[] { "Gelo", "Raio" }),
        new Monster("Gigante", 200, 60, new[] { "Fogo", "Gelo", "Raio" }, new[] { "Sagrado" }),
        new Monster("Dragão vermelho filhote", 70, 25, new[] { "Gelo", "Sagrado" }, new[] { "Fogo" }),
        new Monster("Dragão vermelho adulto", 120, 40, new[] { "Gelo", "Sagrado" }, new[] { "Fogo" }),
        new Monster("Dragão branco filhote", 70, 25, new[] { "Raio", "Sagrado" }, new[] { "Gelo" }),
        new Monster("Dragão branco adulto", 120, 40, new[] { "Raio", "Sagrado" }, new[] { "Gelo" }),
        new Monster("Dragão negro filhote", 80, 30, new[] { "Sagrado" }, new[] { "Fogo", "Gelo", "Raio" }),
        new Monster("Dragão negro adulto", 150, 50, new[] { "Sagrado" }, new[] { "Fogo", "Gelo", "Raio" }),
        new Monster("Demônio", 150, 50, new[] { "Sagrado" }, new[] { "Fogo", "Gelo", "Raio" }),
        new Monster("Dragão demônio", 550, 80, new[] { "Sagrado" }, new[] { "Fogo", "Gelo", "Raio" }),
        
    };  

    public static Monster SpawnRandomMonster(int andar, Random rng)
    {
        var baseMonstro = catalogoBase[rng.Next(catalogoBase.Length)];
        var m = new Monster(baseMonstro.Nome, baseMonstro.VidaMax, baseMonstro.DanoBase, baseMonstro.Fraquezas, baseMonstro.Imunidades);

        //monstros por andar

        m.VidaMax += (andar - 1) * 5; // aumenta a vida máxima com base no andar
        m.VidaAtual = m.VidaMax;
        m.DanoBase += (andar - 1); // aumenta o dano base com base no andar

        return m;
    }

}

