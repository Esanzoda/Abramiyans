int x = -2;
int f;
if (x <= 0)
{
    f = x * -1;
}
else if (x > 0 && x < 2)
{
    f = x * x;
}
else
{
    f = 4;
}

Console.WriteLine(f);