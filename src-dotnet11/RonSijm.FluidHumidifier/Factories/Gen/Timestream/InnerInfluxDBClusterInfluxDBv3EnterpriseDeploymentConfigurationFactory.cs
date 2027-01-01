// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Timestream;

public class InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory(Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration>
{

    protected override Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration Create()
    {
        var influxDBv3EnterpriseDeploymentConfigurationResult = CreateInfluxDBv3EnterpriseDeploymentConfiguration();
        factoryAction?.Invoke(influxDBv3EnterpriseDeploymentConfigurationResult);

        return influxDBv3EnterpriseDeploymentConfigurationResult;
    }

    private Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration CreateInfluxDBv3EnterpriseDeploymentConfiguration()
    {
        var influxDBv3EnterpriseDeploymentConfigurationResult = new Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration();

        return influxDBv3EnterpriseDeploymentConfigurationResult;
    }

} // End Of Class

public static class InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactoryExtensions
{
}
