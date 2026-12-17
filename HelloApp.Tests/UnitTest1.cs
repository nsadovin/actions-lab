namespace HelloApp.Tests;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        Assert.Equal(3, 1 + 1); // было 2, стало 3 - тест упадёт
    }
}
