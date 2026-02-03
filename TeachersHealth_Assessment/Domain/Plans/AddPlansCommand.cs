using MediatR;
using TeachersHealth_Assessment.Models;

namespace TeachersHealth_Assessment.Domain.Plans;

public record AddPlansCommand(Plan Plan) : IRequest;