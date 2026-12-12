int n = 10;
int a1 = 1;
int a2 = 2;
int a;
for (int i = 3; i <= n; i++)
{
    a = (a1 + 2 * a2) / 3;
    Console.WriteLine($"a{i}={a}");
    a1 = a2;
    a2 = a;
  
}