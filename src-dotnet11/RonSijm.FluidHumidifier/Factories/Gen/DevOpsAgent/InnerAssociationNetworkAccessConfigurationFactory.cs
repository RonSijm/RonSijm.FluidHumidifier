// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DevOpsAgent;

public class InnerAssociationNetworkAccessConfigurationFactory(Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration>
{

    internal InnerAssociationPrivateNetworkAccessFactory PrivateAccessFactory { get; set; }

    protected override Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration Create()
    {
        var networkAccessConfigurationResult = CreateNetworkAccessConfiguration();
        factoryAction?.Invoke(networkAccessConfigurationResult);

        return networkAccessConfigurationResult;
    }

    private Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration CreateNetworkAccessConfiguration()
    {
        var networkAccessConfigurationResult = new Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration();

        return networkAccessConfigurationResult;
    }
    public override void CreateChildren(Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration result)
    {
        base.CreateChildren(result);

        result.PrivateAccess ??= PrivateAccessFactory?.Build();
    }

} // End Of Class

public static class InnerAssociationNetworkAccessConfigurationFactoryExtensions
{
    public static CombinedResult<InnerAssociationNetworkAccessConfigurationFactory, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess(this InnerAssociationNetworkAccessConfigurationFactory parentFactory, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null)
    {
        parentFactory.PrivateAccessFactory = new InnerAssociationPrivateNetworkAccessFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.PrivateAccessFactory);
    }

    public static CombinedResult<InnerAssociationNetworkAccessConfigurationFactory, T1, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1>(this CombinedResult<InnerAssociationNetworkAccessConfigurationFactory, T1> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, WithPrivateAccess(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAssociationNetworkAccessConfigurationFactory, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1>(this CombinedResult<T1, InnerAssociationNetworkAccessConfigurationFactory> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, WithPrivateAccess(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAssociationNetworkAccessConfigurationFactory, T1, T2, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1, T2>(this CombinedResult<InnerAssociationNetworkAccessConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPrivateAccess(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAssociationNetworkAccessConfigurationFactory, T2, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1, T2>(this CombinedResult<T1, InnerAssociationNetworkAccessConfigurationFactory, T2> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPrivateAccess(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAssociationNetworkAccessConfigurationFactory, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1, T2>(this CombinedResult<T1, T2, InnerAssociationNetworkAccessConfigurationFactory> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPrivateAccess(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAssociationNetworkAccessConfigurationFactory, T1, T2, T3, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1, T2, T3>(this CombinedResult<InnerAssociationNetworkAccessConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPrivateAccess(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAssociationNetworkAccessConfigurationFactory, T2, T3, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1, T2, T3>(this CombinedResult<T1, InnerAssociationNetworkAccessConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPrivateAccess(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAssociationNetworkAccessConfigurationFactory, T3, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1, T2, T3>(this CombinedResult<T1, T2, InnerAssociationNetworkAccessConfigurationFactory, T3> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPrivateAccess(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAssociationNetworkAccessConfigurationFactory, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAssociationNetworkAccessConfigurationFactory> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPrivateAccess(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAssociationNetworkAccessConfigurationFactory, T1, T2, T3, T4, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1, T2, T3, T4>(this CombinedResult<InnerAssociationNetworkAccessConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrivateAccess(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAssociationNetworkAccessConfigurationFactory, T2, T3, T4, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1, T2, T3, T4>(this CombinedResult<T1, InnerAssociationNetworkAccessConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrivateAccess(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAssociationNetworkAccessConfigurationFactory, T3, T4, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAssociationNetworkAccessConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrivateAccess(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAssociationNetworkAccessConfigurationFactory, T4, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAssociationNetworkAccessConfigurationFactory, T4> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrivateAccess(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAssociationNetworkAccessConfigurationFactory, InnerAssociationPrivateNetworkAccessFactory> WithPrivateAccess<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAssociationNetworkAccessConfigurationFactory> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrivateAccess(combinedResult.T5, subFactoryAction).T2);
}
