int a, b, c;
a = 5;
b = 5;
c = 7;
double a2, b2, c2;
a2 = Math.Pow(a, 2);
b2 = Math.Pow(b, 2);
c2 = Math.Pow(c, 2);

Console.WriteLine(a2 == b2 + c2 | b2 == a2 + c2 | c2 == b2 + a2);