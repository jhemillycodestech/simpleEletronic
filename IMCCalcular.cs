namespace ProjetoTED;

public class Imc2
{
    public static void CalcularIMC()
    {
        Console.Write("Peso: ");
        double peso = double.Parse(Console.ReadLine());

        Console.Write("Altura: ");
        double altura = double.Parse(Console.ReadLine());

        double imc = peso / (altura * altura);

        if (imc < 18.5)
            Console.WriteLine("Abaixo do peso");
        else if (imc < 25)
            Console.WriteLine("Peso normal");
        else if (imc < 30)
            Console.WriteLine("Sobrepeso");
        else
            Console.WriteLine("Obesidade");
    }

    public static void Calculadora()
    {
        Console.Write("A: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("B: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine("1-Somar 2-Subtrair 3-Multiplicar 4-Dividir");
        int op = int.Parse(Console.ReadLine());

        switch (op)
        {
            case 1: Console.WriteLine(a + b); break;
            case 2: Console.WriteLine(a - b); break;
            case 3: Console.WriteLine(a * b); break;
            case 4:
                if (b != 0)
                    Console.WriteLine((double)a / b);
                else
                    Console.WriteLine("Divisão por zero!");
                break;
        }
    }
}