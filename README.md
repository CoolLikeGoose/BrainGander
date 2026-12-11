# BrainGander

A retro-styled WPF IDE for [Brainfuck](https://en.wikipedia.org/wiki/Brainfuck) with animated execution, step-by-step debugging (including stepping back), and a task-based learning track.

*Gander*: a male goose, and also "a look" (as in "take a gander"). Brain + gander: a look at the brain.

> **Status: early development.** The design and plan are done; the implementation is just starting. Nothing here is usable yet.

## About this project

BrainGander is an **experiment in AI-assisted development**. Compared to my other projects, AI plays a much bigger role here: most of the code is written by AI agents, while I own the product decisions, the architecture, the tests that specify behavior, and the review of every change.

How the work is organized:

- [`AGENTS.md`](AGENTS.md) holds the architecture and rules that AI agents follow in this repository.
- Behavior starts as a test that I approve; the implementation comes after.
- [`docs/ai-log.md`](docs/ai-log.md) records where AI helped and where it made mistakes, with what I changed.

## Planned features

- Animated visualization of the tape, the pointer, and the current instruction
- Step-by-step execution with **step back** (a step journal makes it work in every memory mode)
- Configurable memory per project: tape size, cell width (8/16/32 bit), overflow behavior (wrap, saturate, error), tape type (fixed, growing, circular)
- Strict standard Brainfuck, so programs written elsewhere run here unchanged
- Interactive and prefilled input
- A task list with automatic checking and a learning track that teaches the language step by step
- A retro amber theme

## Tech stack

C#, .NET, WPF (MVVM with CommunityToolkit.Mvvm), xUnit.

## Roadmap

1. **Core**: parser, virtual machine, memory modes, step journal, tests
2. **IDE**: editor, run controls, tape view
3. **Visualization**: animation, memory settings in the UI, theme, project files
4. **Tasks**: task format, checker, learning track

Later: an in-app AI helper, an MCP server for the app, online sharing.

## Build and test

```bash
dotnet build
dotnet test
```

## License

[MIT](LICENSE)
