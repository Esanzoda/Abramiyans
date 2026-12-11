int x, y;
x = 2;
y = 3;

if (x == 0 && y == 0)
{
    Console.WriteLine(x);
}
else if (x >= 0 && y == 0)
{
    Console.WriteLine("1");
}
else if (y >= 0 && x == 0)
{
    Console.WriteLine("2");
}
else
{
    Console.WriteLine("3");
}