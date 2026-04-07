string[] names = { "Alice", "Bob", "Charlie" };

Console.WriteLine("Index and value:");
Console.WriteLine();

for (int index = 0; index < names.Length; index++)
{
    Console.WriteLine($"Index {index}: {names[index]}");
}

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("- Indexing means accessing array elements by their position.");
Console.WriteLine("- names[0] is the first item, names[1] is the second, and so on.");
Console.WriteLine("- Arrays use zero-based indexing, so counting starts at 0 instead of 1.");
Console.WriteLine("- Zero-based indexing matches how offsets work in memory and in many programming languages.");
