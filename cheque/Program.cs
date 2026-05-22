using System.ComponentModel.Design;

internal class Program
{
    private static void Main(string[] args)
    {
        // Console.WriteLine("Digite um  numero");
        // int numero = Convert.ToInt32(Console.ReadLine());

        int num1 = 1;


        Verificar(num1);
        Console.ReadLine();

    }

    public static void Verificar(int numero)
    {
        int milhao = numero / 1000000;
        int milhar = numero / 1000;
        int centena = numero / 100;
        int dezena = numero % 100;
        int unidade = numero % 10;

        if (milhao >= 1 && milhao <= 9)
        {
            System.Console.Write(Milhao[milhao]);
        }

        if (milhar >= 1 && milhar <= 9)
        {
            System.Console.Write(Milhar[milhar]);
        }


        if (centena >= 1 && centena <= 9)
        {
            System.Console.Write(Centena[centena]);
        }


        // dez exp
        if (dezena >= 11 && dezena <= 19)
        {
            dezena = dezena % 10;

            Console.Write(DezenaD[dezena]);

            return;
        }
        else
        {
            dezena = dezena / 10;

            Console.Write(Dezena[dezena]);
        }

        if (unidade >= 1 && unidade <= 9)
        {
            System.Console.Write(Unidade[unidade]);
        }

        if (numero % 2 == 0)
        {
            System.Console.Write(" Reais");
        }
        else
        {
            System.Console.Write(" Real");
        }
    }

    public static string[] Unidade =
    {
      "",
      "Um",
      "Dois",
      "Tres",
      "Quatro",
      "cinco",
      "Seis",
      "Sete",
      "Oito",
      "Nove"
    };

    public static string[] DezenaD =
    {
      "",
      "Onze ",
      "Doze ",
      "Trese ",
      "quatorze ",
      "quinze ",
      "dezeseis ",
      "dezesete ",
      "dezoito ",
      "dezenove ",
    };

    public static string[] Dezena =
    {
        "",
        "Dez ",
        "Vinte ",
        "Trinta ",
        "Quarenta ",
        "Cinquentra ",
        "Sesenta ",
        "Oitenta ",
        "noventa ",
    };

    public static string[] Centena =
    {
      "",
      "Cem ",
      "duzentos ",
      "trezentos ",
      "quatrocentos ",
      "quinhentos ",
      "seiscentos ",
      "setecentos ",
      "oitocentos ",
      "novecentos "
    };

    public static string[] Milhar =
    {
      "",
      "Mil ",
      "Dois Mil ",
      "Tres Mil ",
      "Quatro Mil ",
      "Cinco Mil ",
      "Seis Mil ",
      "Sete Mil ",
      "Oito Mil ",
      "Nove Mil "
    };

    public static string[] Milhao =
    {
      "",
      "Milhao ",
      "Dois Milhoes ",
      "Tres Milhoes ",
      "Quatro Milhoes ",
      "Cinco Milhoes ",
      "Seis Milhoes ",
      "Sete Milhoes ",
      "Oito Milhoes ",
      "Nove Milhoes "
    };
}

