double n = 0.7;
double a1 = 1;
double a2 = 2;
double a = n;
while (a >= n)
{
    a = (a1 + 2 * a2) / 3;
    Console.WriteLine(a);
    if (a - a2 < n)
    {
        Console.WriteLine($"ak={a}");
        Console.WriteLine($"ak-1={a2}");
    }

    a1 = a2;
    a2 = a;
}