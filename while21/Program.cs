int n = 222;
int nd;
int f = 0;
while (n > 0)
{
    nd = n % 10;
    n /= 10;
    if (nd % 2 != 0)
    {
        f++;
    }
}

if (f > 0)
{
    Console.WriteLine("false");
}
else
{
    Console.WriteLine("true");
}