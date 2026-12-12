int year = 2027;

if (year % 4 == 0)
{
    Console.WriteLine($"{year}={366}");
}
else
{
    Console.WriteLine($"{year}={365}");
}