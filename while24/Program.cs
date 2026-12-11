int n = 4;
int f1 = 1;
int f2 = 1;
int f = 0;
int i = 1;
while (i++ <= n)
{
    f = f1 + f2;
    f1 = f2;
    f2 = f;
}

if (f == n)
{
    Console.WriteLine(true);
}
else
{
    Console.WriteLine(false);
}