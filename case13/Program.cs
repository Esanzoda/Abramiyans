int a = 1;
switch (a)
{
    case 1:
        Console.WriteLine(a);
        break;
    case 2:
        Console.WriteLine($"c={a * Math.Sqrt(2)}");
        break;
    case 3:
        Console.WriteLine($"h={(a * Math.Sqrt(2)) / 2}");
        break;
    case 4:
        Console.WriteLine($"{((a * Math.Sqrt(2)) * (a * Math.Sqrt(2)) / 2) / 2}");
        break;
}