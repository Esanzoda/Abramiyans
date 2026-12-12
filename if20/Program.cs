int a = 3;
int b = 1;
int c = 4;
int m = -1;
int disB = a - b;
int disC = a - c;
if (disB < 0)
{
    disB *= m;
}

if (disC < 0)
{
    disC *= m;
}

if (disC < disB)
{
    Console.WriteLine($"c={disC}");
}
else
{
    Console.WriteLine($"b={disB}");
}