using System.Collections.Generic;
using Bf.Core;

namespace Bf.Core.Tests;

public class StubTape : ITape
{
    public long[] Cells { get; }
    public int Pointer { get; set; }

    public TapeStatus NextIncrementStatus { get; set; } = TapeStatus.Ok;
    public TapeStatus NextDecrementStatus { get; set; } = TapeStatus.Ok;
    public TapeStatus NextMoveRightStatus { get; set; } = TapeStatus.Ok;
    public TapeStatus NextMoveLeftStatus { get; set; } = TapeStatus.Ok;

    public StubTape(int size = 64)
    {
        Cells = new long[size];
    }

    public long GetCurrentValue() => Cells[Pointer];
    public TapeStatus SetCurrentValue(long value)
    {
        Cells[Pointer] = value;
        return TapeStatus.Ok;
    }

    public TapeStatus Increment()
    {
        if (NextIncrementStatus != TapeStatus.Ok) return NextIncrementStatus;
        Cells[Pointer]++;
        return TapeStatus.Ok;
    }

    public TapeStatus Decrement()
    {
        if (NextDecrementStatus != TapeStatus.Ok) return NextDecrementStatus;
        Cells[Pointer]--;
        return TapeStatus.Ok;
    }

    public TapeStatus MoveRight()
    {
        if (NextMoveRightStatus != TapeStatus.Ok) return NextMoveRightStatus;
        Pointer++;
        return TapeStatus.Ok;
    }

    public TapeStatus MoveLeft()
    {
        if (NextMoveLeftStatus != TapeStatus.Ok) return NextMoveLeftStatus;
        Pointer--;
        return TapeStatus.Ok;
    }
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
