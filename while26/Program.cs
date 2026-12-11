int n = 5;
int f1 = 1;
int f2 = 1;
int f = 0;
while (f < n)
{
    f = f2 + f1;
    f2 = f1;
    f1 = f;
}

Console.WriteLine("k-1 " + f2);
Console.WriteLine($"k+1 {f1 + f2} ");