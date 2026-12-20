# BrainGander

BrainGander is a WPF IDE for Brainfuck ("gander": a male goose, and a look at the brain) with an animated visualization of execution (tape, pointer, current instruction), step-by-step debugging with step back, and a task list with a learning track.
Portfolio project: every part must be readable and explainable by its author.

v1 = core, IDE, visualization, tasks. Everything in **Backlog** at the bottom is outside v1.

## Solution layout

- `Bf.Core`: parser, virtual machine, memory, step journal. Holds no reference to WPF or any UI.
- `Bf.Core.Tests`: xUnit tests for the core.
- `Bf.App`: WPF, MVVM. CommunityToolkit.Mvvm for view models, Microsoft.Extensions.DependencyInjection for wiring.
- `Bf.Tasks` (stage 4): task loading and checking on top of `Bf.Core`.

Dependencies point one way: `Bf.App` and `Bf.Tasks` depend on `Bf.Core`. The core stays UI-free so the app, the task checker, tests, and a future MCP server reuse the same machine.

## Core semantics

Each rule has its reason next to it; keep the reason when editing.

- **Strict standard Brainfuck.** Eight commands `+ - < > [ ] . ,`; every other character is a comment. Full compatibility with other interpreters. Breakpoints and editor features live outside the code text.
- **One command, one step.** `Step()` executes exactly one source command. The visualization shows every command, so commands stay unfused.
- **Deterministic.** Same code, input, and `MemoryOptions` produce the same result every run.
- **Step limit.** Every run carries a step limit (default 10,000,000, configurable) so loops end. Reaching it is an error state.
- **Errors are a final machine state.** The machine halts with the offending instruction and a short message. Step back remains available after an error. A step that ends in an error is not counted and changes nothing. The step limit is checked before a step runs, so a program that needs exactly the limit still halts normally. The error is a `RuntimeError(Kind, InstructionIndex)` exposed by the machine.
- **Step journal.** Each step appends a small record (previous instruction position, pointer, cell index with its old value, input and output flags) to a ring buffer (default 10,000 records). Step back applies a record in reverse. The journal holds old values, so step back works in every memory mode (saturating arithmetic and `,` cannot be undone arithmetically).
- **Jump targets.** `JumpTarget` is the instruction index of the matching bracket. A taken jump (in either direction) continues with the instruction after that bracket.
- **Compile-time errors.** Unmatched brackets fail at compile time with the position of the bracket. Compilation returns a result with a list of errors (no exception), so the editor can underline all of them.
- **Halted or errored machine.** `Step()` changes nothing and returns the current status.

### Memory

`MemoryOptions` defaults: 64 cells, 8-bit, wrap on overflow, fixed non-circular tape. Everything is configurable per project:

- tape size
- cell width: 8, 16, or 32 bits
- overflow: wrap, saturate, or error
- tape: fixed, growing, or circular

Cells are unsigned. Values written into a cell (`,`) follow the same overflow mode as `+` and `-`. On a non-circular tape, a pointer outside the bounds is a runtime error. Memory sits behind `ITape`; each mode is its own implementation.
Tests pass explicit `MemoryOptions` with tiny tapes (8 to 16 cells) so boundaries are easy to hit.

### Input and output

- Input comes from a prefilled buffer first. When it runs out, an interactive run pauses and asks for more; a non-interactive run (tasks, tests) stores the end-of-input value, 0 by default (configurable).
- The core works with numbers only. Text adapters (input field, text output) convert between text and numbers. v1 supports ASCII (0 to 127); UTF-8 is a possible later setting. The encoding is always chosen explicitly, never taken from the system locale.
- `.` passes the full cell value to `IOutput`; each output (text panel, picture) decides how to show it.
- Input and output go through `IInput` and `IOutput`, so console, IDE, and task checker plug into the same core.

## Workflow

Work in this order; each step ends on its criterion. Behavior of the core is specified in `docs/core-test-spec.md`; read it before writing or changing core tests.

1. **Red.** New behaviour starts as a failing test. The author approves the test cases before any implementation. Done when the test fails for the expected reason.
2. **Green.** Implement until the whole suite passes. Done when every test is green.
3. **Report.** Summarize the diff in plain words: what changed and why. Done when the author can explain each changed file.
4. **Log.** When the author corrects a mistake of the agent, the agent adds an entry to `docs/ai-log.md` in the format at the top of that file: what went wrong and what the author changed. Entries cover author corrections only; the agent writes nothing there about its own finished work. Done when the entry exists and the author has read it.

## Code conventions

- Comments explain why something is done; working notes and reasoning stay out of the code.
- Placeholders for unfinished behavior throw `NotImplementedException` with a message naming the section that implements it.

## App conventions

- MVVM. Views contain no logic; view models run without WPF.
- The tape view binds to a window of about 32 cells around the pointer; the full collection stays in the core.
- Execution runs on a timer or a background task; the UI thread stays free.
- After an error the UI disables forward stepping; step back stays enabled.
- v1 has the animated run mode with several speeds.
- Layout is fixed: collapsible left panel (recent projects, memory settings), editor in the center, tape at the bottom, input and output on the right, debugger-style icon buttons on top.
- Theme: retro amber. Colors, fonts, and sizes come from theme resource dictionaries; views reference theme keys. Reference mockups: FigCraft file `Thoghts.figcraft`, page `Mockups`, frame `v2`.
- Syntax highlighting groups: `+ -`, `< >`, `. ,`, `[ ]`. A bracket pair gets a frame only while the caret sits on one of the brackets.

## Files

- Project file: its own JSON format holding source, input, and memory options. Plain `.bf` is supported for import and export.
- Tasks: one JSON file per task in `tasks/` with title, statement, hints, starter code, tests (input to expected output, exact match), and a step limit. The learning track is an ordered set of tasks: commands, loops, clearing a cell, addition, printing text.

## Backlog (outside v1)

- loop nesting depth counter, cell access heatmap, step timeline (built on the step journal)
- fast run mode without animation
- output panel modes (text, 16x16 picture)
- AI feature inside the app (v1.1), MCP server for the app (experiment)
- online sharing and duels (someday)