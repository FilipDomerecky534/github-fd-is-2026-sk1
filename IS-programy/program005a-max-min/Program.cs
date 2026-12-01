
Console.Write("Zadej pocet cisel: ");
int pocet = int.Parse(Console.ReadLine());

Console.Write("Zadej dolni mez: ");
int dolniMez = int.Parse(Console.ReadLine());

Console.Write("Zadej horni mez: ");
int horniMez = int.Parse(Console.ReadLine());

// Vytvoreni pole
int[] cisla = new int[pocet];

// Generator nahodnych cisel
Random random = new Random();

// Generovani cisel
for (int i = 0; i < pocet; i++)
{
    cisla[i] = random.Next(dolniMez, horniMez + 1);
}

// Vypis cisel
Console.WriteLine("\nNahodna cisla:");

for (int i = 0; i < pocet; i++)
{
    Console.Write(cisla[i] + "; ");
}

Console.WriteLine("\n");

// Hledani maxima a minima
int maximum = cisla[0];
int minimum = cisla[0];

int poziceMax = 0;
int poziceMin = 0;

for (int i = 0; i < pocet; i++)
{
    if (cisla[i] > maximum)
    {
        maximum = cisla[i];
        poziceMax = i;
    }

    if (cisla[i] < minimum)
    {
        minimum = cisla[i];
        poziceMin = i;
    }
}

// Pocitani maxima a minima
int pocetMax = 0;
int pocetMin = 0;

Console.Write("Pozice vsech maxim: ");

for (int i = 0; i < pocet; i++)
{
    if (cisla[i] == maximum)
    {
        pocetMax++;
        Console.Write(i + " ");
    }
}

Console.WriteLine();

Console.Write("Pozice vsech minim: ");

for (int i = 0; i < pocet; i++)
{
    if (cisla[i] == minimum)
    {
        pocetMin++;
        Console.Write(i + " ");
    }
}

// Vypis vysledku
Console.WriteLine("\n\nMaximum: " + maximum);
Console.WriteLine("Pozice prvniho maxima: " + poziceMax);
Console.WriteLine("Pocet maxim: " + pocetMax);

Console.WriteLine("\nMinimum: " + minimum);
Console.WriteLine("Pozice prvniho minima: " + poziceMin);
Console.WriteLine("Pocet minim: " + pocetMin);

// Vykresleni presypacich hodin
if (maximum >= 3)
{
    Console.WriteLine("\nPresypaci hodiny:\n");

    // Horni cast
    for (int i = 0; i < maximum / 2; i++)
    {
        Console.Write(new string(' ', i * 2));

        for (int j = 0; j < maximum - i * 2; j++)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("* ");
        }

        Console.ResetColor();
        Console.WriteLine();
    }

    // Prostredni cast
    if (maximum % 2 == 0)
    {
        Console.Write(new string(' ', maximum - 2));
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("* *");

        Console.Write(new string(' ', maximum - 2));
        Console.WriteLine("* *");
    }
    else
    {
        Console.Write(new string(' ', maximum - 1));
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("*");
    }

    Console.ResetColor();

    // Spodni cast
    for (int i = maximum / 2 - 1; i >= 0; i--)
    {
        Console.Write(new string(' ', i * 2));

        for (int j = 0; j < maximum - i * 2; j++)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("* ");
        }

        Console.ResetColor();
        Console.WriteLine();
    }
}
