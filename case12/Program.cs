int n = 4;
int r = 4;
switch (n)
{
    case 1:
        Console.WriteLine(r);
        break;
    case 2:
        Console.WriteLine($"d={2 * r}");
        break;
    case 3:
        Console.WriteLine($"l={2 * 3.14 * r}");
        break;
    case 4:
        Console.WriteLine($"s={3.14 * (r * r)}");
        break;
}