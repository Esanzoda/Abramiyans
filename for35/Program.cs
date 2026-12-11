int n = 5;
int a1 = 1;
int a2 = 2;
int a3 = 3;
int a;

Console.WriteLine($"a1={a1}");
Console.WriteLine($"a2={a2}");
Console.WriteLine($"a2={a2}");

for (int i = 4; i < n; i++)
{
    a = a3 + a2 - (2 * a1);
    a1 = a2;
    a2 = a3;
    a3 = a;
    Console.WriteLine($"a{i}={a}");
}