Console.WriteLine("Even numbers from 0 to 10:");
Console.WriteLine();

for (int number = 0; number <= 10; number += 2)
{
    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("- The loop starts at 0, which is even.");
Console.WriteLine("- number += 2 jumps from one even number to the next.");
Console.WriteLine("- Odd numbers are skipped because the loop never lands on 1, 3, 5, 7, or 9.");
Console.WriteLine("- Changing the increment changes how the loop moves through the sequence.");
