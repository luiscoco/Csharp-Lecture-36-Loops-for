Console.WriteLine("Numbers from 5 down to 0:");
Console.WriteLine();

for (int number = 5; number >= 0; number--)
{
    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("- number-- subtracts 1 after each iteration.");
Console.WriteLine("- The loop counts downward because the value gets smaller each time.");
Console.WriteLine("- A normal increment loop uses number++ and usually checks an upper limit.");
Console.WriteLine("- This loop uses a lower limit instead, so it stops after reaching 0.");
