int n = 214;
int n1 = n / 100;
int n2 = n % 100 / 10;
int n3 = n % 10;
switch (n1)
{
    case 1:
        Console.Write("one");
        break;
    case 2:
        Console.Write("two");
        break;
    case 3:
        Console.Write("three");
        break;
    case 4:
        Console.Write("four");
        break;
    case 5:
        Console.Write("five");
        break;
    case 6:
        Console.Write("six");
        break;
    case 7:
        Console.Write("seven");
        break;
    case 8:
        Console.Write("eight");
        break;
    case 9:
        Console.Write("nine");
        break;
}

Console.Write(" hundred ");
switch (n2)
{
    case 0:
        switch (n3)
        {
            case 1:
                Console.Write("one");
                break;
            case 2:
                Console.Write("two");
                break;
            case 3:
                Console.Write("three");
                break;
            case 4:
                Console.Write("four");
                break;
            case 5:
                Console.Write("five");
                break;
            case 6:
                Console.Write("six");
                break;
            case 7:
                Console.Write("seven");
                break;
            case 8:
                Console.Write("eight");
                break;
            case 9:
                Console.Write("nine");
                break;
        }

        break;
    case 1:
        switch (n3)
        {
            case 1:
                Console.Write("eleven");
                break;
            case 2:
                Console.Write("twelve");
                break;
            case 3:
                Console.Write("thirteen");
                break;
            case 4:
                Console.Write("fourteen");
                break;
            case 5:
                Console.Write("fifteen");
                break;
            case 6:
                Console.Write("sixteen");
                break;
            case 7:
                Console.Write("seventeen");
                break;
            case 8:
                Console.Write("eighteen");
                break;
            case 9:
                Console.Write("nineteen");
                break;
        }

        break;
    case 2:
        Console.Write(" twenty ");
        break;
    case 3:
        Console.Write(" thirty ");
        break;
    case 4:
        Console.Write(" fourty ");
        break;
    case 5:
        Console.Write(" fifty ");
        break;
    case 6:
        Console.Write(" sixty ");
        break;
    case 7:
        Console.Write(" seventy ");
        break;
    case 8:
        Console.Write(" eighty ");
        break;
    case 9:
        Console.Write(" ninety ");
        break;
}