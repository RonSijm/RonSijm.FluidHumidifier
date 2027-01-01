// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MWAA;

public class InnerEnvironmentIdentityCenterConfigurationFactory(Action<Humidifier.MWAA.EnvironmentTypes.IdentityCenterConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MWAA.EnvironmentTypes.IdentityCenterConfiguration>
{

    protected override Humidifier.MWAA.EnvironmentTypes.IdentityCenterConfiguration Create()
    {
        var identityCenterConfigurationResult = CreateIdentityCenterConfiguration();
        factoryAction?.Invoke(identityCenterConfigurationResult);

        return identityCenterConfigurationResult;
    }

    private Humidifier.MWAA.EnvironmentTypes.IdentityCenterConfiguration CreateIdentityCenterConfiguration()
    {
        var identityCenterConfigurationResult = new Humidifier.MWAA.EnvironmentTypes.IdentityCenterConfiguration();

        return identityCenterConfigurationResult;
    }

} // End Of Class

public static class InnerEnvironmentIdentityCenterConfigurationFactoryExtensions
{
}
