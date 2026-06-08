// Zadanie 1: Kwadrat ze gwiazdek
Console.WriteLine("\n=== Zadanie 1: Kwadrat ze gwiazdek ===");
int rozmiar = 5;
for (int i = 0; i < rozmiar; i++)
{
    for (int j = 0; j < rozmiar; j++)
    {
        Console.Write("* ");
    }
    Console.WriteLine();
}

// Zadanie 2: Kwadrat ze gwiazdek z wnętrzem z kropek
Console.WriteLine("\n=== Zadanie 2: Kwadrat ze gwiazdek (wnętrze: kropki) ===");
for (int i = 0; i < rozmiar; i++)
{
    for (int j = 0; j < rozmiar; j++)
    {
        if (i == 0 || i == rozmiar - 1 || j == 0 || j == rozmiar - 1)
        {
            Console.Write("* ");
        }
        else
        {
            Console.Write(". ");
        }
    }
    Console.WriteLine();
}

// Zadanie 3: Suma liczb nieparzystych od 0 do 10 (instrukcja continue)
Console.WriteLine("\n=== Zadanie 3: Suma liczb nieparzystych (0-10) ===");
int suma = 0;
for (int i = 0; i <= 10; i++)
{
    if (i % 2 == 0) // Jeśli parzysta, przejdź do następnej iteracji
    {
        continue;
    }
    suma += i;
}
Console.WriteLine($"Suma liczb nieparzystych: {suma}");

// Zadanie 4: Wyświetlenie 1-2-3-5-6-7-8-9 (bez 4)
Console.WriteLine("\n=== Zadanie 4: Liczby 1-9 bez 4 ===");
for (int i = 1; i <= 9; i++)
{
    if (i == 4)
    {
        break; // Przerwij pętlę na 4... czekaj, to jest złe
    }
    Console.Write(i + "-");
}
Console.WriteLine();

// Poprawna wersja - użyjemy instrukcji continue
Console.WriteLine("Poprawna wersja (z continue):");
for (int i = 1; i <= 9; i++)
{
    if (i == 4)
    {
        continue; // Pomiń czwórkę
    }
    Console.Write(i);
    if (i < 9 && i != 4)
    {
        Console.Write("-");
    }
}
Console.WriteLine();

// Zadanie 5: Praca z tablicą
Console.WriteLine("\n=== Zadanie 5: Praca z tablicą ===");
int[] tablica = { 7, 3, 1, 6, 9, 5, 4, 10, 3, 2, 4, 3, 6, 12, 15, 4 };

// Wyświetlenie elementów - pętla for
Console.WriteLine("\nElementy tablicy (pętla for):");
for (int i = 0; i < tablica.Length; i++)
{
    Console.Write(tablica[i] + " ");
}
Console.WriteLine();

// Wyświetlenie elementów - pętla foreach
Console.WriteLine("Elementy tablicy (pętla foreach):");
foreach (int element in tablica)
{
    Console.Write(element + " ");
}
Console.WriteLine();

// Minimalny i maksymalny element
int min = tablica[0];
int max = tablica[0];
foreach (int element in tablica)
{
    if (element < min)
    {
        min = element;
    }
    if (element > max)
    {
        max = element;
    }
}
Console.WriteLine($"\nMinimalny element: {min}");
Console.WriteLine($"Maksymalny element: {max}");

// Średnia arytmetyczna
double srednia = 0;
foreach (int element in tablica)
{
    srednia += element;
}
srednia /= tablica.Length;
Console.WriteLine($"Średnia arytmetyczna: {srednia:F2}");

// Ilość trójek
int iloscTrojek = 0;
foreach (int element in tablica)
{
    if (element == 3)
    {
        iloscTrojek++;
    }
}
Console.WriteLine($"Ilość trójek: {iloscTrojek}");

// Ilość liczb parzystych i nieparzystych
int parzyste = 0;
int nieparzyste = 0;
foreach (int element in tablica)
{
    if (element % 2 == 0)
    {
        parzyste++;
    }
    else
    {
        nieparzyste++;
    }
}
Console.WriteLine($"Liczby parzyste: {parzyste}");
Console.WriteLine($"Liczby nieparzyste: {nieparzyste}");

// Suma liczb parzystych i nieparzystych
int sumaParzystych = 0;
int sumaNieparzystych = 0;
foreach (int element in tablica)
{
    if (element % 2 == 0)
    {
        sumaParzystych += element;
    }
    else
    {
        sumaNieparzystych += element;
    }
}
Console.WriteLine($"Suma liczb parzystych: {sumaParzystych}");
Console.WriteLine($"Suma liczb nieparzystych: {sumaNieparzystych}");

// Zadanie 6: Funkcja gra - Kamień, papier, nożyce
Console.WriteLine("\n=== Zadanie 6: Gra Kamień, Papier, Nożyce ===");

string Gra(string gracz1, string gracz2)
{
    // Znormalizuj wejście
    gracz1 = gracz1.ToLower();
    gracz2 = gracz2.ToLower();
    
    // Remis
    if (gracz1 == gracz2)
    {
        return "remis";
    }
    
    // Gracz 1 wygrywa
    if ((gracz1 == "kamien" && gracz2 == "nozyce") ||
        (gracz1 == "papier" && gracz2 == "kamien") ||
        (gracz1 == "nozyce" && gracz2 == "papier"))
    {
        return "gracz 1";
    }
    
    // Gracz 2 wygrywa
    return "gracz 2";
}

// Testy funkcji gra
Console.WriteLine($"Gracz1: kamien, Gracz2: nozyce -> {Gra("kamien", "nozyce")}");
Console.WriteLine($"Gracz1: papier, Gracz2: kamien -> {Gra("papier", "kamien")}");
Console.WriteLine($"Gracz1: nozyce, Gracz2: papier -> {Gra("nozyce", "papier")}");
Console.WriteLine($"Gracz1: kamien, Gracz2: kamien -> {Gra("kamien", "kamien")}");
Console.WriteLine($"Gracz1: nozyce, Gracz2: kamien -> {Gra("nozyce", "kamien")}");
Console.WriteLine($"Gracz1: papier, Gracz2: nozyce -> {Gra("papier", "nozyce")}");
