int n = 7;
int f1 = 1;
int f2 = 1;
int f = 0;
int nfbig;
int i = 3;
while (i <= n)
{
    f = f1 + f2;
    Console.WriteLine($"f{i}={f}");
    f1 = f2;
    f2 = f;
    if (f > n)
    {
        nfbig = f;
        Console.WriteLine(nfbig);
        break;
    }

    i++;
}