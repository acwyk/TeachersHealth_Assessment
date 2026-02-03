using MediatR;
using TeachersHealth_Assessment.Models;

namespace TeachersHealth_Assessment.Domain.Plans;

public class GetPlansQuery : IRequest<IReadOnlyList<PlanDto>>
{
}