// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentNetworkConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.NetworkConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.NetworkConfig>
{

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.NetworkConfig Create()
    {
        var networkConfigResult = CreateNetworkConfig();
        factoryAction?.Invoke(networkConfigResult);

        return networkConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.NetworkConfig CreateNetworkConfig()
    {
        var networkConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.NetworkConfig();

        return networkConfigResult;
    }

} // End Of Class

public static class InnerEnvironmentNetworkConfigFactoryExtensions
{
}
