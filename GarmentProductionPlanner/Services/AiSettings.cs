namespace GarmentProductionPlanner.Services
{
    public class AiSettings
    {
        public bool EnableAi { get; set; } = true;
        public int CapacityPerDay { get; set; } = 200;
        public string Mode { get; set; } = "RULE";
    }

    public class AiEstimationResult
    {
        public int EstimatedDays { get; set; }
        public string RiskLevel { get; set; } = string.Empty;
        public string AiNotes { get; set; } = string.Empty;
    }
}
