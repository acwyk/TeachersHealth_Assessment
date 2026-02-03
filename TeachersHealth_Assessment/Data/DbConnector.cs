using TeachersHealth_Assessment.Models;

namespace TeachersHealth_Assessment.Data;

public interface IDbConnector
{
    void StorePlanSelection(Plan plan);
    IReadOnlyList<PlanDto> GetUserPlans();
    IReadOnlyList<PlanDto> GetPlans();
}

public class DbConnector : IDbConnector
{
    // Code here would connect to a database of some kind. Most commonly MSSQL or Postgres for this kind of application.

    // The code below mocks out the data returned from the database.
    private readonly IReadOnlyList<PlanDto> PlansSeed = SeedData.PlansSeed;
    private readonly List<PlanDto> UserPlans = new();

    public void StorePlanSelection(Plan plan)
    {
        PlanDto planToAdd = new()
        {
            PlanName = plan.PlanName,
            LevelOfCoverage = plan.LevelOfCoverage,
            HospitalCoverage = plan.HospitalCoverage,
            ExtrasIncluded = plan.ExtrasIncluded,
            Extras = plan.Extras,
            Premium = plan.Premium
        };
        UserPlans.Add(planToAdd);
    }

    public IReadOnlyList<PlanDto> GetUserPlans()
    {
        return UserPlans;
    }

    public IReadOnlyList<PlanDto> GetPlans()
    {
        return PlansSeed;
    }
}