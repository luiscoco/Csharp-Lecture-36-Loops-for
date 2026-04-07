Console.WriteLine("Loop with the wrong condition:");
Console.WriteLine();

bool printedAnything = false;

for (int number = 0; number > 5; number++)
{
    printedAnything = true;
    Console.WriteLine(number);
}

if (!printedAnything)
{
    Console.WriteLine("(no output)");
}

Console.WriteLine();
Console.WriteLine("Corrected loop:");
Console.WriteLine();

for (int number = 0; number < 5; number++)
{
    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("- The wrong condition is number > 5.");
Console.WriteLine("- Because number starts at 0, the condition is false immediately, so the loop never runs.");
Console.WriteLine("- To avoid similar mistakes, make sure the start value, condition, and update all work in the same direction.");
