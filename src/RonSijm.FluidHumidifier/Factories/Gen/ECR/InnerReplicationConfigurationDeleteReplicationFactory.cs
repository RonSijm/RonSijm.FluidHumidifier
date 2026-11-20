// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ECR;

public class InnerReplicationConfigurationDeleteReplicationFactory(Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> factoryAction = null) : SubResourceFactory<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication>
{

    protected override Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication Create()
    {
        var deleteReplicationResult = CreateDeleteReplication();
        factoryAction?.Invoke(deleteReplicationResult);

        return deleteReplicationResult;
    }

    private Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication CreateDeleteReplication()
    {
        var deleteReplicationResult = new Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication();

        return deleteReplicationResult;
    }

} // End Of Class

public static class InnerReplicationConfigurationDeleteReplicationFactoryExtensions
{
}
