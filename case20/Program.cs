int d = 18;
int m = 1;

switch (m)
{
    case 1:
        if (d > 19)
            Console.WriteLine("Vodoley");
        else
            Console.WriteLine("kozerok");
        break;
    case 2:
        if (d < 19)
            Console.WriteLine("Vodoley");
        else
            Console.WriteLine("ribi");
        break;
    case 3:
        if (d < 21)
            Console.WriteLine("ribiv");
        else
            Console.WriteLine("oven");
        break;
    case 4:
        if (d < 20)
            Console.WriteLine("oven");
        else
            Console.WriteLine("telets");
        break;
    case 5:
        if (d < 21)
            Console.WriteLine("telets");
        else
            Console.WriteLine("bliznets");
        break;
    case 6:
        if (d < 22)
            Console.WriteLine("bliznets");
        else
            Console.WriteLine("rak");
        break;
    case 7:
        if (d < 23)
            Console.WriteLine("rak");
        else
            Console.WriteLine("lev");
        break;
    case 8:
        if (d < 23)
            Console.WriteLine("lev");
        else
            Console.WriteLine("deva");
        break;
    case 9:
        if (d < 23)
            Console.WriteLine("deva");
        else
            Console.WriteLine("vesi");
        break;
    case 10:
        if (d < 23)
            Console.WriteLine("vesi");
        else
            Console.WriteLine("skorpion");
        break;
    case 11:
        if (d < 23)
            Console.WriteLine("skorpion");
        else
            Console.WriteLine("strelets");
        break;
    case 12:
        if (d < 22)
            Console.WriteLine("strelets");
        else
            Console.WriteLine("kozerok");
        break;
}