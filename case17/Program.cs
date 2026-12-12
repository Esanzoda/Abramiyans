int n = 19;
if (n >= 10 && n < 20)
{
    switch (n)
    {
        case 10:
            Console.Write("ten ");
            break;
        case 11:
            Console.Write("eleven ");
            break;
        case 12:
            Console.Write("twelve ");
            break;
        case 13:
            Console.Write("thirteen ");
            break;
        case 14:
            Console.Write("fourteen ");
            break;
        case 15:
            Console.Write("fifteen ");
            break;
        case 16:
            Console.Write("sixteen ");
            break;
        case 17:
            Console.Write("seventeen ");
            break;
        case 18:
            Console.Write("eighteen ");
            break;
        case 19:
            Console.Write("nineteen ");
            break;
    }
}
else
{
    int n1 = n / 10;
    int n2 = n % 10;
    switch (n1)
    {
        case 2:
            Console.Write("twenty ");
            break;
        case 3:
            Console.Write("thirty ");
            break;
        case 4:
            Console.Write("forty ");
            break;
        case 5:
            Console.Write("fifty ");
            break;
        case 6:
            Console.Write("sisty ");
            break;
    }

    switch (n2)
    {
        case 1:
            Console.Write("one ");
            break;
        case 2:
            Console.Write("rwo ");
            break;
        case 3:
            Console.Write("three ");
            break;
        case 4:
            Console.Write("four ");
            break;
        case 5:
            Console.Write("five ");
            break;
        case 6:
            Console.Write("six ");
            break;
        case 7:
            Console.Write("seven ");
            break;
        case 8:
            Console.Write("eight ");
            break;
        case 9:
            Console.Write("nine ");
            break;
    }
}

Console.WriteLine("learning task");