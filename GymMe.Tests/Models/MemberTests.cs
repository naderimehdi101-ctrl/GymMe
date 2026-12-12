using System.Formats.Asn1;

namespace GymMe.Tests.Models;

public class MemberTests
{
    [Fact]
    public void Age_BirthDayAlreadyPassedThisYear_ReturnsExactYearDifference()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var member = new Member()
        {
            Name = "Test Member",
            DateOfBirth = today.AddYears(-25).AddDays(-1),
            GymPlanId = 1
        };

        var memberAge = member.Age;

        Assert.Equal(25, memberAge);
    }

    [Fact]
    public void Age_BirthDayIsToday_ReturnsExactYearDifference()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var member = new Member()
        {
            Name = "Test Member",
            DateOfBirth = today.AddYears(-25),
            GymPlanId = 1
        };

        var memberAge = member.Age;

        Assert.Equal(25, memberAge);
    }

    [Fact]
    public void Age_BirthDayNotPassedYet_SubtractOneYear()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var member = new Member()
        {
            Name = "Test Member",
            DateOfBirth = today.AddYears(-25).AddDays(1),
            GymPlanId = 1
        };

        var memberAge = member.Age;

        Assert.Equal(24, memberAge);
    }
}