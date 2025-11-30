
using Lab1;
using System.Text.Json;

internal class Program
{
    private static void Main(string[] args)
    {
        //zad1();
        //zad2();
        zad3();
    }

    public static void zad1()
    {
        Console.WriteLine("Hello, World!");
    }

    public static void zad2()
    {
        for (int i = 1; i <= 100; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
            {
                Console.WriteLine("FizzBuzz");
                continue;
            }
            if (i % 3 == 0)
            {
                Console.WriteLine("Fizz");
                continue;
            }
            if (i % 5 == 0)
            {
                Console.WriteLine("Buzz");
                continue;
            }
            Console.WriteLine(i);
        }
    }

    public static void zad3()
    {
        Random rand = new();
        var value = rand.Next(1, 101);
        Console.WriteLine("Zgadnij liczbę od 1 do 100");
        int ilosc = 1;
        int guess = 0;
        if(int.TryParse(Console.ReadLine(), out guess) == false)
        {
            Console.WriteLine("Nie rozpoznano znaku, ustawiam 0");
            guess = 0;
        }


        while (value != guess)
        {
            if (guess < value)
            {
                Console.WriteLine("Za mało");
            }
            else
            {
                Console.WriteLine("Za wysoko");
            }
            if (int.TryParse(Console.ReadLine(), out guess) == false)
            {
                Console.WriteLine("Nie rozpoznano znaku, ustawiam 0");
                guess = 0;
            }
            ilosc++;
        }
        Console.WriteLine("Zgadłeś w " + ilosc + " probach!");
        HighScore hs = new HighScore();

        Console.WriteLine("Podaj swoje imię:");
        string name = Console.ReadLine();
        while (name != null && name.Trim() == "" && string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Nie rozpoznano imienia, napisz ponownie!");
            name = Console.ReadLine();
        }
        hs.Name = name;
        hs.Trials = ilosc;

        List<HighScore> highScores;
        const string FileName = "highscores.json";
        try
        {
            highScores = JsonSerializer.Deserialize<List<HighScore>>(File.ReadAllText(FileName)) ?? new List<HighScore>();
        } catch (Exception e)
        {
            highScores = new List<HighScore>();
        }

        highScores.Add(hs);

        File.WriteAllText(FileName, JsonSerializer.Serialize(highScores));

        foreach (var item in highScores)
        {
            Console.WriteLine($"{item.Name} -- {item.Trials} prób");
        }
    }
}