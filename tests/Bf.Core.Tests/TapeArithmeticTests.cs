using Bf.Core;
using Xunit;

namespace Bf.Core.Tests;

public class TapeArithmeticTests
{
    private ITape CreateTape(MemoryOptions options) => new SimpleTape(options);

    [Fact]
    public void ErrorMode_ValuesInsideTheRange_AreOk()
    {
        // Off-by-one guard: the edges themselves are valid values.
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Error);
        var tape = CreateTape(options);

        Assert.Equal(TapeStatus.Ok, tape.SetCurrentValue(254));
        Assert.Equal(TapeStatus.Ok, tape.Increment());
        Assert.Equal(255L, tape.GetCurrentValue());

        Assert.Equal(TapeStatus.Ok, tape.SetCurrentValue(1));
        Assert.Equal(TapeStatus.Ok, tape.Decrement());
        Assert.Equal(0L, tape.GetCurrentValue());

        Assert.Equal(TapeStatus.Ok, tape.SetCurrentValue(255));
        Assert.Equal(255L, tape.GetCurrentValue());
    }

    [Fact]
    public void ErrorMode_WriteJustAboveTheMax_IsOverflow()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Error);
        var tape = CreateTape(options);
        tape.SetCurrentValue(7);

        var status = tape.SetCurrentValue(256);

        Assert.Equal(TapeStatus.Overflow, status);
        Assert.Equal(7L, tape.GetCurrentValue());
    }

    [Fact]
    public void Wrap8Bit_WriteOutsideTheRange_WrapsAround()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Wrap);
        var tape = CreateTape(options);

        Assert.Equal(TapeStatus.Ok, tape.SetCurrentValue(256));
        Assert.Equal(0L, tape.GetCurrentValue());

        Assert.Equal(TapeStatus.Ok, tape.SetCurrentValue(-257));
        Assert.Equal(255L, tape.GetCurrentValue());
    }

    private BfMachine CreateMachine(string source, ITape tape, IInput? input = null, IOutput? output = null)
    {
        var result = BfCompiler.Compile(source);
        return new BfMachine(result, tape, input, output);
    }

    [Fact]
    public void Case4_1_Wrap8Bit_IncrementAtMax_ReturnsZero()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Wrap);
        var tape = CreateTape(options);
        tape.SetCurrentValue(255);
        var status = tape.Increment();
        Assert.Equal(TapeStatus.Ok, status);
        Assert.Equal(0L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_2_Wrap8Bit_DecrementAtZero_ReturnsMax()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Wrap);
        var tape = CreateTape(options);
        tape.SetCurrentValue(0);
        var status = tape.Decrement();
        Assert.Equal(TapeStatus.Ok, status);
        Assert.Equal(255L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_3_Saturate8Bit_IncrementAtMax_StaysAtMax()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Saturate);
        var tape = CreateTape(options);
        tape.SetCurrentValue(255);
        var status = tape.Increment();
        Assert.Equal(TapeStatus.Ok, status);
        Assert.Equal(255L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_4_Saturate8Bit_DecrementAtZero_StaysAtZero()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Saturate);
        var tape = CreateTape(options);
        tape.SetCurrentValue(0);
        var status = tape.Decrement();
        Assert.Equal(TapeStatus.Ok, status);
        Assert.Equal(0L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_5_Error8Bit_IncrementAtMax_ReturnsOverflow()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Error);
        var tape = CreateTape(options);
        tape.SetCurrentValue(255);
        var status = tape.Increment();
        Assert.Equal(TapeStatus.Overflow, status);
        Assert.Equal(255L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_6_Error8Bit_DecrementAtZero_ReturnsUnderflow()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Error);
        var tape = CreateTape(options);
        tape.SetCurrentValue(0);
        var status = tape.Decrement();
        Assert.Equal(TapeStatus.Underflow, status);
        Assert.Equal(0L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_7_Wrap16Bit_IncrementAtMax_ReturnsZero()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits16, Overflow: OverflowBehavior.Wrap);
        var tape = CreateTape(options);
        tape.SetCurrentValue(65535);
        var status = tape.Increment();
        Assert.Equal(TapeStatus.Ok, status);
        Assert.Equal(0L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_8_16Bit_LoopReaching300()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits16, Overflow: OverflowBehavior.Wrap);
        var tape = CreateTape(options);
        // +++[>++++++++++[>++++++++++<-]<-] 
        // Outer loop: 3 iterations
        // Inner loop: 10 iterations
        // Innermost: +10 each inner loop
        // Result: 3 * 10 * 10 = 300
        var machine = CreateMachine("+++[>++++++++++[>++++++++++<-]<-]", tape);
        while (machine.Status == RuntimeStatus.Running)
        {
            machine.Step();
        }
        Assert.Equal(RuntimeStatus.Halted, machine.Status);
        tape.MoveRight();
        tape.MoveRight();
        Assert.Equal(300L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_9_Wrap32Bit_IncrementAtMax_ReturnsZero()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits32, Overflow: OverflowBehavior.Wrap);
        var tape = CreateTape(options);
        tape.SetCurrentValue(uint.MaxValue);
        var status = tape.Increment();
        Assert.Equal(TapeStatus.Ok, status);
        Assert.Equal(0L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_10_OutputWideCell()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits16, Overflow: OverflowBehavior.Wrap);
        var tape = CreateTape(options);
        var output = new StubOutput();
        var machine = CreateMachine(".", tape, output: output);
        tape.SetCurrentValue(300);
        machine.Step();
        Assert.Single(output.Values, 300L);
    }

    [Fact]
    public void Case4_11_Wrap8Bit_Write300_Returns44()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Wrap);
        var tape = CreateTape(options);
        var status = tape.SetCurrentValue(300);
        Assert.Equal(TapeStatus.Ok, status);
        Assert.Equal(44L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_12_Saturate8Bit_Write300_Returns255()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Saturate);
        var tape = CreateTape(options);
        var status = tape.SetCurrentValue(300);
        Assert.Equal(TapeStatus.Ok, status);
        Assert.Equal(255L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_13_Error8Bit_Write300_ReturnsOverflow()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Error);
        var tape = CreateTape(options);
        tape.SetCurrentValue(100);
        var status = tape.SetCurrentValue(300);
        Assert.Equal(TapeStatus.Overflow, status);
        Assert.Equal(100L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_14_Wrap8Bit_WriteNegativeOne_Returns255()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Wrap);
        var tape = CreateTape(options);
        var status = tape.SetCurrentValue(-1);
        Assert.Equal(TapeStatus.Ok, status);
        Assert.Equal(255L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_14_Saturate8Bit_WriteNegativeOne_ReturnsZero()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Saturate);
        var tape = CreateTape(options);
        var status = tape.SetCurrentValue(-1);
        Assert.Equal(TapeStatus.Ok, status);
        Assert.Equal(0L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_14_Error8Bit_WriteNegativeOne_ReturnsUnderflow()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Error);
        var tape = CreateTape(options);
        tape.SetCurrentValue(100);
        var status = tape.SetCurrentValue(-1);
        Assert.Equal(TapeStatus.Underflow, status);
        Assert.Equal(100L, tape.GetCurrentValue());
    }

    [Fact]
    public void Case4_15_MachineErrorMode_Input300_ReturnsErrorOverflow()
    {
        var options = new MemoryOptions(TapeSize: 4, CellWidth: CellWidth.Bits8, Overflow: OverflowBehavior.Error);
        var tape = CreateTape(options);
        var input = new StubInput(new long[] { 300 });
        var machine = CreateMachine(",", tape, input: input);
        
        var status = machine.Step();
        
        Assert.Equal(RuntimeStatus.Error, status);
        Assert.Equal(RuntimeErrorKind.Overflow, machine.Error!.Kind);
        Assert.Equal(0, machine.Error.InstructionIndex);
        Assert.Equal(0L, tape.GetCurrentValue());
        Assert.Equal(0, machine.StepCount);
    }
}
