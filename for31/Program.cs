int n = 15;
double a0 = 2;
double a;
Console.WriteLine($"a0={a0}");
for (int i = 1; i <= n; i++)
{
    a = 2 + 1 / a0;
    a0 = a;
    Console.WriteLine($"a{i}={a}");
}