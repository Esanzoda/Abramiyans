int n = 1984;
int m = (n + 8) % 12;
switch (n % 10)
{
    case 0:
    case 1:
        Console.WriteLine(" green");
        break;
    case 2:
    case 3:
        Console.WriteLine(" red");
        break;
    case 4:
    case 5:
        Console.WriteLine(" yellow");
        break;
    case 6:
    case 7:
        Console.WriteLine(" white");
        break;
    case 8:
    case 9:
        Console.WriteLine(" black");
        break;
}

switch (m)
{
    case 0:
        Console.WriteLine("krica");
        break;
    case 1:
        Console.WriteLine("karova");
        break;
    case 2:
        Console.WriteLine("tigr");
        break;
    case 3:
        Console.WriteLine("zayats");
        break;
    case 4:
        Console.WriteLine("drakon");
        break;
    case 5:
        Console.WriteLine("zmai");
        break;
    case 6:
        Console.WriteLine("loshad");
        break;
    case 7:
        Console.WriteLine("ovtsi");
        break;
    case 8:
        Console.WriteLine("obezyana");
        break;
    case 9:
        Console.WriteLine("kuritsa");
        break;
    case 10:
        Console.WriteLine("sobaka");
        break;
    case 11:
        Console.WriteLine("svinyi");
        break;
}