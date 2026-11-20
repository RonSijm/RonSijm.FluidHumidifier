// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerFlowSourceManualRtmpPushNamingConfigurationFactory(Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration>
{

    protected override Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration Create()
    {
        var manualRtmpPushNamingConfigurationResult = CreateManualRtmpPushNamingConfiguration();
        factoryAction?.Invoke(manualRtmpPushNamingConfigurationResult);

        return manualRtmpPushNamingConfigurationResult;
    }

    private Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration CreateManualRtmpPushNamingConfiguration()
    {
        var manualRtmpPushNamingConfigurationResult = new Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration();

        return manualRtmpPushNamingConfigurationResult;
    }

} // End Of Class

public static class InnerFlowSourceManualRtmpPushNamingConfigurationFactoryExtensions
{
}
