// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3;

public class InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory(Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> factoryAction = null) : SubResourceFactory<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria>
{

    protected override Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria Create()
    {
        var costAndUsageReportsSelectionCriteriaResult = CreateCostAndUsageReportsSelectionCriteria();
        factoryAction?.Invoke(costAndUsageReportsSelectionCriteriaResult);

        return costAndUsageReportsSelectionCriteriaResult;
    }

    private Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria CreateCostAndUsageReportsSelectionCriteria()
    {
        var costAndUsageReportsSelectionCriteriaResult = new Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria();

        return costAndUsageReportsSelectionCriteriaResult;
    }

} // End Of Class

public static class InnerStorageLensCostAndUsageReportsSelectionCriteriaFactoryExtensions
{
}
