Console.WriteLine("3x3 grid:");
Console.WriteLine();

for (int row = 1; row <= 3; row++)
{
    for (int column = 1; column <= 3; column++)
    {
        Console.Write("* ");
    }

    Console.WriteLine();
}

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("- The outer loop represents rows.");
Console.WriteLine("- The inner loop represents columns inside each row.");
Console.WriteLine("- This pattern is useful for tables, game boards, seat maps, and image-style grids.");
