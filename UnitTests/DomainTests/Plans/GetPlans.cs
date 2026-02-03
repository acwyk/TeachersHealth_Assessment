using Microsoft.Extensions.Logging;
using Moq;
using TeachersHealth_Assessment.Data;
using TeachersHealth_Assessment.Domain.Plans;

namespace TeachersHealth_Assessment.UnitTests.DomainTests.Plans;

public class GetPlansQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsPlans_FromDbConnector()
    {
        // Arrange
        // Done this way for brevity.
        // Ideally, we should construct test data that isn't seed data. 
        var expected = SeedData.PlansSeed;

        var dbConnector = new Mock<IDbConnector>();
        dbConnector
            .Setup(x => x.GetPlans())
            .Returns(expected);

        var logger = new Mock<ILogger<GetPlansQueryHandler>>();

        var handler = new GetPlansQueryHandler(dbConnector.Object, logger.Object);
        var query = new GetPlansQuery();
        var ct = CancellationToken.None;

        // Act
        var result = await handler.Handle(query, ct);

        // Assert
        Assert.Same(expected, result);
        Assert.Equal(expected.Count, result.Count);

        dbConnector.Verify(x => x.GetPlans(), Times.Once);
    }
}