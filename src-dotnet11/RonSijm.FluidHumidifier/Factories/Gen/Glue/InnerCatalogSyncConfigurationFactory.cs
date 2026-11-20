// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Glue;

public class InnerCatalogSyncConfigurationFactory(Action<Humidifier.Glue.CatalogTypes.SyncConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Glue.CatalogTypes.SyncConfiguration>
{

    internal InnerCatalogAssetsSyncConfigurationFactory AssetsSyncConfigurationFactory { get; set; }

    internal InnerCatalogLineageSyncConfigurationFactory LineageSyncConfigurationFactory { get; set; }

    protected override Humidifier.Glue.CatalogTypes.SyncConfiguration Create()
    {
        var syncConfigurationResult = CreateSyncConfiguration();
        factoryAction?.Invoke(syncConfigurationResult);

        return syncConfigurationResult;
    }

    private Humidifier.Glue.CatalogTypes.SyncConfiguration CreateSyncConfiguration()
    {
        var syncConfigurationResult = new Humidifier.Glue.CatalogTypes.SyncConfiguration();

        return syncConfigurationResult;
    }
    public override void CreateChildren(Humidifier.Glue.CatalogTypes.SyncConfiguration result)
    {
        base.CreateChildren(result);

        result.AssetsSyncConfiguration ??= AssetsSyncConfigurationFactory?.Build();
        result.LineageSyncConfiguration ??= LineageSyncConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerCatalogSyncConfigurationFactoryExtensions
{
    public static CombinedResult<InnerCatalogSyncConfigurationFactory, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration(this InnerCatalogSyncConfigurationFactory parentFactory, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null)
    {
        parentFactory.AssetsSyncConfigurationFactory = new InnerCatalogAssetsSyncConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AssetsSyncConfigurationFactory);
    }

    public static CombinedResult<InnerCatalogSyncConfigurationFactory, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration(this InnerCatalogSyncConfigurationFactory parentFactory, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null)
    {
        parentFactory.LineageSyncConfigurationFactory = new InnerCatalogLineageSyncConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.LineageSyncConfigurationFactory);
    }

    public static CombinedResult<InnerCatalogSyncConfigurationFactory, T1, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1>(this CombinedResult<InnerCatalogSyncConfigurationFactory, T1> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogSyncConfigurationFactory, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1>(this CombinedResult<T1, InnerCatalogSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogSyncConfigurationFactory, T1, T2, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1, T2>(this CombinedResult<InnerCatalogSyncConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogSyncConfigurationFactory, T2, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1, T2>(this CombinedResult<T1, InnerCatalogSyncConfigurationFactory, T2> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogSyncConfigurationFactory, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerCatalogSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogSyncConfigurationFactory, T1, T2, T3, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1, T2, T3>(this CombinedResult<InnerCatalogSyncConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogSyncConfigurationFactory, T2, T3, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerCatalogSyncConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogSyncConfigurationFactory, T3, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerCatalogSyncConfigurationFactory, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCatalogSyncConfigurationFactory, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCatalogSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogSyncConfigurationFactory, T1, T2, T3, T4, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerCatalogSyncConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogSyncConfigurationFactory, T2, T3, T4, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerCatalogSyncConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogSyncConfigurationFactory, T3, T4, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCatalogSyncConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCatalogSyncConfigurationFactory, T4, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCatalogSyncConfigurationFactory, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCatalogSyncConfigurationFactory, InnerCatalogAssetsSyncConfigurationFactory> WithAssetsSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCatalogSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAssetsSyncConfiguration(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogSyncConfigurationFactory, T1, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1>(this CombinedResult<InnerCatalogSyncConfigurationFactory, T1> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogSyncConfigurationFactory, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1>(this CombinedResult<T1, InnerCatalogSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogSyncConfigurationFactory, T1, T2, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1, T2>(this CombinedResult<InnerCatalogSyncConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogSyncConfigurationFactory, T2, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1, T2>(this CombinedResult<T1, InnerCatalogSyncConfigurationFactory, T2> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogSyncConfigurationFactory, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerCatalogSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogSyncConfigurationFactory, T1, T2, T3, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1, T2, T3>(this CombinedResult<InnerCatalogSyncConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogSyncConfigurationFactory, T2, T3, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerCatalogSyncConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogSyncConfigurationFactory, T3, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerCatalogSyncConfigurationFactory, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCatalogSyncConfigurationFactory, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCatalogSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogSyncConfigurationFactory, T1, T2, T3, T4, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerCatalogSyncConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogSyncConfigurationFactory, T2, T3, T4, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerCatalogSyncConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogSyncConfigurationFactory, T3, T4, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCatalogSyncConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCatalogSyncConfigurationFactory, T4, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCatalogSyncConfigurationFactory, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCatalogSyncConfigurationFactory, InnerCatalogLineageSyncConfigurationFactory> WithLineageSyncConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCatalogSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLineageSyncConfiguration(combinedResult.T5, subFactoryAction).T2);
}
