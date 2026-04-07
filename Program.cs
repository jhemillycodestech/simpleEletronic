namespace ProjetoTED;

class Program {

	static double saldoConta = 1000;
	
	static void Pausa()
{
    Console.Write("\nPressione qualquer tecla para continuar...");
    Console.ReadKey();
}

	static void Main(string[] args) {
		bool mostrarMenu = true;

		do {
			Console.Clear();
			Console.WriteLine("+----------------------------+");
			Console.WriteLine("|       PROJETO TED N1       |");
			Console.WriteLine("+----------------------------+");
			Console.WriteLine("1. Média Ponderada");
			Console.WriteLine("2. IMC");
			Console.WriteLine("3. Calculadora");
			Console.WriteLine("4. Tabuada");
			Console.WriteLine("5. Somador");
			Console.WriteLine("6. Senha");
			Console.WriteLine("7. Conversor Temp.");
			Console.WriteLine("8. Caixa Eletronico");
			Console.WriteLine("0. Sair");
			Console.Write("\nEscolha uma opção -> ");

			string opcao = Console.ReadKey(true).KeyChar.ToString();

		
		switch (opcao)
{
    case "1":
        Console.Clear();
        Media1.MediaPonderada();
        Pausa();
        break;

    case "2":
        Console.Clear();
        Imc2.CalcularIMC();
        Pausa();
        break;

    case "3":
        Console.Clear();
        Imc2.Calculadora();
        Pausa();
        break;

    case "4":
        Console.Clear();
        Tabuada3.Tabuada();
        Pausa();
        break;

    case "5":
        Console.Clear();
        Tabuada3.Somador();
        Pausa();
        break;

    case "6":
        Console.Clear();
        Tabuada3.ValidarSenha();
        Pausa();
        break;

    case "7":
        Console.Clear();
        SaldoConver.ConversorTemperatura();
        Pausa();
        break;

    case "8":
        Console.Clear();
        SaldoConver.CaixaEletronico();
        break;

    case "0":
        Console.Clear();
        Console.Write("Você optou por sair. Pressione qualquer tecla para continuar. ");
        Console.ReadKey();
        mostrarMenu = false;
        break;

    default:
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine();
        Console.Write("Erro! Pressione qualquer tecla para continuar. ");
        Console.ReadKey();
        Console.ResetColor();
        break;
}
		

		} while (mostrarMenu);
	}
}