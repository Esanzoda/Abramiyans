int a = 3;
int b = 12;
int c = 11;

int d = (b * b) - 4 * a * c;

double x1 = (-b - Math.Sqrt(d)) / (2 * a);
double x2 = (-b + Math.Sqrt(d)) / (2 * a);
Console.WriteLine($"x1={x1}  x2={x2}");