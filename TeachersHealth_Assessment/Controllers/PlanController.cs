using MediatR;
using Microsoft.AspNetCore.Mvc;
using TeachersHealth_Assessment.Domain.Plans;
using TeachersHealth_Assessment.Models;

namespace TeachersHealth_Assessment.Controllers;

[ApiController]
[Route("[controller]")]
public class PlanController : ControllerBase
{
    private readonly IMediator _mediator;

    public PlanController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Controller to list available insurance plans
    [HttpGet]
    public IActionResult GetPlans()
    {
        var result = _mediator.Send(new GetPlansQuery());
        return Ok(result);
    }

    // Controller to let user add plan(s) to selection
    [HttpPost]
    public IActionResult AddPlans(Plan plan)
    {
        _mediator.Send(new AddPlansCommand(plan));
        return Ok();
    }
}