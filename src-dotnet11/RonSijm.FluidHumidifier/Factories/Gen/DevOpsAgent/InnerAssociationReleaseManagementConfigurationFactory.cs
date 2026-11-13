// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DevOpsAgent;

public class InnerAssociationReleaseManagementConfigurationFactory(Action<Humidifier.DevOpsAgent.AssociationTypes.ReleaseManagementConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.DevOpsAgent.AssociationTypes.ReleaseManagementConfiguration>
{

    internal InnerAssociationNetworkAccessConfigurationFactory NetworkAccessFactory { get; set; }

    protected override Humidifier.DevOpsAgent.AssociationTypes.ReleaseManagementConfiguration Create()
    {
        var releaseManagementConfigurationResult = CreateReleaseManagementConfiguration();
        factoryAction?.Invoke(releaseManagementConfigurationResult);

        return releaseManagementConfigurationResult;
    }

    private Humidifier.DevOpsAgent.AssociationTypes.ReleaseManagementConfiguration CreateReleaseManagementConfiguration()
    {
        var releaseManagementConfigurationResult = new Humidifier.DevOpsAgent.AssociationTypes.ReleaseManagementConfiguration();

        return releaseManagementConfigurationResult;
    }
    public override void CreateChildren(Humidifier.DevOpsAgent.AssociationTypes.ReleaseManagementConfiguration result)
    {
        base.CreateChildren(result);

        result.NetworkAccess ??= NetworkAccessFactory?.Build();
    }

} // End Of Class

public static class InnerAssociationReleaseManagementConfigurationFactoryExtensions
{
    public static CombinedResult<InnerAssociationReleaseManagementConfigurationFactory, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess(this InnerAssociationReleaseManagementConfigurationFactory parentFactory, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null)
    {
        parentFactory.NetworkAccessFactory = new InnerAssociationNetworkAccessConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.NetworkAccessFactory);
    }

    public static CombinedResult<InnerAssociationReleaseManagementConfigurationFactory, T1, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1>(this CombinedResult<InnerAssociationReleaseManagementConfigurationFactory, T1> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNetworkAccess(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAssociationReleaseManagementConfigurationFactory, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1>(this CombinedResult<T1, InnerAssociationReleaseManagementConfigurationFactory> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNetworkAccess(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAssociationReleaseManagementConfigurationFactory, T1, T2, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1, T2>(this CombinedResult<InnerAssociationReleaseManagementConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNetworkAccess(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAssociationReleaseManagementConfigurationFactory, T2, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1, T2>(this CombinedResult<T1, InnerAssociationReleaseManagementConfigurationFactory, T2> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNetworkAccess(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAssociationReleaseManagementConfigurationFactory, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1, T2>(this CombinedResult<T1, T2, InnerAssociationReleaseManagementConfigurationFactory> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNetworkAccess(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAssociationReleaseManagementConfigurationFactory, T1, T2, T3, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1, T2, T3>(this CombinedResult<InnerAssociationReleaseManagementConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkAccess(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAssociationReleaseManagementConfigurationFactory, T2, T3, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1, T2, T3>(this CombinedResult<T1, InnerAssociationReleaseManagementConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkAccess(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAssociationReleaseManagementConfigurationFactory, T3, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1, T2, T3>(this CombinedResult<T1, T2, InnerAssociationReleaseManagementConfigurationFactory, T3> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkAccess(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAssociationReleaseManagementConfigurationFactory, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAssociationReleaseManagementConfigurationFactory> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkAccess(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAssociationReleaseManagementConfigurationFactory, T1, T2, T3, T4, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1, T2, T3, T4>(this CombinedResult<InnerAssociationReleaseManagementConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkAccess(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAssociationReleaseManagementConfigurationFactory, T2, T3, T4, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1, T2, T3, T4>(this CombinedResult<T1, InnerAssociationReleaseManagementConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkAccess(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAssociationReleaseManagementConfigurationFactory, T3, T4, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAssociationReleaseManagementConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkAccess(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAssociationReleaseManagementConfigurationFactory, T4, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAssociationReleaseManagementConfigurationFactory, T4> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkAccess(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAssociationReleaseManagementConfigurationFactory, InnerAssociationNetworkAccessConfigurationFactory> WithNetworkAccess<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAssociationReleaseManagementConfigurationFactory> combinedResult, Action<Humidifier.DevOpsAgent.AssociationTypes.NetworkAccessConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkAccess(combinedResult.T5, subFactoryAction).T2);
}
