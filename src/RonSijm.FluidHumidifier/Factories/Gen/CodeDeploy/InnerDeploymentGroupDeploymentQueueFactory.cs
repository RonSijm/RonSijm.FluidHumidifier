// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CodeDeploy;

public class InnerDeploymentGroupDeploymentQueueFactory(Action<Humidifier.CodeDeploy.DeploymentGroupTypes.DeploymentQueue> factoryAction = null) : SubResourceFactory<Humidifier.CodeDeploy.DeploymentGroupTypes.DeploymentQueue>
{

    protected override Humidifier.CodeDeploy.DeploymentGroupTypes.DeploymentQueue Create()
    {
        var deploymentQueueResult = CreateDeploymentQueue();
        factoryAction?.Invoke(deploymentQueueResult);

        return deploymentQueueResult;
    }

    private Humidifier.CodeDeploy.DeploymentGroupTypes.DeploymentQueue CreateDeploymentQueue()
    {
        var deploymentQueueResult = new Humidifier.CodeDeploy.DeploymentGroupTypes.DeploymentQueue();

        return deploymentQueueResult;
    }

} // End Of Class

public static class InnerDeploymentGroupDeploymentQueueFactoryExtensions
{
}
