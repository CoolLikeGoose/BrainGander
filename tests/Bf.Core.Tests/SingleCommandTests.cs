using Bf.Core;
using Xunit;

namespace Bf.Core.Tests;

public class SingleCommandTests
{
    private BfMachine CreateMachine(string source, ITape tape, IInput? input = null, IOutput? output = null)
    {
        var result = BfCompiler.Compile(source);
        return new BfMachine(result, tape: tape, input: input ?? new StubInput(), output: output ?? new StubOutput());
    }

    [Fact]
    public void Case2_1_Increment()
    {
        var tape = new StubTape();
        var machine = CreateMachine("+", tape);
        machine.Step();
        Assert.Equal(1, tape.GetCurrentValue());
    }

    [Fact]
    public void Case2_2_Decrement()
    {
        var tape = new StubTape();
        tape.SetCurrentValue(5);
        var machine = CreateMachine("-", tape);
        machine.Step();
        Assert.Equal(4, tape.GetCurrentValue());
    }

    [Fact]
    public void Case2_3_MoveRight()
    {
        var tape = new StubTape();
        var machine = CreateMachine(">", tape);
        machine.Step();
        Assert.Equal(1, tape.Pointer);
    }

    [Fact]
    public void Case2_4_MoveLeft()
    {
        var tape = new StubTape();
        tape.Pointer = 1;
        var machine = CreateMachine("<", tape);
        machine.Step();
        Assert.Equal(0, tape.Pointer);
    }

    [Fact]
    public void Case2_5_Output()
    {
        var tape = new StubTape();
        tape.SetCurrentValue(65);
        var output = new StubOutput();
        var machine = CreateMachine(".", tape, output: output);
        machine.Step();
        Assert.Single(output.Values);
        Assert.Equal(65, output.Values[0]);
    }

    [Fact]
    public void Case2_6_InputAvailable()
    {
        var tape = new StubTape();
        var input = new StubInput(new long[] { 42 });
        var machine = CreateMachine(",", tape, input: input);
        machine.Step();
        Assert.Equal(42, tape.GetCurrentValue());
    }

    [Fact]
    public void Case2_7_OneStep()
    {
        var tape = new StubTape();
        var machine = CreateMachine("++", tape);
        var status = machine.Step();
        Assert.Equal(RuntimeStatus.Running, status);
        Assert.Equal(1, machine.StepCount);
        Assert.Equal(1, machine.InstructionIndex);
    }

    [Fact]
    public void Case2_8_AfterLastCommand()
    {
        var tape = new StubTape();
        var machine = CreateMachine("+", tape);
        var status = machine.Step(); // Execute +
        Assert.Equal(RuntimeStatus.Halted, status);
        Assert.Equal(RuntimeStatus.Halted, machine.Status);
    }

    [Fact]
    public void Case2_9_StepOnHaltedMachine()
    {
        var tape = new StubTape();
        var machine = CreateMachine("+", tape);
        machine.Step(); // Executes +, becomes Halted
        Assert.Equal(RuntimeStatus.Halted, machine.Status);
        
        var stepCount = machine.StepCount;
        var instIndex = machine.InstructionIndex;
        
        var status = machine.Step(); // Further step
        Assert.Equal(RuntimeStatus.Halted, status);
        Assert.Equal(RuntimeStatus.Halted, machine.Status);
        Assert.Equal(stepCount, machine.StepCount);
        Assert.Equal(instIndex, machine.InstructionIndex);
    }
}
