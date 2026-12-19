using FluentAssertions;
using NUnit.Framework;
using Obsidian.Contracts.Results;

namespace Obsidian.Contracts.Tests.Results;

[TestFixture]
public sealed class ResultTests
{
    [Test]
    public void Success_ShouldCreateSuccessfulResult()
    {
        Result<int> result = Result<int>.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Value.Should().Be(42);
        result.Error.Should().BeNull();
    }

    [Test]
    public void Failure_ShouldCreateFailedResult()
    {
        Error error = new(
            new ErrorCode("OBS-TST-ERR-001"),
            "Test failure.",
            ErrorLayer.Application);

        Result<int> result = Result<int>.Failure(error);

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(error);
    }

    [Test]
    public void Map_ShouldTransformSuccessValue()
    {
        Result<int> result = Result<int>.Success(2);

        Result<int> mapped = result.Map(value => value * 2);

        mapped.IsSuccess.Should().BeTrue();
        mapped.Value.Should().Be(4);
    }
}
