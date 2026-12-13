
Console.Write("Zadej počet čísel: ");
int pocet = int.Parse(Console.ReadLine());

Console.Write("Zadej dolní mez: ");
int dolniMez = int.Parse(Console.ReadLine());

Console.Write("Zadej horní mez: ");
int horniMez = int.Parse(Console.ReadLine());

// Vytvoření pole
int[] cisla = new int[pocet];

// Generátor náhodných čísel
Random random = new Random();

for (int i = 0; i < pocet; i++)
{
    cisla[i] = random.Next(dolniMez, horniMez + 1);
}

// Výpis náhodných čísel
Console.WriteLine("\nNahodna cisla:");

for (int i = 0; i < pocet; i++)
{
    Console.Write(cisla[i] + "; ");
}

// Bubble sort sestupně
for (int i = 0; i < pocet - 1; i++)
{
    for (int j = 0; j < pocet - 1 - i; j++)
    {
        if (cisla[j] < cisla[j + 1])
        {
            int pomocna = cisla[j];
            cisla[j] = cisla[j + 1];
            cisla[j + 1] = pomocna;
        }
    }
}

// Výpis seřazených čísel
Console.WriteLine("\n\nSerazena cisla pomoci metody Bubble sort:");

for (int i = 0; i < pocet; i++)
{
    Console.Write(cisla[i] + "; ");
}

// Hledání druhého největšího čísla
int nejvetsi = cisla[0];
int druheNejvetsi = 0;
bool nalezeno = false;

for (int i = 1; i < pocet; i++)
{
    if (cisla[i] < nejvetsi)
    {
        druheNejvetsi = cisla[i];
        nalezeno = true;
        break;
    }
}

if (nalezeno)
{
    Console.WriteLine("\n\nDruhe nejvetsi cislo je " + druheNejvetsi + ".");

    // Vykreslení obrazce
    Console.WriteLine("\nObrazec:");

    int vyska = druheNejvetsi;
    int sirka = druheNejvetsi;

    for (int i = 0; i < vyska; i++)
    {
        for (int j = 0; j < sirka; j++)
        {
            if (i < 2 || i >= vyska - 2)
            {
                Console.Write("*");
            }
            else if (j == 0 || j == sirka - 1)
            {
                Console.Write("*");
            }
            else
            {
                Console.Write(" ");
            }
        }

        Console.WriteLine();
    }
}
else
{
    Console.WriteLine("\nNeexistuje druhe nejvetsi odlisne cislo.");
}
