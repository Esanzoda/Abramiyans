int n = 8;
int f1 = 1;
int f2 = 1;
int f = 0;

int i = 2;
while (f < n)
{
    f = f1 + f2;
    f1 = f2;
    f2 = f;
    i++;
}

Console.WriteLine($"f{i}");