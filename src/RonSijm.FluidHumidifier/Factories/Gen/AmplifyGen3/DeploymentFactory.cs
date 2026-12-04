// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class DeploymentFactory(string resourceName = null, Action<Humidifier.AmplifyGen3.Deployment> factoryAction = null) : ResourceFactory<Humidifier.AmplifyGen3.Deployment>(resourceName)
{

    protected override Humidifier.AmplifyGen3.Deployment Create()
    {
        var deploymentResult = CreateDeployment();
        factoryAction?.Invoke(deploymentResult);

        return deploymentResult;
    }

    private Humidifier.AmplifyGen3.Deployment CreateDeployment()
    {
        var deploymentResult = new Humidifier.AmplifyGen3.Deployment
        {
            GivenName = InputResourceName,
        };

        return deploymentResult;
    }

} // End Of Class

public static class DeploymentFactoryExtensions
{
}
