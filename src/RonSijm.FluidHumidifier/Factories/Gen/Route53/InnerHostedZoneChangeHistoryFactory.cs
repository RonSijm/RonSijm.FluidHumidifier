// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Route53;

public class InnerHostedZoneChangeHistoryFactory(Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> factoryAction = null) : SubResourceFactory<Humidifier.Route53.HostedZoneTypes.ChangeHistory>
{

    protected override Humidifier.Route53.HostedZoneTypes.ChangeHistory Create()
    {
        var changeHistoryResult = CreateChangeHistory();
        factoryAction?.Invoke(changeHistoryResult);

        return changeHistoryResult;
    }

    private Humidifier.Route53.HostedZoneTypes.ChangeHistory CreateChangeHistory()
    {
        var changeHistoryResult = new Humidifier.Route53.HostedZoneTypes.ChangeHistory();

        return changeHistoryResult;
    }

} // End Of Class

public static class InnerHostedZoneChangeHistoryFactoryExtensions
{
}
