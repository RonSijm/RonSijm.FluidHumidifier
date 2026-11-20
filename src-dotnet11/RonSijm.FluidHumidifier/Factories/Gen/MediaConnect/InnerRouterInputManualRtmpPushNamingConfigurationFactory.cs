// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerRouterInputManualRtmpPushNamingConfigurationFactory(Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration>
{

    protected override Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration Create()
    {
        var manualRtmpPushNamingConfigurationResult = CreateManualRtmpPushNamingConfiguration();
        factoryAction?.Invoke(manualRtmpPushNamingConfigurationResult);

        return manualRtmpPushNamingConfigurationResult;
    }

    private Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration CreateManualRtmpPushNamingConfiguration()
    {
        var manualRtmpPushNamingConfigurationResult = new Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration();

        return manualRtmpPushNamingConfigurationResult;
    }

} // End Of Class

public static class InnerRouterInputManualRtmpPushNamingConfigurationFactoryExtensions
{
}
