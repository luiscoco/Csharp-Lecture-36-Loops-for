# Prompt 22: Quiz Generator

## Multiple-Choice Questions

1. What does a `for` loop usually do best in C#?
   A. Repeat forever
   B. Repeat a known number of times
   C. Store values permanently
   D. Create classes
   Correct answer: `B`
   Brief explanation: `for` loops are ideal when the start, stop, and update are known.

2. In `for (int i = 0; i < 5; i++)`, what is `int i = 0`?
   A. The condition
   B. The update
   C. The initialization
   D. The output
   Correct answer: `C`
   Brief explanation: Initialization creates the loop variable and gives it a starting value.

3. In `for (int i = 0; i < 5; i++)`, when is `i < 5` checked?
   A. After the loop ends only
   B. Before each iteration
   C. Only once
   D. Never
   Correct answer: `B`
   Brief explanation: The condition is checked before every pass through the loop body.

4. What does `i++` do?
   A. Decreases `i` by 1
   B. Sets `i` to 0
   C. Increases `i` by 1
   D. Skips the loop
   Correct answer: `C`
   Brief explanation: `++` increments the variable by one.

5. How many times does `for (int i = 0; i < 3; i++)` run?
   A. 2
   B. 3
   C. 4
   D. Infinite
   Correct answer: `B`
   Brief explanation: It runs for `i = 0`, `1`, and `2`.

6. What is printed by `for (int i = 1; i <= 3; i++)`?
   A. `0 1 2`
   B. `1 2`
   C. `1 2 3`
   D. `1 2 3 4`
   Correct answer: `C`
   Brief explanation: `<= 3` includes the value `3`.

7. What does `break` do inside a loop?
   A. Skips one iteration
   B. Restarts the loop
   C. Ends the loop immediately
   D. Prints the loop variable
   Correct answer: `C`
   Brief explanation: `break` exits the loop right away.

8. What does `continue` do inside a loop?
   A. Ends the loop immediately
   B. Skips the rest of the current iteration
   C. Creates a nested loop
   D. Resets the counter
   Correct answer: `B`
   Brief explanation: `continue` jumps to the next iteration without finishing the current one.

9. What is a common use of nested loops?
   A. Reading one variable once
   B. Working with rows and columns
   C. Replacing methods
   D. Declaring arrays
   Correct answer: `B`
   Brief explanation: Nested loops are common for grids, tables, and coordinate pairs.

10. If `string[] names = { "Alice", "Bob" };`, what is the last valid index?
    A. `0`
    B. `1`
    C. `2`
    D. `names.Length`
    Correct answer: `B`
    Brief explanation: Arrays are zero-based, so a two-item array has indexes `0` and `1`.

11. What problem can `for (int i = 0; i < 5;)` cause?
    A. Compilation failure every time
    B. Infinite loop
    C. Array sorting
    D. Integer overflow immediately
    Correct answer: `B`
    Brief explanation: Without an update, `i` never changes and the condition can stay true forever.

12. Which condition prints `0` to `4`?
    A. `i <= 5`
    B. `i < 5`
    C. `i < 4`
    D. `i == 5`
    Correct answer: `B`
    Brief explanation: `i < 5` includes `0` through `4` and stops before `5`.

13. What is an off-by-one error?
    A. A loop that uses comments
    B. A variable that stores text
    C. A boundary mistake that runs one too many or one too few times
    D. A loop with two variables
    Correct answer: `C`
    Brief explanation: Off-by-one errors happen when loop limits are slightly wrong.

14. When is a short variable name like `i` acceptable?
    A. Never
    B. Only in classes
    C. In short, simple loops
    D. Only in nested loops
    Correct answer: `C`
    Brief explanation: Small counter loops often use `i`, but meaningful names are better when context matters.

15. Why is `names.Length` useful in a loop?
    A. It changes the array values
    B. It gives the correct number of elements
    C. It converts strings to numbers
    D. It sorts the array
    Correct answer: `B`
    Brief explanation: `Length` keeps the loop aligned with the actual array size.
