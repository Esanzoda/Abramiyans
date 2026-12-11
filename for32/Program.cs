int n = 18;
double a0 = 1;
double a;

for (int i = 1; i <= n; i++)
{
    a = (a0 + 1) / i;
    a0 = a;
    Console.WriteLine($"a{i}={a}");
}