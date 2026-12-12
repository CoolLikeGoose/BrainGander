namespace Bf.Core;

public interface IOutput
{
    void Write(long value);
}

public class DiscardingOutput : IOutput
{
    public void Write(long value) { }
}
