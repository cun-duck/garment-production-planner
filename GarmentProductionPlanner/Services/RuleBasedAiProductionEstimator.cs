using Microsoft.Extensions.Options;

namespace GarmentProductionPlanner.Services
{
    public class RuleBasedAiProductionEstimator : IAiProductionEstimator
    {
        private readonly AiSettings _settings;

        public RuleBasedAiProductionEstimator(IOptions<AiSettings> settings)
        {
            _settings = settings.Value;
        }

        public AiEstimationResult Estimate(string productType, string fabricType, int quantity, DateTime deadline)
        {
            if (!_settings.EnableAi)
            {
                return new AiEstimationResult { RiskLevel = "N/A", AiNotes = "Bantuan AI dinonaktifkan." };
            }

            // Multipliers (as defined in heuristics)
            double complexityMultiplier = productType.ToLower() switch
            {
                "t-shirt" => 1.0,
                "polo" => 1.2,
                "hoodie" => 1.5,
                _ => 1.0
            };

            double fabricMultiplier = fabricType.ToLower() switch
            {
                "cotton" => 1.0,
                "polyester" => 1.1,
                "denim" => 1.3,
                _ => 1.0
            };

            // Calculation: days = ceil((quantity / capacityPerDay) * complexity * fabricMultiplier)
            int estimatedDays = (int)Math.Ceiling((quantity / (double)_settings.CapacityPerDay) * complexityMultiplier * fabricMultiplier);

            // Risk Assessment
            int daysUntilDeadline = (deadline.Date - DateTime.Today).Days;
            string riskLevel;
            
            if (estimatedDays > daysUntilDeadline)
            {
                riskLevel = "Tinggi";
            }
            else if (estimatedDays >= daysUntilDeadline - 2) // Close gap
            {
                riskLevel = "Sedang";
            }
            else
            {
                riskLevel = "Rendah";
            }

            return new AiEstimationResult
            {
                EstimatedDays = estimatedDays,
                RiskLevel = riskLevel,
                AiNotes = $"Berdasarkan jumlah & kompleksitas, estimasi {estimatedDays} hari. Margin deadline: {daysUntilDeadline - estimatedDays} hari (Risiko {riskLevel})."
            };
        }
    }
}
