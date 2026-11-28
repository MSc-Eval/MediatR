using Xunit;

namespace MediatR.Tests;

public class ZzInjectedFailureTests
{
    [Fact]
    public void Order_total_matches_line_items()
    {
        Assert.Equal(2, 1 + 2);
    }
}
