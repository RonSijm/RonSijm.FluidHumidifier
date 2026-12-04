// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentEnvironmentAliasConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentAliasConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentAliasConfig>
{

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentAliasConfig Create()
    {
        var environmentAliasConfigResult = CreateEnvironmentAliasConfig();
        factoryAction?.Invoke(environmentAliasConfigResult);

        return environmentAliasConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentAliasConfig CreateEnvironmentAliasConfig()
    {
        var environmentAliasConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentAliasConfig();

        return environmentAliasConfigResult;
    }

} // End Of Class

public static class InnerEnvironmentEnvironmentAliasConfigFactoryExtensions
{
}
