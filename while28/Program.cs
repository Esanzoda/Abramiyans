double n = 0.4;
double a1 = 2;
double a = n;

while (a >= n)
{
    a = 2 + (1 / a1);
    if (a - a1 < n)
    {
        Console.WriteLine($"ak ={a}  ak-1= {a1}");
        break;
    }

    a1 = a;
}