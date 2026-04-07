# Prompt 18: Real-World Repetition

## Project Goal

This project simulates sending `5` notifications with a `for` loop.

## Main Code Snippet

```csharp
for (int notificationNumber = 1; notificationNumber <= 5; notificationNumber++)
{
    Console.WriteLine($"Sending notification #{notificationNumber}");
}
```

## Code Explanation

- A `for` loop is a good fit because the task repeats a known number of times.
- The loop variable keeps track of which notification is being sent.
- This pattern appears in real applications for emails, alerts, reminders, and scheduled jobs.
- The loop removes the need to write the same line of code five times.

## Project Files

- `Program.cs`: notification simulation and explanation.
- `Prompt18-RealWorldRepetition.csproj`: `.NET 10` console app configuration.
