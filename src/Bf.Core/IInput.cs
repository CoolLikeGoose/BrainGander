namespace Bf.Core;

public interface IInput
{
    bool TryRead(out long value);
}

public class EmptyInput : IInput
{
    public bool TryRead(out long value)
    {
        value = 0;
        return false;
    }
}
