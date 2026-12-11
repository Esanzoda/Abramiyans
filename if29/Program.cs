int n = -2;
if (n == 0)
    Console.WriteLine("zero");
else if (n < 0 && n % 2 == 0)
    Console.WriteLine("negative even digit");
else if (n < 0 && n % 2 != 0)
    Console.WriteLine("negative odd digit");
    
else if (n > 0 && n % 2 == 0)
    Console.WriteLine("positive even digit");
else
    Console.WriteLine("positive odd digit");