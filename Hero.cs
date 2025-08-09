using System.Reflection;

public class Hero
{
    public string Nome;
    public int Vida;
    public int Dano;
    public int Magia;
    public int Level;

    //// constructor
    public Hero(string nome, int vida, int dano, int magia, int level)
    {
        Nome = nome;
        Vida = vida;
        Dano = dano;
        Magia = magia;
        Level = level;
    }

    public void ExibirStatus()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Vida: {Vida}");
        Console.WriteLine($"Dano: {Dano}");
        Console.WriteLine($"Magia: {Magia}");
        Console.WriteLine($"Nível: {Level}");
    }

    //// inventory

    public List<string> Inventario = new List<string>
    {
        "Espada normal",
        "Poção de vida",
        "Tomo de magia", // fogo, gelo, elétrico, sagrado
        "Bestiário"
    };
}