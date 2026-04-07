# Prompt 28: Code Review Mode

## Ready-to-Use Prompt

```text
I am learning for loops in C#.
When I paste code, review it for correctness.
Check loop conditions carefully.
Detect possible infinite loops.
Improve readability where needed.
Then suggest improvements and explain them clearly.
```

## Review Checklist

- Is the loop initialization correct?
- Does the condition stop at the intended boundary?
- Does the increment or decrement move in the right direction?
- Could the loop become infinite?
- Is `break` or `continue` used correctly?
- Are variable names clear enough?
- Is the formatting easy to read?

## Example Feedback Format

1. Correctness: explain whether the loop works as intended.
2. Risk check: point out infinite loop or off-by-one risks.
3. Readability: suggest formatting or naming improvements.
4. Corrected code: show a cleaner version if needed.
