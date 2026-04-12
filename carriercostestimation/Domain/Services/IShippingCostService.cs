namespace carriercostestimation.Domain
{
    public interface IShippingCostService
    {
        CostEstimationResult EstimateCost(CostEstimationRequest request);
    }
}
