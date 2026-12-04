// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerExperimentHttpsEndpointDefinitionFactory(Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition>
{

    protected override Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition Create()
    {
        var httpsEndpointDefinitionResult = CreateHttpsEndpointDefinition();
        factoryAction?.Invoke(httpsEndpointDefinitionResult);

        return httpsEndpointDefinitionResult;
    }

    private Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition CreateHttpsEndpointDefinition()
    {
        var httpsEndpointDefinitionResult = new Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition();

        return httpsEndpointDefinitionResult;
    }

} // End Of Class

public static class InnerExperimentHttpsEndpointDefinitionFactoryExtensions
{
}
