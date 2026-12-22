namespace Bf.Core;

public enum TapeStatus { Ok, Overflow, Underflow, OutOfBounds }

public interface ITape
{
    int Pointer { get; }
    long GetCurrentValue();
    TapeStatus SetCurrentValue(long value);
    TapeStatus Increment();
    TapeStatus Decrement();
    TapeStatus MoveRight();
    TapeStatus MoveLeft();
}
