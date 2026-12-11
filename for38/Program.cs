int n = 3;
int hj = 0;
int n2 = n;
Console.WriteLine(n++);
for (int i = 1; i <= n; i++)
{
    int hd = i;

    for (int j = n2; j > 1; j--)
    {
        hd *= i;
    }

    Console.WriteLine($"{i}^{n2}={hd}");
    hj += hd;
    n2--;
}

Console.WriteLine(hj);