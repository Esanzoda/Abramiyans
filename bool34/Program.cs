int x = 2;
int y = 7;

var xn = x % 2 != 0 && y % 2 == 0;
var xch = x % 2 == 0 && y % 2 != 0;

Console.WriteLine(xn || xch);