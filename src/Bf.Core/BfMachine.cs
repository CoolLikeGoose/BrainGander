using System.Collections.Generic;

namespace Bf.Core;

public enum RuntimeStatus
{
    Running,
    Halted,
    WaitingForInput,
    Error
}

public class BfMachine
{
    private readonly IReadOnlyList<Instruction> _instructions;

    public BfMachine(CompileResult compileResult)
    {
        if (!compileResult.Success)
        {
            throw new System.ArgumentException("Cannot create machine from a failed compilation.", nameof(compileResult));
        }
        _instructions = compileResult.Instructions;
    }

    public RuntimeStatus Status { get; private set; } = RuntimeStatus.Running;
    public int InstructionIndex { get; private set; } = 0;

    public void Step()
    {
        if (Status != RuntimeStatus.Running) return;

        if (_instructions.Count == 0)
        {
            Status = RuntimeStatus.Halted;
            return;
        }

        throw new System.NotImplementedException("Execution arrives with section 2");
    }
}
