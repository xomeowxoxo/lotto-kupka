Console.WriteLine("Hello, World!");

Random random = new Random();

var liczba = 6; // typ rozpoznany po pierwszym użyciu

int liczbawylosowana = random.Next(1, 50);
int liczbawylosowana2 = random.Next(50);

// przeciążenie metody Next
Console.WriteLine(liczbawylosowana);

Console.WriteLine("Podaj liczbę");
int liczbawpisywana = int.Parse(Console.ReadLine());

// konwersja string na int
if (liczbawpisywana == liczbawylosowana)
{
    Console.WriteLine("Trafione");
}
else
{
    Console.WriteLine("Spróbuj jeszcze raz");
}

Console.WriteLine("Zgadywanie 10 razy");

for (int i = 0; i < 10; i++)
{
    Console.WriteLine("Podaj " + i + " liczbę");

    liczbawpisywana = int.Parse(Console.ReadLine());

    if (liczbawylosowana == liczbawpisywana)
    {
        Console.WriteLine("Udało się");
        break;
    }

    if (liczbawpisywana > liczbawylosowana)
    {
        Console.WriteLine("Wpisano za dużo");
    }
    else
    {
        Console.WriteLine("Wpisano za mało");
    }
}
Console.WriteLine("Zgadywanie tak długo aż zgadniesz");
liczbawpisywana = -5;
while (liczbawpisywana != liczbawylosowana)

{
    Console.WriteLine("Podaj liczbę");
    liczbawpisywana = int.Parse(Console.ReadLine());

    if (liczbawylosowana == liczbawpisywana)
    {
        Console.WriteLine("Udało się");
        break;
    }

    if (liczbawpisywana > liczbawylosowana)
    {
        Console.WriteLine("Wpisano za dużo");
    }
    else
    {
        Console.WriteLine("Wpisano za mało");
    }
}
Console.WriteLine("Brawo udało się");
Console.ReadLine();
