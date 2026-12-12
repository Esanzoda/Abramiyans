double a1 = 2;
double b1 = 3;
double c1 = 8;

double a2 = 4;
double b2 = 1;
double c2 = 6;

double d = a1 * b2 - a2 * b1;

double x = (c1 * b2 - c2 * b1) / d;
double y = (a1 * c2 - a2 * c1) / d;

Console.WriteLine(d);
Console.WriteLine(x);
Console.WriteLine(y);
Console.WriteLine($"c1={a1 * x + b1 * y}"); 
Console.WriteLine($"c1={a2 * x + b2 * y}");