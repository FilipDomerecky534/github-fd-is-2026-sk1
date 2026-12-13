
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
Console.WriteLine("\nVygenerovana nahodna cisla:");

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

// Vytvoreni pole unikatnich hodnot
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

// Vypis unikatnich hodnot
Console.WriteLine("\n\nUnikatni hodnoty:");

for (int i = 0; i < pocetUnikatnich; i++)
{
    Console.Write(unikatni[i] + "; ");
}

Console.WriteLine("\n\n=============================");
Console.WriteLine("Analyza vybranych poradi:");

// Druhe unikatni poradi
if (pocetUnikatnich >= 2)
{
    int vyska = unikatni[1];

    Console.WriteLine("2. unikatni poradi (vyska obrazce): " + vyska);
}
else
{
    Console.WriteLine("Neexistuje 2. unikatni poradi.");
}

// Treti a pate unikatni poradi
if (pocetUnikatnich >= 5)
{
    int a = unikatni[2];
    int b = unikatni[4];

    Console.WriteLine("3. unikatni poradi (cislo A): " + a);
    Console.WriteLine("5. unikatni poradi (cislo B): " + b);

    Console.WriteLine("=============================");

    // Kontrola kladnych cisel
    if (a > 0 && b > 0)
    {
        // Eukliduv algoritmus - NSD
        int x = a;
        int y = b;

        while (y != 0)
        {
            int zbytek = x % y;
            x = y;
            y = zbytek;
        }

        int nsd = x;

        // Vypocet NSN
        long nsn = (long)a * b / nsd;

        Console.WriteLine("NSD(" + a + ", " + b + ") = " + nsd);
        Console.WriteLine("NSN(" + a + ", " + b + ") = " + nsn);
    }
    else
    {
        Console.WriteLine("NSD a NSN nelze vypocitat. Cisla musi byt kladna.");
    }
}
else
{
    Console.WriteLine("Pro vypocet NSD a NSN je potreba alespon 5 unikatnich hodnot.");
}

Console.WriteLine("=============================");

// Vykresleni trojuhelniku
Console.WriteLine("\nObrazec:");

if (pocetUnikatnich >= 2)
{
    int vyska = unikatni[1];

    if (vyska >= 3)
    {
        for (int i = 0; i < vyska; i++)
        {
            // Mezery pred hvezdickami
            for (int j = 0; j < vyska - i - 1; j++)
            {
                Console.Write(" ");
            }

            // Hvezdicky
            for (int j = 0; j < 2 * i + 1; j++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }
    }
    else
    {
        Console.WriteLine("Hodnota pro vysku obrazce je mensi nez 3.");
    }
}
else
{
    Console.WriteLine("Nelze vykreslit obrazec. Chybi 2. unikatni hodnota.");
}
