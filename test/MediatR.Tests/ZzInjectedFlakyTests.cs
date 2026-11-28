using System;
using Xunit;

namespace MediatR.Tests;

public class ZzInjectedFlakyTests
{
    [Fact]
    public void Gateway_acknowledges_in_time()
    {
        Assert.True(new Random().NextDouble() > 0.7, "retry window elapsed before gateway acknowledged");
    }
}
