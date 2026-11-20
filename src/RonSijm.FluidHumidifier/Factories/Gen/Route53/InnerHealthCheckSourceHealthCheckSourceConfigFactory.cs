// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Route53;

public class InnerHealthCheckSourceHealthCheckSourceConfigFactory(Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> factoryAction = null) : SubResourceFactory<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig>
{

    protected override Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig Create()
    {
        var healthCheckSourceConfigResult = CreateHealthCheckSourceConfig();
        factoryAction?.Invoke(healthCheckSourceConfigResult);

        return healthCheckSourceConfigResult;
    }

    private Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig CreateHealthCheckSourceConfig()
    {
        var healthCheckSourceConfigResult = new Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig();

        return healthCheckSourceConfigResult;
    }

} // End Of Class

public static class InnerHealthCheckSourceHealthCheckSourceConfigFactoryExtensions
{
}
