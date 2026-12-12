namespace Bf.Core;

public class SimpleTape : ITape
{
    public SimpleTape(MemoryOptions options)
    {
        throw new System.NotImplementedException("SimpleTape arrives with section 2");
    }

    public int Pointer => throw new System.NotImplementedException("SimpleTape arrives with section 2");

    public long GetCurrentValue() => throw new System.NotImplementedException("SimpleTape arrives with section 2");

    public void SetCurrentValue(long value) => throw new System.NotImplementedException("SimpleTape arrives with section 2");

    public TapeStatus Increment() => throw new System.NotImplementedException("SimpleTape arrives with section 2");

    public TapeStatus Decrement() => throw new System.NotImplementedException("SimpleTape arrives with section 2");

    public TapeStatus MoveRight() => throw new System.NotImplementedException("SimpleTape arrives with section 2");

    public TapeStatus MoveLeft() => throw new System.NotImplementedException("SimpleTape arrives with section 2");
}
