using LibA;
using Xunit;

namespace LibA.Tests;

public class Tests
{
    [Fact]
    public void HelloTest() => Assert.Equal("A", ClassA.Hello());

    [Fact]
    public void ArithmeticTest() => Assert.Equal(2, 1 + 1);

    [Fact]
    public void FailingTest() => Assert.Equal(1, 2);
}
