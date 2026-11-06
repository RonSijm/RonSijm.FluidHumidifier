// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EMR;

public class InnerClusterEMRConfigurationFactory(Action<Humidifier.EMR.ClusterTypes.EMRConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.EMR.ClusterTypes.EMRConfiguration>
{

    protected override Humidifier.EMR.ClusterTypes.EMRConfiguration Create()
    {
        var eMRConfigurationResult = CreateEMRConfiguration();
        factoryAction?.Invoke(eMRConfigurationResult);

        return eMRConfigurationResult;
    }

    private Humidifier.EMR.ClusterTypes.EMRConfiguration CreateEMRConfiguration()
    {
        var eMRConfigurationResult = new Humidifier.EMR.ClusterTypes.EMRConfiguration();

        return eMRConfigurationResult;
    }

} // End Of Class

public static class InnerClusterEMRConfigurationFactoryExtensions
{
}
