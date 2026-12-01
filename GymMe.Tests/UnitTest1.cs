using GymMe.Model; // Adjust to your actual namespace
using Xunit;

namespace GymMe.Tests;

public class SmokeTests
{
    [Fact]
    public void CanReferenceGymMeProject()
    {
        // Arrange & Act
        var session = new TrainingSession();

        // Assert
        Assert.NotNull(session);
    }
}
