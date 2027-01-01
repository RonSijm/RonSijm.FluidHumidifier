// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory(Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration>
{

    protected override Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration Create()
    {
        var keyFrameFabricSwitchingConfigurationResult = CreateKeyFrameFabricSwitchingConfiguration();
        factoryAction?.Invoke(keyFrameFabricSwitchingConfigurationResult);

        return keyFrameFabricSwitchingConfigurationResult;
    }

    private Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration CreateKeyFrameFabricSwitchingConfiguration()
    {
        var keyFrameFabricSwitchingConfigurationResult = new Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration();

        return keyFrameFabricSwitchingConfigurationResult;
    }

} // End Of Class

public static class InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactoryExtensions
{
}
