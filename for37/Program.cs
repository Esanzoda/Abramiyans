int n = 3;
int hj = 0;
for (int i = 1; i <= n; i++)
{
    int hd = i;
    for (int j = 1; j < i; j++)
    {
        hd *= i;
    }

    Console.WriteLine($"i={i}^{i} ={hd}");

    hj += hd;
}

Console.WriteLine(hj);