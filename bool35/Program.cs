int x1 = 1;
int y1 = 1;

int x2 = 2;
int y2 = 6;

var black1 = x1 % 2 == 1 && y1 % 2 == 1 || x1 % 2 == 0 && y2 % 2 == 0;
var black2 = x2 % 2 == 1 && y2 % 2 == 1 || x2 % 2 == 0 && y2 % 2 == 0;

var white1 = x1 % 2 == 1 && y1 % 2 == 0 || x1 % 2 == 0 && y2 % 2 == 1;
var white2 = x2 % 2 == 1 && y2 % 2 == 0 || x2 % 2 == 0 && y2 % 2 == 1;

Console.WriteLine(black1 && black2 || white1 && white2);