// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Glue;

public class InnerCatalogFederatedCatalogFactory(Action<Humidifier.Glue.CatalogTypes.FederatedCatalog> factoryAction = null) : SubResourceFactory<Humidifier.Glue.CatalogTypes.FederatedCatalog>
{

    internal InnerCatalogSyncConfigurationFactory SyncConfigurationFactory { get; set; }

    protected override Humidifier.Glue.CatalogTypes.FederatedCatalog Create()
    {
        var federatedCatalogResult = CreateFederatedCatalog();
        factoryAction?.Invoke(federatedCatalogResult);

        return federatedCatalogResult;
    }

    private Humidifier.Glue.CatalogTypes.FederatedCatalog CreateFederatedCatalog()
    {
        var federatedCatalogResult = new Humidifier.Glue.CatalogTypes.FederatedCatalog();

        return federatedCatalogResult;
    }
    public override void CreateChildren(Humidifier.Glue.CatalogTypes.FederatedCatalog result)
    {
        base.CreateChildren(result);

        result.SyncConfiguration ??= SyncConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerCatalogFederatedCatalogFactoryExtensions
{
    public static CombinedResult<InnerCatalogFederatedCatalogFactory, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration(this InnerCatalogFederatedCatalogFactory parentFactory, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null)
    {
        parentFactory.SyncConfigurationFactory = new InnerCatalogSyncConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SyncConfigurationFactory);
    }

    public static CombinedResult<InnerCatalogFederatedCatalogFactory, T1, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1>(this CombinedResult<InnerCatalogFederatedCatalogFactory, T1> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogFederatedCatalogFactory, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1>(this CombinedResult<T1, InnerCatalogFederatedCatalogFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogFederatedCatalogFactory, T1, T2, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1, T2>(this CombinedResult<InnerCatalogFederatedCatalogFactory, T1, T2> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogFederatedCatalogFactory, T2, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1, T2>(this CombinedResult<T1, InnerCatalogFederatedCatalogFactory, T2> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogFederatedCatalogFactory, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerCatalogFederatedCatalogFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogFederatedCatalogFactory, T1, T2, T3, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1, T2, T3>(this CombinedResult<InnerCatalogFederatedCatalogFactory, T1, T2, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogFederatedCatalogFactory, T2, T3, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerCatalogFederatedCatalogFactory, T2, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogFederatedCatalogFactory, T3, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerCatalogFederatedCatalogFactory, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCatalogFederatedCatalogFactory, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCatalogFederatedCatalogFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogFederatedCatalogFactory, T1, T2, T3, T4, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerCatalogFederatedCatalogFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogFederatedCatalogFactory, T2, T3, T4, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerCatalogFederatedCatalogFactory, T2, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogFederatedCatalogFactory, T3, T4, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCatalogFederatedCatalogFactory, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCatalogFederatedCatalogFactory, T4, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCatalogFederatedCatalogFactory, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCatalogFederatedCatalogFactory, InnerCatalogSyncConfigurationFactory> WithSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCatalogFederatedCatalogFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSyncConfiguration(combinedResult.T5, subFactoryAction).T2);
}
