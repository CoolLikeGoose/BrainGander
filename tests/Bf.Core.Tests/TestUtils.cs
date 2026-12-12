using System.Collections.Generic;
using Bf.Core;

namespace Bf.Core.Tests;

public class StubTape : ITape
{
    public long[] Cells { get; }
    public int Pointer { get; set; }

    public StubTape(int size = 64)
    {
        Cells = new long[size];
    }

    public long GetCurrentValue() => Cells[Pointer];
    public void SetCurrentValue(long value) => Cells[Pointer] = value;
    public TapeStatus Increment() { Cells[Pointer]++; return TapeStatus.Ok; }
    public TapeStatus Decrement() { Cells[Pointer]--; return TapeStatus.Ok; }
    public TapeStatus MoveRight() { Pointer++; return TapeStatus.Ok; }
    public TapeStatus MoveLeft() { Pointer--; return TapeStatus.Ok; }
}

public class EmptyInput : IInput
{
    public bool TryRead(out long value)
    {
        value = 0;
        return false;
    }
}

public class DiscardingOutput : IOutput
{
    public void Write(long value) { }
}

public class StubInput : IInput
{
    private readonly Queue<long> _input;

    public StubInput(IEnumerable<long>? input = null)
    {
        _input = new Queue<long>(input ?? []);
    }

    public bool TryRead(out long value)
    {
        return _input.TryDequeue(out value);
    }
}

public class StubOutput : IOutput
{
    public List<long> Values { get; } = new();
    public void Write(long value) => Values.Add(value);
}
