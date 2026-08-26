namespace hamburguer;

class Program
{
    static void Main(string[] args)
    {

    public static void Main(string[] args)
    {
        Console.WriteLine("Seja bem-vindo a casa do hambúrguer!");
        Console.WriteLine("Informe as informações abaixo para login: ");
        string nome;

        Console.WriteLine("Nome: ");
        nome = Console.ReadLine();
        int telefone;

        Console.WriteLine("Número de telefone: ");
        telefone = (int)inputValue();
        string rua;

        Console.WriteLine("Nome da sua rua: ");
        rua = Console.ReadLine();
        int numeroCasa;

        Console.WriteLine("Número da casa: ");
        numeroCasa = (int)inputValue();
        Console.WriteLine("Suas informações estão corretas? " + nome + ", " + telefone + ", " + rua + ", " + numeroCasa);
        string resposta;

        resposta = Console.ReadLine();
        if (resposta == "Sim")
        {
        }
        else
        {
        }
        Console.WriteLine("================================================");
        Console.WriteLine("Opções: ");
        Console.WriteLine("1- Ver cardápio da casa;");
        Console.WriteLine("2- Ver o telefone / whatsapp;");
        Console.WriteLine("3- Sair para relogin");
        Console.WriteLine("================================================");
        int opcao;

        opcao = (int)inputValue();
        if (opcao == 1)
        {
        }
        else
        {
            if (opcao == 2)
            {
                Console.WriteLine("Telefone / whatsapp: (15) 99817-18273");
                Console.WriteLine("Deseja ver o cardápio?");
                string opcao2;

                opcao2 = Console.ReadLine();
                if (opcao2 == "sim")
                {
                }
                else
                {
                }
            }
            else
            {
            }
        }
        Console.WriteLine("Nossas opções de hamburguer: ");
    }

    // .NET can only read single characters or entire lines from the
    // console. The following function safely reads a double value.
    private static double inputValue()
    {
        double result;
        while (!double.TryParse(Console.ReadLine(), out result)) ;
        return result;
    }
}

    }


