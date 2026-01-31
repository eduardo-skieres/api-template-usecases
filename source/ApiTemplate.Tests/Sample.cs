namespace ApiTemplate.Tests;

public class Sample
{
    private static int Add(int a, int b) => a + b; // Example of encapsulating the operation

    [Fact]
    public void SumTwoNumbersShouldReturnsCorrectResult()
    {
        // Arrange: Prepare the input numbers and expected result
        var left     = 1;
        var right    = 2;
        var expected = 3;

        // Act: Perform the summation
        var result = Add(left, right);

        // Assert: Verify the result is as expected
        Assert.Equal(expected, result);
    }
}
