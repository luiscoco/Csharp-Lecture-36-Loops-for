Console.WriteLine("Problem code:");
Console.WriteLine();
Console.WriteLine("""
for (int i = 0; i < 5;)
{
    Console.WriteLine(i);
}
""");

Console.WriteLine("Why it is infinite:");
Console.WriteLine("- i starts at 0.");
Console.WriteLine("- The condition i < 5 stays true.");
Console.WriteLine("- There is no increment, so i never changes.");
Console.WriteLine("- The loop keeps printing 0 forever.");

Console.WriteLine();
Console.WriteLine("Fixed code output:");
Console.WriteLine();

for (int i = 0; i < 5; i++)
{
    Console.WriteLine(i);
}

Console.WriteLine();
Console.WriteLine("Correction:");
Console.WriteLine("- Adding i++ updates the loop variable after each iteration.");
Console.WriteLine("- Once i becomes 5, the condition is false and the loop stops.");
