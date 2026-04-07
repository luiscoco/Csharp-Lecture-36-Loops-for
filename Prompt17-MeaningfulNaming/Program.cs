Console.WriteLine("Countdown to a lesson break:");
Console.WriteLine();

for (int minuteRemaining = 5; minuteRemaining >= 1; minuteRemaining--)
{
    Console.WriteLine($"{minuteRemaining} minute(s) remaining");
}

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("- A meaningful name like minuteRemaining makes the purpose of the variable obvious.");
Console.WriteLine("- Meaningful names are better when the variable represents a real concept.");
Console.WriteLine("- Short names like i are acceptable for small, simple counters in short loops.");
