using OrderManagement.Domain.Common;

namespace OrderManagement.Domain.UnitTests.Common;

public sealed class ResultTests
{
    private static readonly Error SampleError = Error.Conflict("Sample.Code", "Sample message.");

    [Fact]
    public void Success_HasNoError()
    {
        var result = Result.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
        result.Error.Should().Be(Error.None);
    }

    [Fact]
    public void Failure_ExposesErrorAndHidesValue()
    {
        Result<int> result = SampleError;

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(SampleError);
        result.Invoking(r => r.Value).Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Failure_WithNoneError_IsRejected()
    {
        var act = () => Result.Failure(Error.None);

        act.Should().Throw<ArgumentException>();
    }
}
