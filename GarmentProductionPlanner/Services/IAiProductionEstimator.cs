namespace GarmentProductionPlanner.Services
{
    public interface IAiProductionEstimator
    {
        AiEstimationResult Estimate(string productType, string fabricType, int quantity, DateTime deadline);
    }
}
