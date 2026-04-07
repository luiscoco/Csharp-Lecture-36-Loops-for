# Lecture 36 Practice Prompts: Loops (`for`)

This workspace is organized into one folder per prompt.

- `Prompt01` to `Prompt19` and `Prompt25` are runnable `.NET 10` console apps.
- `Prompt20` to `Prompt24` and `Prompt26` to `Prompt28` are markdown-based solutions for exercises, explanations, and interactive practice modes.
- Every runnable console app now includes its own `README.md` with a short explanation of the project content and the main code snippet.

## Folder Guide

- `Prompt01-BasicForLoop` to `Prompt04-LoopExecutionFlow`: loop basics and execution flow
- `Prompt05-CustomIncrement` to `Prompt06-CountingBackwards`: custom iteration patterns
- `Prompt07-BreakExample` to `Prompt08-ContinueExample`: control flow with `break` and `continue`
- `Prompt09-ArrayIteration` to `Prompt10-IndexBasedAccess`: arrays and index-based looping
- `Prompt11-NestedLoopBasics` to `Prompt12-GridGeneration`: nested loops
- `Prompt13-InfiniteLoopProblem` to `Prompt15-IncorrectLoopCondition`: common mistakes and fixes
- `Prompt16-ImproveReadability` to `Prompt17-MeaningfulNaming`: readability and naming best practices
- `Prompt18-RealWorldRepetition` to `Prompt19-MultiplicationTable`: real-world style repetition examples
- `Prompt20-FixMyLoop` to `Prompt24-ExecutionFlowExplanation`: exercises and teaching material
- `Prompt25-RecapProject`: combined recap application
- `Prompt26-InteractiveCoachMode` to `Prompt28-CodeReviewMode`: reusable prompts for guided practice

## Run a Project

Use PowerShell from the workspace root:

```powershell
$env:DOTNET_CLI_HOME = (Get-Location).Path
$env:NUGET_PACKAGES = Join-Path (Get-Location).Path '.nuget\packages'
dotnet run --project .\Prompt01-BasicForLoop\
```
