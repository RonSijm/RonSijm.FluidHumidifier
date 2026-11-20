// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SSM;

public class InnerCloudConnectorGcpConfigurationTargetsFactory(Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> factoryAction = null) : SubResourceFactory<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets>
{

    protected override Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets Create()
    {
        var gcpConfigurationTargetsResult = CreateGcpConfigurationTargets();
        factoryAction?.Invoke(gcpConfigurationTargetsResult);

        return gcpConfigurationTargetsResult;
    }

    private Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets CreateGcpConfigurationTargets()
    {
        var gcpConfigurationTargetsResult = new Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets();

        return gcpConfigurationTargetsResult;
    }

} // End Of Class

public static class InnerCloudConnectorGcpConfigurationTargetsFactoryExtensions
{
}
