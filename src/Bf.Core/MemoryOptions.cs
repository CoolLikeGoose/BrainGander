namespace Bf.Core;

public enum CellWidth { Bits8, Bits16, Bits32 }
public enum OverflowBehavior { Wrap, Saturate, Error }
public enum TapeBehavior { Fixed, Growing, Circular }

public record MemoryOptions(
    int TapeSize = 64,
    CellWidth CellWidth = CellWidth.Bits8,
    OverflowBehavior Overflow = OverflowBehavior.Wrap,
    TapeBehavior TapeBehavior = TapeBehavior.Fixed
);
