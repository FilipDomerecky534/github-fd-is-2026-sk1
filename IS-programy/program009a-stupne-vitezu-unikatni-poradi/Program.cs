
Console.Write("Zadej pocet cisel: ");
int pocet = int.Parse(Console.ReadLine());

Console.Write("Zadej dolni mez: ");
int dolniMez = int.Parse(Console.ReadLine());

Console.Write("Zadej horni mez: ");
int horniMez = int.Parse(Console.ReadLine());

// Vytvoreni pole
int[] cisla = new int[pocet];

Random random = new Random();

// Generovani cisel
for (int i = 0; i < pocet; i++)
{
    cisla[i] = random.Next(dolniMez, horniMez + 1);
}

// Vypis nahodnych cisel
Console.WriteLine("\nNahodna cisla:");

for (int i = 0; i < pocet; i++)
{
    Console.Write(cisla[i] + "; ");
}

// Bubble sort sestupne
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

// Vypis serazenych cisel
Console.WriteLine("\n\nSerazena cisla (sestupne):");

for (int i = 0; i < pocet; i++)
{
    Console.Write(cisla[i] + "; ");
}

// Vytvoreni pole pro unikatni hodnoty
int[] unikatni = new int[pocet];
int pocetUnikatnich = 0;

for (int i = 0; i < pocet; i++)
{
    if (i == 0 || cisla[i] != cisla[i - 1])
    {
        unikatni[pocetUnikatnich] = cisla[i];
        pocetUnikatnich++;
    }
}

Console.WriteLine("\n\nPocet unikatnich hodnot: " + pocetUnikatnich);

// Vypis unikatnich hodnot
Console.WriteLine("\nUnikatni hodnoty:");

for (int i = 0; i < pocetUnikatnich; i++)
{
    Console.Write(unikatni[i] + "; ");
}

// Zadani pozadovanych mist
int[] mista = new int[3];

for (int i = 0; i < 3; i++)
{
    Console.Write("\n\nZadejte " + (i + 1) + ". pozadovane misto: ");
    mista[i] = int.Parse(Console.ReadLine());
}

// Vyhodnoceni mist
Console.WriteLine("\n\n=============================");
Console.WriteLine("Stupne vitezu (unikatni poradi):");

for (int i = 0; i < 3; i++)
{
    if (mista[i] < 1)
    {
        Console.WriteLine("Neplatne poradi: " + mista[i]);
    }
    else if (mista[i] > pocetUnikatnich)
    {
        Console.WriteLine("Poradi " + mista[i] + " neexistuje.");
    }
    else
    {
        Console.WriteLine(mista[i] + ". misto: " + unikatni[mista[i] - 1]);
    }
}

Console.WriteLine("=============================");
