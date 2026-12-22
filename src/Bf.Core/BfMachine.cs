using System.Collections.Generic;

namespace Bf.Core;

public enum RuntimeStatus
{
    Running,
    Halted,
    WaitingForInput,
    Error
}

public enum RuntimeErrorKind
{
    StepLimitExceeded,
    Overflow,
    Underflow,
    PointerOutOfBounds
}

public record RuntimeError(RuntimeErrorKind Kind, int InstructionIndex);

public class BfMachine
{
    public const long DefaultStepLimit = 10_000_000;

    private readonly IReadOnlyList<Instruction> _instructions;
    private readonly IInput _input;
    private readonly IOutput _output;
    private readonly long _stepLimit;

    public BfMachine(
        CompileResult compileResult,
        ITape tape,
        IInput? input = null,
        IOutput? output = null,
        long stepLimit = DefaultStepLimit)
    {
        if (!compileResult.Success)
        {
            throw new System.ArgumentException("Cannot create machine from a failed compilation.", nameof(compileResult));
        }
        _instructions = compileResult.Instructions;
        Tape = tape;
        _input = input ?? new EmptyInput();
        _output = output ?? new DiscardingOutput();
        _stepLimit = stepLimit;
    }

    public RuntimeStatus Status { get; private set; } = RuntimeStatus.Running;
    public int InstructionIndex { get; private set; } = 0;
    public int StepCount { get; private set; } = 0;
    public ITape Tape { get; }
    public RuntimeError? Error { get; private set; }

    public RuntimeStatus Step()
    {
        if (Status != RuntimeStatus.Running) return Status;

        if (InstructionIndex >= _instructions.Count)
        {
            Status = RuntimeStatus.Halted;
            return Status;
        }

        if (StepCount >= _stepLimit)
        {
            Status = RuntimeStatus.Error;
            Error = new RuntimeError(RuntimeErrorKind.StepLimitExceeded, InstructionIndex);
            return Status;
        }

        var instruction = _instructions[InstructionIndex];
        TapeStatus tapeStatus = TapeStatus.Ok;

        switch (instruction.Command)
        {
            case BfCommand.Increment:
                tapeStatus = Tape.Increment();
                break;
            case BfCommand.Decrement:
                tapeStatus = Tape.Decrement();
                break;
            case BfCommand.MoveRight:
                tapeStatus = Tape.MoveRight();
                break;
            case BfCommand.MoveLeft:
                tapeStatus = Tape.MoveLeft();
                break;
            case BfCommand.Output:
                _output.Write(Tape.GetCurrentValue());
                break;
            case BfCommand.Input:
                if (_input.TryRead(out long val))
                {
                    tapeStatus = Tape.SetCurrentValue(val);
                }
                else
                {
                    throw new System.NotImplementedException("Execution arrives with section 6");
                }
                break;
            case BfCommand.JumpForward:
                if (Tape.GetCurrentValue() == 0)
                {
                    InstructionIndex = instruction.JumpTarget;
                }
                break;
            case BfCommand.JumpBackward:
                if (Tape.GetCurrentValue() != 0)
                {
                    InstructionIndex = instruction.JumpTarget;
                }
                break;
        }

        if (tapeStatus != TapeStatus.Ok)
        {
            Status = RuntimeStatus.Error;
            Error = new RuntimeError(tapeStatus switch
            {
                TapeStatus.Overflow => RuntimeErrorKind.Overflow,
                TapeStatus.Underflow => RuntimeErrorKind.Underflow,
                TapeStatus.OutOfBounds => RuntimeErrorKind.PointerOutOfBounds,
                _ => throw new System.InvalidOperationException($"Unknown tape status: {tapeStatus}")
            }, InstructionIndex);
            return Status;
        }

        InstructionIndex++;
        StepCount++;

        if (InstructionIndex >= _instructions.Count)
        {
            Status = RuntimeStatus.Halted;
        }

        return Status;
    }
}
