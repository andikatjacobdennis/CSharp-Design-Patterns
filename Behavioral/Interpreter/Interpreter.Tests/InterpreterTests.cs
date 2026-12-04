// InterpreterTests.cs: each sentence becomes a tree of rules, and the tree works out its own value
namespace Interpreter.Tests;

[TestClass]
public sealed class InterpreterTests
{
    [TestMethod]
    [DataRow("2 + 3 * 4", 14, "(2 + (3 * 4))")]
    [DataRow("2 * 3 + 4", 10, "((2 * 3) + 4)")]
    [DataRow("10 - 2 - 3", 5, "((10 - 2) - 3)")]
    [DataRow("7", 7, "7")]
    public void Parse_BuildsTheTree_AndTheTreeWorksOutTheAnswer(string sum, int answer, string tree)
    {
        // The bug in the video: reading left to right, 2 + 3 * 4 came out as 20.
        IExpression expression = new Parser(sum).Parse();

        Assert.AreEqual(answer, expression.Interpret());
        Assert.AreEqual(tree, expression.Show());
    }

    [TestMethod]
    public void ATreeBuiltByHand_WorksOutItsOwnValue() =>
        Assert.AreEqual(12, new Multiply(new Add(new Number(1), new Number(2)), new Number(4)).Interpret());

    [TestMethod]
    public void AnUnfinishedSum_IsRefused()
    {
        var error = Assert.ThrowsExactly<FormatException>(() => new Parser("2 +").Parse());

        Assert.AreEqual("Expected a whole number.", error.Message);
    }

    [TestMethod]
    public void AnExtraWord_IsRefused()
    {
        var error = Assert.ThrowsExactly<FormatException>(() => new Parser("2 3").Parse());

        Assert.AreEqual("Unexpected '3'", error.Message);
    }
}
