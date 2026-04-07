Console.WriteLine("Loop output:");
Console.WriteLine();

for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"i = {i}");
}

Console.WriteLine();
Console.WriteLine("Loop breakdown:");
Console.WriteLine("- int i = 0: creates the loop variable and starts it at 0.");
Console.WriteLine("- i < 3: checks whether the loop should continue.");
Console.WriteLine("- i++: adds 1 after each iteration.");
Console.WriteLine();
Console.WriteLine("Step by step:");
Console.WriteLine("1. i starts at 0. 0 < 3 is true, so the loop prints i = 0.");
Console.WriteLine("2. i becomes 1. 1 < 3 is true, so the loop prints i = 1.");
Console.WriteLine("3. i becomes 2. 2 < 3 is true, so the loop prints i = 2.");
Console.WriteLine("4. i becomes 3. 3 < 3 is false, so the loop stops.");
