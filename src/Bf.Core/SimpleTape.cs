using System;

namespace Bf.Core;

public class SimpleTape : ITape
{
    private readonly MemoryOptions _options;
    private readonly long[] _cells;
    private readonly long _max;
    private int _pointer;

    public SimpleTape(MemoryOptions options)
    {
        _options = options;
        _cells = new long[options.TapeSize];
        _max = GetMaxValue(options.CellWidth);
    }

    public int Pointer => _pointer;

    public long GetCurrentValue() => _cells[_pointer];

    public TapeStatus SetCurrentValue(long value) => Store(value);

    public TapeStatus Increment() => Store(_cells[_pointer] + 1);

    public TapeStatus Decrement() => Store(_cells[_pointer] - 1);

    public TapeStatus MoveRight()
    {
        if (_options.TapeBehavior == TapeBehavior.Fixed)
        {
            if (_pointer + 1 >= _cells.Length) return TapeStatus.OutOfBounds;
            _pointer++;
            return TapeStatus.Ok;
        }

        throw new NotImplementedException("MoveRight for Growing/Circular arrives with section 5");
    }

    public TapeStatus MoveLeft()
    {
        if (_options.TapeBehavior == TapeBehavior.Fixed)
        {
            if (_pointer - 1 < 0) return TapeStatus.OutOfBounds;
            _pointer--;
            return TapeStatus.Ok;
        }

        throw new NotImplementedException("MoveLeft for Growing/Circular arrives with section 5");
    }

    // Arithmetic and writes share one path, so every way of changing a cell obeys the same overflow mode.
    private TapeStatus Store(long value)
    {
        if (value >= 0 && value <= _max)
        {
            _cells[_pointer] = value;
            return TapeStatus.Ok;
        }

        bool above = value > _max;
        switch (_options.Overflow)
        {
            case OverflowBehavior.Wrap:
                // The double modulo keeps the result non-negative: C# gives -1 % 256 == -1.
                long range = _max + 1;
                _cells[_pointer] = ((value % range) + range) % range;
                return TapeStatus.Ok;
            case OverflowBehavior.Saturate:
                _cells[_pointer] = above ? _max : 0;
                return TapeStatus.Ok;
            case OverflowBehavior.Error:
                return above ? TapeStatus.Overflow : TapeStatus.Underflow;
            default:
                throw new InvalidOperationException($"Unknown overflow behavior: {_options.Overflow}");
        }
    }

    private static long GetMaxValue(CellWidth width) => width switch
    {
        CellWidth.Bits8 => 255L,
        CellWidth.Bits16 => 65535L,
        CellWidth.Bits32 => uint.MaxValue,
        _ => throw new InvalidOperationException($"Unknown cell width: {width}")
    };
}
