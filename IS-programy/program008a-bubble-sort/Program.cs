
Console.Write("Zadej počet čísel: ");
int pocet = int.Parse(Console.ReadLine());

Console.Write("Zadej dolní mez: ");
int dolniMez = int.Parse(Console.ReadLine());

Console.Write("Zadej horní mez: ");
int horniMez = int.Parse(Console.ReadLine());

int[] cisla = new int[pocet];
Random random = new Random();

for (int i = 0; i < pocet; i++)
{
    cisla[i] = random.Next(dolniMez, horniMez + 1);
}

Console.WriteLine("\nVygenerovana cisla:");

for (int i = 0; i < pocet; i++)
{
    Console.Write(cisla[i] + "; ");
}

// Bubble sort
int porovnani = 0;
int vymeny = 0;

for (int i = 0; i < pocet - 1; i++)
{
    for (int j = 0; j < pocet - 1 - i; j++)
    {
        porovnani++;

        if (cisla[j] > cisla[j + 1])
        {
            int pomocna = cisla[j];
            cisla[j] = cisla[j + 1];
            cisla[j + 1] = pomocna;

            vymeny++;
        }
    }
}

Console.WriteLine("\n\nSerazena cisla:");

for (int i = 0; i < pocet; i++)
{
    Console.Write(cisla[i] + "; ");
}

Console.WriteLine("\n\nPocet porovnani: " + porovnani);
Console.WriteLine("Pocet vymen: " + vymeny);
