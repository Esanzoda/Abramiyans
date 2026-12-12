double x = 0.5;

if (x > 0 && x < 1 || x > 2 && x < 3)
{
    x = 1;
}
else if (x > 1 && x > 2 || x > 3 && x < 4)
{
    x *= -1;
}
else
{
    x = 0;
}

Console.WriteLine(x);