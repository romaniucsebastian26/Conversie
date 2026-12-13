//Scrieti un program C# care realizeaza conversii ale unor numere in virgula fixa 
//(numere cu zecimale) din  baza b1 in baza b2. (2 <= b1, b2 <= 16).
//Aceasta este rezolvarea pentru exercitiu atasat ! tot odata avem si fiecare funcitie explicata 
//A=10 B=11 C=12 D=13 E=14 F=15


using System; //Aici definim functia System cu care importam din bibilioteca System, care contine clasele de baza pentru C#.

class Program                                                                                                              
{                                                                                                                              
    static string Cifre = "0123456789ABCDEF";

    // Transformam numarul din baza initiala in baza 10
    static double InBaza10(string numar, int baza)
    {
        numar = numar.ToUpper();

        string[] parti = numar.Split('.');

        double rezultat = 0;

        // Partea intreaga
        for (int i = 0; i < parti[0].Length; i++)
        {
            int cifra = Cifre.IndexOf(parti[0][i]);

            rezultat = rezultat * baza + cifra;
        }
        // Partea fractionara
        double putere = baza;

        if (parti.Length > 1)
        {
            foreach (char c in parti[1])
            {
                int cifra = Cifre.IndexOf(c);

                rezultat += cifra / putere;

                putere *= baza;
            }
        }

        return rezultat;
    }
    // Transformam numarul din baza 10 in baza finala
    static string DinBaza10(double numar, int baza)
    {
        long intreg = (long)numar;

        double fractie = numar - intreg;

        string rezultat = "";

        // Partea intreaga
        if (intreg == 0)
        {
            rezultat = "0";
        }

        while (intreg > 0)
        {
            int rest = (int)(intreg % baza);

            rezultat = Cifre[rest] + rezultat;

            intreg = intreg / baza;
        }
        // Partea fractionara
        if (fractie > 0.000000001)
        {
            rezultat += ".";

            for (int i = 0; i < 10; i++)
            {
                fractie = fractie * baza;

                int cifra = (int)fractie;

                rezultat += Cifre[cifra];

                fractie = fractie - cifra;

                if (fractie < 0.000000001)
                    break;
            }
        }

        return rezultat;
    }

    static void Main()
    {
        Console.Write("Introdu numarul: ");
        string numar = Console.ReadLine();

        Console.Write("Introdu baza initiala: ");
        int b1 = int.Parse(Console.ReadLine());

        Console.Write("Introdu baza finala: ");
        int b2 = int.Parse(Console.ReadLine());

        if (b1 < 2 || b1 > 16 || b2 < 2 || b2 > 16)
        {
            Console.WriteLine("Bazele trebuie sa fie intre 2 si 16!");
            return;
        }

        double valoare = InBaza10(numar, b1);

        string rezultat = DinBaza10(valoare, b2);

        Console.WriteLine("Rezultatul conversiei este: " + rezultat);
    }
}
