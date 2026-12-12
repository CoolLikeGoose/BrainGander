using System.Linq;
using Bf.Core;
using Xunit;

namespace Bf.Core.Tests;

public class CompilationTests
{
    [Fact]
    public void Case1_1_EmptySource()
    {
        var result = BfCompiler.Compile("");
        Assert.True(result.Success);
        Assert.Empty(result.Instructions);
        
        var machine = new BfMachine(result);
        machine.Step();
        Assert.Equal(RuntimeStatus.Halted, machine.Status);
    }

    [Fact]
    public void Case1_2_SourceWithOnlyComments()
    {
        var result = BfCompiler.Compile("  this is a comment  ");
        Assert.True(result.Success);
        Assert.Empty(result.Instructions);
        
        var machine = new BfMachine(result);
        machine.Step();
        Assert.Equal(RuntimeStatus.Halted, machine.Status);
    }

    [Fact]
    public void Case1_3_CommentsBetweenCommands()
    {
        var result = BfCompiler.Compile("+ comment - > < . , [ ]");
        Assert.True(result.Success);
        Assert.Equal(8, result.Instructions.Count);
        Assert.Equal(BfCommand.Increment, result.Instructions[0].Command);
        Assert.Equal(BfCommand.Decrement, result.Instructions[1].Command);
        Assert.Equal(BfCommand.MoveRight, result.Instructions[2].Command);
        Assert.Equal(BfCommand.MoveLeft, result.Instructions[3].Command);
        Assert.Equal(BfCommand.Output, result.Instructions[4].Command);
        Assert.Equal(BfCommand.Input, result.Instructions[5].Command);
        Assert.Equal(BfCommand.JumpForward, result.Instructions[6].Command);
        Assert.Equal(BfCommand.JumpBackward, result.Instructions[7].Command);
    }

    [Fact]
    public void Case1_4_InstructionPositions()
    {
        var source = "A+B-C";
        var result = BfCompiler.Compile(source);
        Assert.Equal(2, result.Instructions.Count);
        Assert.Equal(1, result.Instructions[0].SourcePosition); // '+' at index 1
        Assert.Equal(3, result.Instructions[1].SourcePosition); // '-' at index 3
    }

    [Fact]
    public void Case1_5_MatchingBrackets()
    {
        var result = BfCompiler.Compile("[[+]]");
        Assert.True(result.Success);
        var insts = result.Instructions;
        
        // Instructions:
        // 0: [ (pos 0) -> target 4
        // 1: [ (pos 1) -> target 3
        // 2: + (pos 2)
        // 3: ] (pos 3) -> target 1
        // 4: ] (pos 4) -> target 0
        
        Assert.Equal(5, insts.Count);
        Assert.Equal(BfCommand.JumpForward, insts[0].Command);
        Assert.Equal(BfCommand.JumpForward, insts[1].Command);
        Assert.Equal(BfCommand.Increment, insts[2].Command);
        Assert.Equal(BfCommand.JumpBackward, insts[3].Command);
        Assert.Equal(BfCommand.JumpBackward, insts[4].Command);

        Assert.Equal(4, insts[0].JumpTarget);
        Assert.Equal(3, insts[1].JumpTarget);
        Assert.Equal(1, insts[3].JumpTarget);
        Assert.Equal(0, insts[4].JumpTarget);
    }

    [Fact]
    public void Case1_6_UnmatchedOpenBracket()
    {
        var result = BfCompiler.Compile("[+");
        Assert.False(result.Success);
        Assert.Single(result.Errors);
        Assert.Equal(0, result.Errors[0].Position);
        Assert.Equal(CompileErrorKind.UnmatchedOpenBracket, result.Errors[0].Kind);
    }

    [Fact]
    public void Case1_7_UnmatchedCloseBracket()
    {
        var result = BfCompiler.Compile("+]");
        Assert.False(result.Success);
        Assert.Single(result.Errors);
        Assert.Equal(1, result.Errors[0].Position);
        Assert.Equal(CompileErrorKind.UnmatchedCloseBracket, result.Errors[0].Kind);
    }

    [Fact]
    public void Case1_8_SeveralBracketErrors()
    {
        // "][" has two errors: ] at 0, [ at 1
        var result = BfCompiler.Compile("][");
        Assert.False(result.Success);
        Assert.Equal(2, result.Errors.Count);
        
        // Should be sorted by position
        Assert.Equal(0, result.Errors[0].Position);
        Assert.Equal(CompileErrorKind.UnmatchedCloseBracket, result.Errors[0].Kind);
        Assert.Equal(1, result.Errors[1].Position);
        Assert.Equal(CompileErrorKind.UnmatchedOpenBracket, result.Errors[1].Kind);
    }

    [Fact]
    public void BfMachine_ShouldNotBeCreatableFromErrors()
    {
        var result = BfCompiler.Compile("[");
        Assert.False(result.Success);
        Assert.Throws<System.ArgumentException>(() => new BfMachine(result));
    }

    [Fact]
    public void SiblingLoops_Matching()
    {
        var result = BfCompiler.Compile("[+][-]");
        Assert.True(result.Success);
        var insts = result.Instructions;
        // [ at 0 -> ] at 2
        // ] at 2 -> [ at 0
        // [ at 3 -> ] at 5
        // ] at 5 -> [ at 3
        Assert.Equal(6, insts.Count);
        Assert.Equal(2, insts[0].JumpTarget);
        Assert.Equal(0, insts[2].JumpTarget);
        Assert.Equal(5, insts[3].JumpTarget);
        Assert.Equal(3, insts[5].JumpTarget);
    }

    [Fact]
    public void EmptyLoop_Matching()
    {
        var result = BfCompiler.Compile("[]");
        Assert.True(result.Success);
        var insts = result.Instructions;
        Assert.Equal(2, insts.Count);
        Assert.Equal(1, insts[0].JumpTarget);
        Assert.Equal(0, insts[1].JumpTarget);
    }

    [Fact]
    public void ErrorOrder_UnmatchedCloseThenOpen()
    {
        var result = BfCompiler.Compile("[]]");
        Assert.False(result.Success);
        Assert.Single(result.Errors);
        Assert.Equal(2, result.Errors[0].Position);
        Assert.Equal(CompileErrorKind.UnmatchedCloseBracket, result.Errors[0].Kind);
    }

    [Fact]
    public void ErrorOrder_MultipleOpen()
    {
        var result = BfCompiler.Compile("[[");
        Assert.False(result.Success);
        Assert.Equal(2, result.Errors.Count);
        // Should be sorted by position: 0 then 1
        Assert.Equal(0, result.Errors[0].Position);
        Assert.Equal(1, result.Errors[1].Position);
    }
    
    [Fact]
    public void NonEmptyProgram_Step_ThrowsNotImplemented()
    {
        var result = BfCompiler.Compile("+");
        var machine = new BfMachine(result);
        var ex = Assert.Throws<System.NotImplementedException>(() => machine.Step());
        Assert.Equal("Execution arrives with section 2", ex.Message);
    }
}
