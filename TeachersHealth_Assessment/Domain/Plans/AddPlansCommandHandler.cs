using System.Reflection.Metadata;
using MediatR;
using TeachersHealth_Assessment.Data;

namespace TeachersHealth_Assessment.Domain.Plans;

public class AddPlansCommandHandler : IRequestHandler<AddPlansCommand>
{
    private readonly IDbConnector _dbConnector;
    private readonly ILogger<AddPlansCommandHandler> _logger;

    public AddPlansCommandHandler(IDbConnector dbConnector, ILogger<AddPlansCommandHandler> logger)
    {
        _dbConnector = dbConnector;
        _logger = logger;
    }

    public Task Handle(AddPlansCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("{ClassName}:{Method} :: Storing Plan selection in database",
            typeof(AddPlansCommandHandler),
            typeof(Handle));

        try
        {
            _dbConnector.StorePlanSelection(request.Plan);
        }
        catch (Exception e)
        {
            _logger.LogError("{ClassName}:{Method} :: Error creating record for: {Error}",
                typeof(AddPlansCommandHandler),
                typeof(Handle),
                e.Message);

            // We should have a custom type of error that provides useful information when thrown.
            // For now, we'll just rethrow the exception.'
            throw;
        }

        return Task.CompletedTask;
    }
}