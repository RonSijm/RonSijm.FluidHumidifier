// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppNetworkConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.NetworkConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.NetworkConfig>
{

    protected override Humidifier.AmplifyGen3.AppTypes.NetworkConfig Create()
    {
        var networkConfigResult = CreateNetworkConfig();
        factoryAction?.Invoke(networkConfigResult);

        return networkConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.NetworkConfig CreateNetworkConfig()
    {
        var networkConfigResult = new Humidifier.AmplifyGen3.AppTypes.NetworkConfig();

        return networkConfigResult;
    }

} // End Of Class

public static class InnerAppNetworkConfigFactoryExtensions
{
}
