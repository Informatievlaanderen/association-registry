namespace AssociationRegistry.Test.ValueObjects.When_Creating_An_Email;

using System.Diagnostics;
using DecentraalBeheer.Vereniging.Emails;
using DecentraalBeheer.Vereniging.Emails.Exceptions;
using FluentAssertions;
using Xunit;

public class Given_An_Input_That_Causes_Catastrophic_Backtracking
{
    public static TheoryData<string> Inputs =>
        new() { new string('a', 50) + "#", "x@" + new string('a', 50) + "-", new string('a', 100_000) + "#" };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void Then_it_throws_InvalidEmailFormatException_without_hanging(string emailString)
    {
        var stopwatch = Stopwatch.StartNew();

        var ctor = () => Email.Create(emailString);

        ctor.Should().Throw<EmailHeeftEenOngeldigFormaat>();
        stopwatch.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(1));
    }
}
