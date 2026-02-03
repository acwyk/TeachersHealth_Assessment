using TeachersHealth_Assessment.Models;

namespace TeachersHealth_Assessment.Data;

public class SeedData
{
    public static readonly List<PlanDto> PlansSeed =
    [
        new()
        {
            Id = Guid.NewGuid(),
            PlanName = "Complete Coverage",
            LevelOfCoverage = "Gold",
            HospitalCoverage = true,
            ExtrasIncluded = true,
            Extras = new Extras(),
            Premium = 1500
        },
        new()
        {
            Id = Guid.NewGuid(),
            PlanName = "For Most Of Life",
            LevelOfCoverage = "Silver",
            HospitalCoverage = true,
            ExtrasIncluded = true,
            Extras = new Extras(),
            Premium = 1000
        },
        new()
        {
            Id = Guid.NewGuid(),
            PlanName = "Basics Only",
            LevelOfCoverage = "Bronze",
            HospitalCoverage = true,
            ExtrasIncluded = true,
            Extras = new Extras(),
            Premium = 1000
        },
        new()
        {
            Id = Guid.NewGuid(),
            PlanName = "Extras Only",
            LevelOfCoverage = "Extras",
            HospitalCoverage = false,
            ExtrasIncluded = true,
            Extras = new Extras(),
            Premium = 1000
        },
        new()
        {
            Id = Guid.NewGuid(),
            PlanName = "Hospital Only",
            LevelOfCoverage = "Hospital",
            HospitalCoverage = true,
            ExtrasIncluded = false,
            Extras = null,
            Premium = 1500
        }
    ];
}