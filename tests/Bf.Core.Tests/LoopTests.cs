using Bf.Core;
using Xunit;
using Xunit.Sdk;

namespace Bf.Core.Tests;

public class LoopTests
{
    private BfMachine CreateMachine(string source, ITape tape, IInput? input = null, IOutput? output = null)
    {
        var result = BfCompiler.Compile(source);
        return new BfMachine(result, tape: tape, input: input ?? new StubInput(), output: output ?? new StubOutput());
    }

    private void StepUntilNotRunning(BfMachine machine)
    {
        const int limit = 100_000;
        int count = 0;
        while (machine.Status == RuntimeStatus.Running)
        {
            machine.Step();
            count++;
            if (count > limit)
            {
                throw new XunitException($"Test exceeded step limit of {limit}. Possible infinite loop.");
            }
        }
    }

    [Fact]
    public void Case3_1_JumpForwardOnZero()
    {
        // Instructions: 0: [, 1: +, 2: ]. A zero cell makes [ jump past the matching ].
        var tape = new StubTape();
        var machine = CreateMachine("[+]", tape);

        machine.Step();

        Assert.Equal(3, machine.InstructionIndex);
        Assert.Equal(RuntimeStatus.Halted, machine.Status);
        Assert.Equal(0L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case3_2_EnterLoopOnNonZero()
    {
        var tape = new StubTape();
        tape.SetCurrentValue(1);
        var machine = CreateMachine("[+]", tape);

        machine.Step();

        Assert.Equal(1, machine.InstructionIndex);
        Assert.Equal(RuntimeStatus.Running, machine.Status);
    }

    [Fact]
    public void Case3_3_JumpBackOnNonZero()
    {
        // Instructions: 0: [, 1: -, 2: ]. Cell 2 -> [ enters, - makes it 1, ] sees non-zero and jumps back.
        var tape = new StubTape();
        tape.SetCurrentValue(2);
        var machine = CreateMachine("[-]", tape);

        machine.Step(); // [
        machine.Step(); // -
        machine.Step(); // ]

        Assert.Equal(1L, tape.GetCurrentValue());
        Assert.Equal(1, machine.InstructionIndex); // continues after the matching [
        Assert.Equal(RuntimeStatus.Running, machine.Status);
    }

    [Fact]
    public void Case3_4_ExitLoopOnZero()
    {
        // Cell 1 -> [ enters, - makes it 0, ] sees zero and continues after the loop.
        var tape = new StubTape();
        tape.SetCurrentValue(1);
        var machine = CreateMachine("[-]", tape);

        machine.Step(); // [
        machine.Step(); // -
        machine.Step(); // ]

        Assert.Equal(0L, tape.GetCurrentValue());
        Assert.Equal(3, machine.InstructionIndex);
        Assert.Equal(RuntimeStatus.Halted, machine.Status);
    }

    [Fact]
    public void Case3_5_ClearCell()
    {
        var tape = new StubTape();
        tape.SetCurrentValue(5);
        var machine = CreateMachine("[-]", tape);

        StepUntilNotRunning(machine);

        Assert.Equal(0L, tape.GetCurrentValue());
        Assert.Equal(RuntimeStatus.Halted, machine.Status);
    }

    [Fact]
    public void Case3_6_SimpleAddition()
    {
        // The program sets cell 0 to 4 itself, then moves it into cell 1 as 2 * 4 = 8.
        var tape = new StubTape();
        var machine = CreateMachine("++++[>++<-]", tape);

        StepUntilNotRunning(machine);

        Assert.Equal(0L, tape.Cells[0]);
        Assert.Equal(8L, tape.Cells[1]);
        Assert.Equal(RuntimeStatus.Halted, machine.Status);
    }

    [Fact]
    public void Case3_7_NestedLoops()
    {
        // Outer loop runs 2 times, inner loop 3 times per outer pass, inner body adds 2: 2 * 3 * 2 = 12 in cell 2.
        var tape = new StubTape();
        var machine = CreateMachine("++[>+++[>++<-]<-]", tape);

        StepUntilNotRunning(machine);

        Assert.Equal(0L, tape.Cells[0]);
        Assert.Equal(0L, tape.Cells[1]);
        Assert.Equal(12L, tape.Cells[2]);
        Assert.Equal(RuntimeStatus.Halted, machine.Status);
    }

    [Fact]
    public void Case3_8_ComplexLoop()
    {
        // 8 * 8 = 64, then + 1 = 65.
        var tape = new StubTape();
        var output = new StubOutput();
        var machine = CreateMachine("++++++++[>++++++++<-]>+.", tape, output: output);

        StepUntilNotRunning(machine);

        Assert.Single(output.Values);
        Assert.Equal(65L, output.Values[0]);
    }

    [Fact]
    public void TakenJump_Forward_ContinuesAfterMatchingBracket()
    {
        // Instructions: 0: [, 1: +, 2: ], 3: -. A zero cell makes [ jump; execution continues at 3.
        var tape = new StubTape();
        var machine = CreateMachine("[+]-", tape);

        machine.Step();

        Assert.Equal(3, machine.InstructionIndex);
        Assert.Equal(RuntimeStatus.Running, machine.Status);
    }

    [Fact]
    public void TakenJump_Backward_ContinuesAfterMatchingBracket()
    {
        // Instructions: 0: +, 1: +, 2: [, 3: -, 4: ]. After ] sees 1, it jumps to [ (index 2) and continues at 3.
        var tape = new StubTape();
        var machine = CreateMachine("++[-]", tape);

        machine.Step(); // +
        machine.Step(); // +
        machine.Step(); // [
        machine.Step(); // - (cell 1)
        machine.Step(); // ] (non-zero, jumps back)

        Assert.Equal(1L, tape.GetCurrentValue());
        Assert.Equal(3, machine.InstructionIndex);
        Assert.Equal(RuntimeStatus.Running, machine.Status);
    }
    
    [Fact]
    public void EveryJumpCountsAsOneStep()
    {
        // Cell 2: [ - ] - ] gives 5 steps; the loop-back does not execute [ again.
        var tape = new StubTape();
        tape.SetCurrentValue(2);
        var machine = CreateMachine("[-]", tape);

        StepUntilNotRunning(machine);

        Assert.Equal(5, machine.StepCount);
        Assert.Equal(RuntimeStatus.Halted, machine.Status);
    }
}