// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerFlowManualRtmpPushNamingConfigurationFactory(Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration>
{

    protected override Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration Create()
    {
        var manualRtmpPushNamingConfigurationResult = CreateManualRtmpPushNamingConfiguration();
        factoryAction?.Invoke(manualRtmpPushNamingConfigurationResult);

        return manualRtmpPushNamingConfigurationResult;
    }

    private Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration CreateManualRtmpPushNamingConfiguration()
    {
        var manualRtmpPushNamingConfigurationResult = new Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration();

        return manualRtmpPushNamingConfigurationResult;
    }

} // End Of Class

public static class InnerFlowManualRtmpPushNamingConfigurationFactoryExtensions
{
}
