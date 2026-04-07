namespace ProjetoTED;

public class Tabuada3
{
    public static void Tabuada()
    {
        Console.Write("Número: ");
        int num = int.Parse(Console.ReadLine());

        for (int i = 1; i <= 10; i++)
            Console.WriteLine($"{num} x {i} = {num * i}");
    }

    public static void Somador()
    {
        int soma = 0;

        while (true)
        {
            Console.Write("Número: ");
            int num = int.Parse(Console.ReadLine());

            if (num < 0) break;

            soma += num;
        }

        Console.WriteLine($"Total: {soma}");
    }

    public static void ValidarSenha()
    {
        string senha;

        do
        {
            Console.Write("Senha: ");
            senha = Console.ReadLine();

            if (senha != "admin123")
                Console.WriteLine("Senha incorreta!");
        } while (senha != "admin123");

        Console.WriteLine("Acesso permitido!");
    }
}