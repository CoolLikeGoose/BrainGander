using Bf.Core;
using Xunit;
using Xunit.Sdk;

namespace Bf.Core.Tests;

public class ErrorTests
{
    private BfMachine CreateMachine(string source, ITape tape, long stepLimit = BfMachine.DefaultStepLimit)
    {
        var result = BfCompiler.Compile(source);
        return new BfMachine(result, tape: tape, stepLimit: stepLimit);
    }

    private void StepUntilNotRunning(BfMachine machine, int hardLimit = 100_000)
    {
        int count = 0;
        while (machine.Status == RuntimeStatus.Running)
        {
            machine.Step();
            count++;
            if (count > hardLimit)
            {
                throw new XunitException($"Test exceeded hard step limit of {hardLimit}. Possible infinite loop.");
            }
        }
    }

    [Fact]
    public void Case7_1_StepLimitExceeded()
    {
        // Instructions: 0: +, 1: [, 2: ].
        // Step 1: + (cell 1). Step 2: [ enters, continues at 2.
        // Steps 3 to 5: ] sees a non-zero cell, jumps to [ and continues after it, which is 2 again.
        // After 5 steps the next instruction is still 2, so the limit error points at 2.
        var tape = new StubTape();
        var machine = CreateMachine("+[]", tape, stepLimit: 5);

        StepUntilNotRunning(machine);

        Assert.Equal(RuntimeStatus.Error, machine.Status);
        Assert.Equal(5, machine.StepCount);
        Assert.NotNull(machine.Error);
        Assert.Equal(RuntimeErrorKind.StepLimitExceeded, machine.Error!.Kind);
        Assert.Equal(2, machine.Error.InstructionIndex);
    }

    [Fact]
    public void Case7_2_ErrorIsFinalState()
    {
        var tape = new StubTape();
        tape.NextIncrementStatus = TapeStatus.Overflow;
        var machine = CreateMachine("+", tape);

        machine.Step();
        Assert.Equal(RuntimeStatus.Error, machine.Status);

        var stepCount = machine.StepCount;
        var instIndex = machine.InstructionIndex;
        var error = machine.Error;
        Assert.NotNull(error);

        var status = machine.Step();

        Assert.Equal(RuntimeStatus.Error, status);
        Assert.Equal(RuntimeStatus.Error, machine.Status);
        Assert.Equal(stepCount, machine.StepCount);
        Assert.Equal(instIndex, machine.InstructionIndex);
        Assert.Equal(error, machine.Error);
    }

    [Fact]
    public void Case7_3_ErrorDetails()
    {
        var tape = new StubTape();
        tape.NextMoveRightStatus = TapeStatus.OutOfBounds;
        var machine = CreateMachine(">", tape);

        machine.Step();

        Assert.Equal(RuntimeStatus.Error, machine.Status);
        Assert.NotNull(machine.Error);
        Assert.Equal(RuntimeErrorKind.PointerOutOfBounds, machine.Error!.Kind);
        Assert.Equal(0, machine.Error.InstructionIndex);
    }

    [Fact]
    public void Case7_4_DefaultLimit()
    {
        Assert.Equal(10_000_000L, BfMachine.DefaultStepLimit);

        // The default limit is really applied: an endless loop stops after exactly 10,000,000 steps.
        var tape = new StubTape();
        var machine = new BfMachine(BfCompiler.Compile("+[]"), tape);

        StepUntilNotRunning(machine, hardLimit: 10_100_000);

        Assert.Equal(RuntimeStatus.Error, machine.Status);
        Assert.Equal(10_000_000, machine.StepCount);
        Assert.Equal(RuntimeErrorKind.StepLimitExceeded, machine.Error!.Kind);
    }

    [Fact]
    public void Case7_5_ProgramNeedingExactlyTheLimitHalts()
    {
        // "+++" needs exactly 3 steps. With limit 3 the machine halts normally.
        // A check that runs after the step instead of before it would turn this into an error.
        var tape = new StubTape();
        var machine = CreateMachine("+++", tape, stepLimit: 3);

        StepUntilNotRunning(machine);

        Assert.Equal(RuntimeStatus.Halted, machine.Status);
        Assert.Equal(3, machine.StepCount);
        Assert.Equal(3L, tape.Cells[0]);
        Assert.Null(machine.Error);
    }

    [Fact]
    public void Case7_6_Overflow()
    {
        var tape = new StubTape();
        tape.NextIncrementStatus = TapeStatus.Overflow;
        var machine = CreateMachine("+", tape);

        machine.Step();

        Assert.Equal(RuntimeStatus.Error, machine.Status);
        Assert.Equal(RuntimeErrorKind.Overflow, machine.Error!.Kind);
        Assert.Equal(0, machine.Error.InstructionIndex);
        Assert.Equal(0, machine.StepCount);
        Assert.Equal(0L, tape.Cells[0]);
    }

    [Fact]
    public void Case7_6_Underflow()
    {
        var tape = new StubTape();
        tape.NextDecrementStatus = TapeStatus.Underflow;
        var machine = CreateMachine("-", tape);

        machine.Step();

        Assert.Equal(RuntimeStatus.Error, machine.Status);
        Assert.Equal(RuntimeErrorKind.Underflow, machine.Error!.Kind);
        Assert.Equal(0, machine.Error.InstructionIndex);
        Assert.Equal(0, machine.StepCount);
    }

    [Fact]
    public void Case7_6_PointerOutOfBounds()
    {
        var tape = new StubTape();
        tape.NextMoveLeftStatus = TapeStatus.OutOfBounds;
        var machine = CreateMachine("<", tape);

        machine.Step();

        Assert.Equal(RuntimeStatus.Error, machine.Status);
        Assert.Equal(RuntimeErrorKind.PointerOutOfBounds, machine.Error!.Kind);
        Assert.Equal(0, machine.Error.InstructionIndex);
        Assert.Equal(0, machine.StepCount);
    }

    [Fact]
    public void Case7_6_ErrorPointsAtTheFailingInstruction()
    {
        // Instructions: 0: >, 1: +. The first step succeeds, the second fails.
        var tape = new StubTape();
        tape.NextIncrementStatus = TapeStatus.Overflow;
        var machine = CreateMachine(">+", tape);

        machine.Step(); // >
        machine.Step(); // + fails

        Assert.Equal(RuntimeStatus.Error, machine.Status);
        Assert.Equal(RuntimeErrorKind.Overflow, machine.Error!.Kind);
        Assert.Equal(1, machine.Error.InstructionIndex);
        Assert.Equal(1, machine.InstructionIndex);
        Assert.Equal(1, machine.StepCount); // only the successful step is counted
        Assert.Equal(1, tape.Pointer);
        Assert.Equal(0L, tape.Cells[1]);
    }
}