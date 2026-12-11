int n = 6;
int i = 1;
int sh = 0;
while (i < n)
{
    if (n % i == 0)
    {
        sh++;
    }

    i++;
}

if (sh > 2)
{
    Console.WriteLine(false);
}
else
{
    Console.WriteLine(true);
}