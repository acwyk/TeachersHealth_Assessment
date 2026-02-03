using System.Reflection.Metadata;
using MediatR;
using TeachersHealth_Assessment.Data;
using TeachersHealth_Assessment.Models;

namespace TeachersHealth_Assessment.Domain.Plans;

public class GetPlansQueryHandler : IRequestHandler<GetPlansQuery, IReadOnlyList<PlanDto>>
{
    private readonly IDbConnector _dbConnector;
    private readonly ILogger<GetPlansQueryHandler> _logger;

    public GetPlansQueryHandler(IDbConnector dbConnector, ILogger<GetPlansQueryHandler> logger)
    {
        _dbConnector = dbConnector;
        _logger = logger;
    }

    public Task<IReadOnlyList<PlanDto>> Handle(GetPlansQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("{ClassName}:{Method} :: Fetching Plans data from database",
            typeof(GetPlansQueryHandler),
            typeof(Handle));

        try
        {
            var plans = _dbConnector.GetPlans();
            return Task.FromResult(plans);
        }
        catch (Exception e)
        {
            _logger.LogError("{ClassName}:{Method} :: Error creating record for: {Error}",
                typeof(GetPlansQueryHandler),
                typeof(Handle),
                e.Message);

            // We should have a custom type of error that provides useful information when thrown.
            // For now, we'll just rethrow the exception.'
            throw;
        }
    }
}