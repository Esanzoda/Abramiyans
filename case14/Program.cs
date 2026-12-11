int a = 1;
switch (a)
{
    case 1:
        Console.WriteLine(a);
        break;
    case 2:
        Console.WriteLine($"r1={a * Math.Sqrt(3 / 6)}");
        break;
    case 3:
        Console.WriteLine($"r2={2 * (a * Math.Sqrt(3 / 6))}");
        break;
    case 4:
        Console.WriteLine($"{(a * a) * Math.Sqrt(3 / 4)}");
        break;
}