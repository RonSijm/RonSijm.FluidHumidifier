// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ECR;

public class InnerReplicationConfigurationReplicationRuleFactory(Action<Humidifier.ECR.ReplicationConfigurationTypes.ReplicationRule> factoryAction = null) : SubResourceFactory<Humidifier.ECR.ReplicationConfigurationTypes.ReplicationRule>
{

    internal InnerReplicationConfigurationDeleteReplicationFactory DeleteReplicationFactory { get; set; }

    protected override Humidifier.ECR.ReplicationConfigurationTypes.ReplicationRule Create()
    {
        var replicationRuleResult = CreateReplicationRule();
        factoryAction?.Invoke(replicationRuleResult);

        return replicationRuleResult;
    }

    private Humidifier.ECR.ReplicationConfigurationTypes.ReplicationRule CreateReplicationRule()
    {
        var replicationRuleResult = new Humidifier.ECR.ReplicationConfigurationTypes.ReplicationRule();

        return replicationRuleResult;
    }
    public override void CreateChildren(Humidifier.ECR.ReplicationConfigurationTypes.ReplicationRule result)
    {
        base.CreateChildren(result);

        result.DeleteReplication ??= DeleteReplicationFactory?.Build();
    }

} // End Of Class

public static class InnerReplicationConfigurationReplicationRuleFactoryExtensions
{
    public static CombinedResult<InnerReplicationConfigurationReplicationRuleFactory, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication(this InnerReplicationConfigurationReplicationRuleFactory parentFactory, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null)
    {
        parentFactory.DeleteReplicationFactory = new InnerReplicationConfigurationDeleteReplicationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.DeleteReplicationFactory);
    }

    public static CombinedResult<InnerReplicationConfigurationReplicationRuleFactory, T1, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1>(this CombinedResult<InnerReplicationConfigurationReplicationRuleFactory, T1> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, WithDeleteReplication(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerReplicationConfigurationReplicationRuleFactory, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1>(this CombinedResult<T1, InnerReplicationConfigurationReplicationRuleFactory> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, WithDeleteReplication(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerReplicationConfigurationReplicationRuleFactory, T1, T2, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1, T2>(this CombinedResult<InnerReplicationConfigurationReplicationRuleFactory, T1, T2> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDeleteReplication(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerReplicationConfigurationReplicationRuleFactory, T2, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1, T2>(this CombinedResult<T1, InnerReplicationConfigurationReplicationRuleFactory, T2> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDeleteReplication(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerReplicationConfigurationReplicationRuleFactory, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1, T2>(this CombinedResult<T1, T2, InnerReplicationConfigurationReplicationRuleFactory> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDeleteReplication(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerReplicationConfigurationReplicationRuleFactory, T1, T2, T3, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1, T2, T3>(this CombinedResult<InnerReplicationConfigurationReplicationRuleFactory, T1, T2, T3> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDeleteReplication(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerReplicationConfigurationReplicationRuleFactory, T2, T3, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1, T2, T3>(this CombinedResult<T1, InnerReplicationConfigurationReplicationRuleFactory, T2, T3> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDeleteReplication(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerReplicationConfigurationReplicationRuleFactory, T3, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1, T2, T3>(this CombinedResult<T1, T2, InnerReplicationConfigurationReplicationRuleFactory, T3> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDeleteReplication(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerReplicationConfigurationReplicationRuleFactory, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerReplicationConfigurationReplicationRuleFactory> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDeleteReplication(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerReplicationConfigurationReplicationRuleFactory, T1, T2, T3, T4, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1, T2, T3, T4>(this CombinedResult<InnerReplicationConfigurationReplicationRuleFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDeleteReplication(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerReplicationConfigurationReplicationRuleFactory, T2, T3, T4, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1, T2, T3, T4>(this CombinedResult<T1, InnerReplicationConfigurationReplicationRuleFactory, T2, T3, T4> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDeleteReplication(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerReplicationConfigurationReplicationRuleFactory, T3, T4, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerReplicationConfigurationReplicationRuleFactory, T3, T4> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDeleteReplication(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerReplicationConfigurationReplicationRuleFactory, T4, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerReplicationConfigurationReplicationRuleFactory, T4> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDeleteReplication(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerReplicationConfigurationReplicationRuleFactory, InnerReplicationConfigurationDeleteReplicationFactory> WithDeleteReplication<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerReplicationConfigurationReplicationRuleFactory> combinedResult, Action<Humidifier.ECR.ReplicationConfigurationTypes.DeleteReplication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDeleteReplication(combinedResult.T5, subFactoryAction).T2);
}
