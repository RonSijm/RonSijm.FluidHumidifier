// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppEnvironmentAliasConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.EnvironmentAliasConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.EnvironmentAliasConfig>
{

    protected override Humidifier.AmplifyGen3.AppTypes.EnvironmentAliasConfig Create()
    {
        var environmentAliasConfigResult = CreateEnvironmentAliasConfig();
        factoryAction?.Invoke(environmentAliasConfigResult);

        return environmentAliasConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.EnvironmentAliasConfig CreateEnvironmentAliasConfig()
    {
        var environmentAliasConfigResult = new Humidifier.AmplifyGen3.AppTypes.EnvironmentAliasConfig();

        return environmentAliasConfigResult;
    }

} // End Of Class

public static class InnerAppEnvironmentAliasConfigFactoryExtensions
{
}
