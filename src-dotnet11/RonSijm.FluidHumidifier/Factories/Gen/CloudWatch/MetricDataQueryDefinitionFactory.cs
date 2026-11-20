// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class MetricDataQueryDefinitionFactory(string resourceName = null, Action<Humidifier.CloudWatch.MetricDataQueryDefinition> factoryAction = null) : ResourceFactory<Humidifier.CloudWatch.MetricDataQueryDefinition>(resourceName)
{

    protected override Humidifier.CloudWatch.MetricDataQueryDefinition Create()
    {
        var metricDataQueryDefinitionResult = CreateMetricDataQueryDefinition();
        factoryAction?.Invoke(metricDataQueryDefinitionResult);

        return metricDataQueryDefinitionResult;
    }

    private Humidifier.CloudWatch.MetricDataQueryDefinition CreateMetricDataQueryDefinition()
    {
        var metricDataQueryDefinitionResult = new Humidifier.CloudWatch.MetricDataQueryDefinition
        {
            GivenName = InputResourceName,
        };

        return metricDataQueryDefinitionResult;
    }

} // End Of Class

public static class MetricDataQueryDefinitionFactoryExtensions
{
}
