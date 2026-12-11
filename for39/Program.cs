uint a = 7;
uint b = 7;

for (; a < b; a++)
{
    Console.Write($"{a}= ");
    for (int i = 0; i < a; i++)
    {
        Console.Write($"{a} ");
    }

    Console.WriteLine();
}