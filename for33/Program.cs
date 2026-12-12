int n = 6;
int f1 = 1;
int f2 = 1;
int f = 0;
Console.WriteLine($"f1={f1}");
Console.WriteLine($"f2={f2}");

for (int i = 3; i <= n; i++)
{
    f = f1 + f2;
    f1 = f2;
    f2 = f;
    Console.WriteLine($"f{i}={f}");
}