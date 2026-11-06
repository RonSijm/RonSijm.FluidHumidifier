// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ECS;

public class InnerDaemonTaskDefinitionLogDriverVolumeConfigurationFactory(Action<Humidifier.ECS.DaemonTaskDefinitionTypes.LogDriverVolumeConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ECS.DaemonTaskDefinitionTypes.LogDriverVolumeConfiguration>
{

    protected override Humidifier.ECS.DaemonTaskDefinitionTypes.LogDriverVolumeConfiguration Create()
    {
        var logDriverVolumeConfigurationResult = CreateLogDriverVolumeConfiguration();
        factoryAction?.Invoke(logDriverVolumeConfigurationResult);

        return logDriverVolumeConfigurationResult;
    }

    private Humidifier.ECS.DaemonTaskDefinitionTypes.LogDriverVolumeConfiguration CreateLogDriverVolumeConfiguration()
    {
        var logDriverVolumeConfigurationResult = new Humidifier.ECS.DaemonTaskDefinitionTypes.LogDriverVolumeConfiguration();

        return logDriverVolumeConfigurationResult;
    }

} // End Of Class

public static class InnerDaemonTaskDefinitionLogDriverVolumeConfigurationFactoryExtensions
{
}
