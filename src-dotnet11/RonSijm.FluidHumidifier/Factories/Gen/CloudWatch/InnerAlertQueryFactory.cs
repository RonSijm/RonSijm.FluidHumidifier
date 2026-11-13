// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerAlertQueryFactory(Action<Humidifier.CloudWatch.AlertTypes.Query> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.AlertTypes.Query>
{

    protected override Humidifier.CloudWatch.AlertTypes.Query Create()
    {
        var queryResult = CreateQuery();
        factoryAction?.Invoke(queryResult);

        return queryResult;
    }

    private Humidifier.CloudWatch.AlertTypes.Query CreateQuery()
    {
        var queryResult = new Humidifier.CloudWatch.AlertTypes.Query();

        return queryResult;
    }

} // End Of Class

public static class InnerAlertQueryFactoryExtensions
{
}
