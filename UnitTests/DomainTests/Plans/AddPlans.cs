using Microsoft.Extensions.Logging;
using Moq;
using TeachersHealth_Assessment.Data;
using TeachersHealth_Assessment.Domain.Plans;
using TeachersHealth_Assessment.Models;

namespace TeachersHealth_Assessment.UnitTests.DomainTests.Plans;

public class AddPlansCommandHandlerTests
{
    [Fact]
    public async Task Handle_StoresSelectedPlan_InDbConnector()
    {
        // Arrange
        var stored = new List<PlanDto>();
        var dbConnector = new Mock<IDbConnector>();
        dbConnector.Setup(x => x.GetUserPlans()).Returns(stored);
        dbConnector
            .Setup(x => x.StorePlanSelection(It.IsAny<Plan>()))
            .Callback<Plan>(p => stored.Add((PlanDto)p));

        var logger = new Mock<ILogger<AddPlansCommandHandler>>();

        var handler = new AddPlansCommandHandler(dbConnector.Object, logger.Object);

        var selectedPlan = new PlanDto
        {
            PlanName = "Test Plan",
            LevelOfCoverage = "Gold",
            HospitalCoverage = true,
            ExtrasIncluded = false,
            Extras = null,
            Premium = 123.45m
        };

        var command = new AddPlansCommand(selectedPlan);
        var ct = CancellationToken.None;

        // Pre-assert
        Assert.Empty(dbConnector.Object.GetUserPlans());

        // Act
        await handler.Handle(command, ct);

        // Assert
        var userPlans = dbConnector.Object.GetUserPlans();
        Assert.Single(userPlans);
        Assert.Equal(selectedPlan.PlanName, userPlans[0].PlanName);
        Assert.Equal(selectedPlan.LevelOfCoverage, userPlans[0].LevelOfCoverage);
        Assert.Equal(selectedPlan.HospitalCoverage, userPlans[0].HospitalCoverage);
        Assert.Equal(selectedPlan.ExtrasIncluded, userPlans[0].ExtrasIncluded);
        Assert.Equal(selectedPlan.Premium, userPlans[0].Premium);

        logger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_DoesNotThrow_AndReturnsCompletedTask()
    {
        // Arrange
        var dbConnector = new Mock<IDbConnector>();
        var logger = new Mock<ILogger<AddPlansCommandHandler>>();
        var handler = new AddPlansCommandHandler(dbConnector.Object, logger.Object);

        var command = new AddPlansCommand(new PlanDto { PlanName = "Test Plan", Premium = 1m });

        // Act
        var task = handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(task);
        await task;
    }
}