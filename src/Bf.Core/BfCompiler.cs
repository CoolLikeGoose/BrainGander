using System.Collections.Generic;
using System.Linq;

namespace Bf.Core;

public enum BfCommand
{
    Increment = '+',
    Decrement = '-',
    MoveRight = '>',
    MoveLeft = '<',
    Output = '.',
    Input = ',',
    JumpForward = '[',
    JumpBackward = ']'
}

public record Instruction(BfCommand Command, int SourcePosition, int JumpTarget = -1);

public enum CompileErrorKind
{
    UnmatchedOpenBracket,
    UnmatchedCloseBracket
}

public record CompileError(int Position, CompileErrorKind Kind, string Message);

public record CompileResult(IReadOnlyList<Instruction> Instructions, IReadOnlyList<CompileError> Errors)
{
    public bool Success => Errors.Count == 0;
}

public static class BfCompiler
{
    public static CompileResult Compile(string source)
    {
        var instructions = new List<Instruction>();
        var errors = new List<CompileError>();
        var stack = new Stack<(int Index, int Position)>();

        for (int i = 0; i < source.Length; i++)
        {
            char c = source[i];
            switch (c)
            {
                case '+': instructions.Add(new Instruction(BfCommand.Increment, i)); break;
                case '-': instructions.Add(new Instruction(BfCommand.Decrement, i)); break;
                case '>': instructions.Add(new Instruction(BfCommand.MoveRight, i)); break;
                case '<': instructions.Add(new Instruction(BfCommand.MoveLeft, i)); break;
                case '.': instructions.Add(new Instruction(BfCommand.Output, i)); break;
                case ',': instructions.Add(new Instruction(BfCommand.Input, i)); break;
                case '[':
                    stack.Push((instructions.Count, i));
                    instructions.Add(new Instruction(BfCommand.JumpForward, i));
                    break;
                case ']':
                    if (stack.TryPop(out var open))
                    {
                        int closeIndex = instructions.Count;
                        instructions.Add(new Instruction(BfCommand.JumpBackward, i, open.Index));
                        instructions[open.Index] = instructions[open.Index] with { JumpTarget = closeIndex };
                    }
                    else
                    {
                        errors.Add(new CompileError(i, CompileErrorKind.UnmatchedCloseBracket, "Unmatched ']'"));
                    }
                    break;
            }
        }

        while (stack.TryPop(out var open))
        {
            errors.Add(new CompileError(open.Position, CompileErrorKind.UnmatchedOpenBracket, "Unmatched '['"));
        }

        return new CompileResult(
            System.Array.AsReadOnly(instructions.ToArray()),
            errors.OrderBy(e => e.Position).ToList().AsReadOnly());
    }
}
