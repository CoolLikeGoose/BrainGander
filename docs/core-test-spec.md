# Core test specification

Status: **approved by the author** (workflow step 1, "Red"). Tests are written from this list.

Conventions:

- Tests pass explicit `MemoryOptions` with tiny tapes (3 to 16 cells) unless a test is about defaults.
- "State" means the machine snapshot: instruction position, pointer, cells, step count, status, output so far, input position.
- Statuses used below: `Running`, `Halted`, `WaitingForInput`, `Error(kind, instruction position)`.

## 1. Compilation

| # | Case | Expectation |
|---|------|-------------|
| 1.1 | Empty source | Program has no instructions; machine is `Halted` on the first `Step()` |
| 1.2 | Source with only comments | Same as empty |
| 1.3 | Comments between commands | Only the eight commands become instructions |
| 1.4 | Instruction positions | Each instruction keeps its index in the original text, comments included |
| 1.5 | Matching brackets | `[` and `]` know each other, nested pairs match innermost first |
| 1.6 | Unmatched `[` | Compile error carrying the position of that `[` |
| 1.7 | Unmatched `]` | Compile error carrying the position of that `]` |
| 1.8 | Several bracket errors in one source | Compilation returns a result with a list of all errors (no exception) |

## 2. Single commands

| # | Case | Expectation |
|---|------|-------------|
| 2.1 | `+` | Current cell increases by 1 |
| 2.2 | `-` | Current cell decreases by 1 |
| 2.3 | `>` | Pointer moves right |
| 2.4 | `<` | Pointer moves left |
| 2.5 | `.` | Current cell value is sent to output |
| 2.6 | `,` with input available | Next input value is stored in the current cell |
| 2.7 | One `Step()` | Executes exactly one command; step count grows by 1 |
| 2.8 | After the last command | Status becomes `Halted` |
| 2.9 | `Step()` on a halted machine | State does not change |

## 3. Loops

| # | Case | Expectation |
|---|------|-------------|
| 3.1 | `[` on a zero cell | Jumps past the matching `]` |
| 3.2 | `[` on a non-zero cell | Enters the loop |
| 3.3 | `]` on a non-zero cell | Jumps back to the loop start |
| 3.4 | `]` on a zero cell | Continues after the loop |
| 3.5 | `[-]` on a cell holding 5 | Cell becomes 0 |
| 3.6 | `++++[>++<-]` | Cell 1 holds 8, cell 0 holds 0 |
| 3.7 | Nested loops | Inner loop runs fully for each outer iteration (product of counts) |
| 3.8 | `++++++++[>++++++++<-]>+.` | Outputs the value 65 |
| 3.9 | Well-known Hello World program | Outputs `Hello World!` plus newline. Use a program verified against another interpreter |
| 3.10 | `+[]` | Covered by 7.1 |

## 4. Cell arithmetic

Wrap, 8-bit:

| # | Case | Expectation |
|---|------|-------------|
| 4.1 | 255, then `+` | 0 |
| 4.2 | 0, then `-` | 255 |

Saturate, 8-bit:

| # | Case | Expectation |
|---|------|-------------|
| 4.3 | 255, then `+` | stays 255 |
| 4.4 | 0, then `-` | stays 0 |

Error, 8-bit:

| # | Case | Expectation |
|---|------|-------------|
| 4.5 | 255, then `+` | `Error(Overflow)` at that instruction |
| 4.6 | 0, then `-` | `Error(Underflow)` at that instruction |

Other widths:

| # | Case | Expectation |
|---|------|-------------|
| 4.7 | 16-bit wrap: 65535, then `+` | 0 |
| 4.8 | 16-bit: a loop that reaches 300 | Cell holds 300 |
| 4.9 | 32-bit wrap: max value, then `+` | 0 |
| 4.10 | `.` on a cell wider than 8 bits | `IOutput` receives the full value; showing it is up to the output |

Writing a value into a cell (`SetCurrentValue`, used by `,`) follows the same overflow mode as arithmetic. Cells are unsigned.

| # | Case | Expectation |
|---|------|-------------|
| 4.11 | 8-bit wrap, write 300 | Cell holds 44 |
| 4.12 | 8-bit saturate, write 300 | Cell holds 255 |
| 4.13 | 8-bit error, write 300 | `TapeStatus.Overflow`, cell unchanged |
| 4.14 | 8-bit, write -1 | wrap: 255; saturate: 0; error: `TapeStatus.Underflow`, cell unchanged |
| 4.15 | Machine with a real tape in error mode, `,` with input 300 | `Error(Overflow)` at that instruction, step not counted |

## 5. Tape

| # | Case | Expectation |
|---|------|-------------|
| 5.1 | Default options | 64 cells, 8-bit, wrap, fixed, not circular |
| 5.2 | Fixed, `<` at cell 0 | `Error(PointerOutOfBounds)` |
| 5.3 | Fixed, `>` at the last cell | `Error(PointerOutOfBounds)` |
| 5.4 | Circular, `<` at cell 0 | Pointer goes to the last cell |
| 5.5 | Circular, `>` at the last cell | Pointer goes to cell 0 |
| 5.6 | Growing, `>` past the end | Tape gets a new zero cell, pointer moves onto it |
| 5.7 | Growing, `<` at cell 0 | `Error(PointerOutOfBounds)` |
| 5.8 | Tape of size 1 | All three modes behave as defined (circular stays on cell 0) |

## 6. Input and output

| # | Case | Expectation |
|---|------|-------------|
| 6.1 | Prefilled input | `,` reads values in order |
| 6.2 | Interactive run, input exhausted | Status `WaitingForInput`, position unchanged |
| 6.3 | Value supplied while waiting | Machine continues from the same `,` |
| 6.4 | Non-interactive run, input exhausted | `,` stores the end-of-input value, default 0 |
| 6.5 | Several `.` | Output keeps the order |

## 7. Step limit and errors

| # | Case | Expectation |
|---|------|-------------|
| 7.1 | Limit of 100, endless loop `+[]` | `Error(StepLimitExceeded)`; step count is exactly 100; the error points at the instruction that would have run next |
| 7.2 | Any error | Status is final: further `Step()` does not change the state |
| 7.3 | Error details | Error carries its kind and the instruction position |
| 7.4 | Default limit | `BfMachine.DefaultStepLimit` is 10,000,000 |
| 7.5 | Program that needs exactly N steps, limit N | `Halted`, not an error (the limit is checked before a step runs) |
| 7.6 | Tape reports Overflow, Underflow, or OutOfBounds | Error with the matching kind (`Overflow`, `Underflow`, `PointerOutOfBounds`) at that instruction; the failed step is not counted and the tape stays unchanged |

## 8. Step journal and step back

| # | Case | Expectation |
|---|------|-------------|
| 8.1 | Run N steps, step back N times | State equals the initial state |
| 8.2 | Back after `+`, `-`, `>`, `<` | Cells and pointer restored |
| 8.3 | Back after `.` | Last output value removed |
| 8.4 | Back after `,` | Old cell value and input position restored |
| 8.5 | Saturate: 255, `+`, back | Cell is 255 again (not 254) |
| 8.6 | Back across a taken and a not-taken `[` | Instruction position restored exactly |
| 8.7 | Back across `]` jumps | Instruction position restored exactly |
| 8.8 | Back after an error | Error cleared, state before the failing step |
| 8.9 | Capacity 3, run 5 steps | Three steps back are possible, the fourth is refused |
| 8.10 | Step back at the very start | Refused, state unchanged |
| 8.11 | Forward again after back | Reproduces the same states and output |
| 8.12 | Back after the growing tape grew | Pointer and values restored; the tape keeps its larger length |
| 8.13 | Back across `WaitingForInput` | Machine returns to the state before the `,` |

## 9. Snapshot and determinism

| # | Case | Expectation |
|---|------|-------------|
| 9.1 | Snapshot is immutable | Later steps do not change an earlier snapshot |
| 9.2 | Same source, input, options, run twice | Identical output and final state |
| 9.3 | Same program in different run speeds or slicing | Identical result (steps executed in many small batches vs. one batch) |