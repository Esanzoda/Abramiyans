int a = 10;
int b = 15;
for (int i = 1; a < b; a++)
{
    Console.Write($"{a}=");
    for (int j = 1; j <= i; j++)
    {
        Console.Write($" {a}");
    }

    Console.WriteLine();
    i++;
}