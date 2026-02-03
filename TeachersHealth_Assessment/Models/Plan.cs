namespace TeachersHealth_Assessment.Models;

public class Plan
{
    public string PlanName { get; set; }
    public string LevelOfCoverage { get; set; }
    public bool HospitalCoverage { get; set; }
    public bool ExtrasIncluded { get; set; }
    public Extras? Extras { get; set; }
    public decimal Premium { get; set; }
}