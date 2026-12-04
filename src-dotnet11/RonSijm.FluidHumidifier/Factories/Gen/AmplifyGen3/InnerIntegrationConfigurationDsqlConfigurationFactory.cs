// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerIntegrationConfigurationDsqlConfigurationFactory(Action<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.DsqlConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.DsqlConfiguration>
{

    protected override Humidifier.AmplifyGen3.IntegrationConfigurationTypes.DsqlConfiguration Create()
    {
        var dsqlConfigurationResult = CreateDsqlConfiguration();
        factoryAction?.Invoke(dsqlConfigurationResult);

        return dsqlConfigurationResult;
    }

    private Humidifier.AmplifyGen3.IntegrationConfigurationTypes.DsqlConfiguration CreateDsqlConfiguration()
    {
        var dsqlConfigurationResult = new Humidifier.AmplifyGen3.IntegrationConfigurationTypes.DsqlConfiguration();

        return dsqlConfigurationResult;
    }

} // End Of Class

public static class InnerIntegrationConfigurationDsqlConfigurationFactoryExtensions
{
}
