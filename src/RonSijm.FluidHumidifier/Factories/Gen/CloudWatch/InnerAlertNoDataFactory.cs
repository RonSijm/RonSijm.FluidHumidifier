// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerAlertNoDataFactory(Action<Humidifier.CloudWatch.AlertTypes.NoData> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.AlertTypes.NoData>
{

    protected override Humidifier.CloudWatch.AlertTypes.NoData Create()
    {
        var noDataResult = CreateNoData();
        factoryAction?.Invoke(noDataResult);

        return noDataResult;
    }

    private Humidifier.CloudWatch.AlertTypes.NoData CreateNoData()
    {
        var noDataResult = new Humidifier.CloudWatch.AlertTypes.NoData();

        return noDataResult;
    }

} // End Of Class

public static class InnerAlertNoDataFactoryExtensions
{
}
