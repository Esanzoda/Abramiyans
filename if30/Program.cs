int n = 998;
if (n < 10 && n % 2 == 0)
    Console.WriteLine("even one digit ");
else if (n < 10 && n % 2 != 0)
    Console.WriteLine("odd one digit");
else if (n < 100 && n % 2 == 0)
    Console.WriteLine("even two digit");
else if (n < 100 && n % 2 != 0)
    Console.WriteLine("odd two digit");
else if (n < 1000 && n % 2 == 0)
    Console.WriteLine("even three digit");
else if (n < 1000 && n % 2 != 0)
    Console.WriteLine("odd three digit");