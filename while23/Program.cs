int a = 48;
int b = 18;
int c = 0;

while (b > 0)
{
    int mod = a % b;
    c = b;
    b = mod;
    a = c;
}

Console.WriteLine(c);