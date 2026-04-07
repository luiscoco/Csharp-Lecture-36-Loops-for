string[] names = { "Alice", "Bob", "Charlie" };

Console.WriteLine("Names in the array:");
Console.WriteLine();

for (int index = 0; index < names.Length; index++)
{
    Console.WriteLine(names[index]);
}

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("- names.Length gives the total number of items in the array.");
Console.WriteLine("- Using index < names.Length keeps the index inside the valid range.");
Console.WriteLine("- If the condition is too large, such as index <= names.Length, the program will try to access a position that does not exist.");
Console.WriteLine("- If the condition is too small, some names will never be printed.");
