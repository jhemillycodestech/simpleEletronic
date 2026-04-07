namespace ProjetoTED;

public class SaldoConver
{
    static double saldoConta = 1000;

    public static void ConversorTemperatura()
    {
        Console.WriteLine("1-Celsius -> Fahrenheit");
        Console.WriteLine("2-Fahrenheit -> Celsius");

        int op = int.Parse(Console.ReadLine());

        Console.Write("Temperatura: ");
        double t = double.Parse(Console.ReadLine());

        if (op == 1)
            Console.WriteLine(CelsiusParaFahrenheit(t));
        else if (op == 2)
            Console.WriteLine(FahrenheitParaCelsius(t));
    }

    static double CelsiusParaFahrenheit(double c)
    {
        return (c * 9 / 5) + 32;
    }

    static double FahrenheitParaCelsius(double f)
    {
        return (f - 32) * 5 / 9;
    }

    public static void CaixaEletronico()
    {
        int op;

        do
        {
            Console.WriteLine("\n1-Depositar 2-Sacar 3-Saldo 0-Voltar");
            op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    Console.Write("Valor: ");
                    Depositar(double.Parse(Console.ReadLine()));
                    break;

                case 2:
                    Console.Write("Valor: ");
                    Sacar(double.Parse(Console.ReadLine()));
                    break;

                case 3:
                    Console.WriteLine($"Saldo: {saldoConta}");
                    break;
            }

        } while (op != 0);
    }

    static void Depositar(double valor)
    {
        saldoConta += valor;
        Console.WriteLine("Depositado!");
    }

    static void Sacar(double valor)
    {
        if (valor <= saldoConta)
        {
            saldoConta -= valor;
            Console.WriteLine("Sacado!");
        }
        else
        {
            Console.WriteLine("Saldo insuficiente!");
        }
    }
}