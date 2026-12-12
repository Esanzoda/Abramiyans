int a = 8;
int b = 6;
int c = 2;
int a2;
int k = 0;
while (b - c >= 0)
{
    b -= 2;
    a2 = a;
    while (a2 - c >= 0)
    {
        a2 -= 2;
        k++;
    }
}

Console.WriteLine(k);