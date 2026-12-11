int n = 1234;
int rN = 0;
int rO = 0;
while (n > 0)
{
    rO = n % 10;
    rN = (rN *= 10) + rO;
    n /= 10;
    Console.WriteLine(rO);
    Console.WriteLine(n);
}

Console.WriteLine(rN);