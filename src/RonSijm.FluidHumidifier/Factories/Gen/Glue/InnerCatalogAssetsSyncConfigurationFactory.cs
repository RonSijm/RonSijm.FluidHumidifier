// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Glue;

public class InnerCatalogAssetsSyncConfigurationFactory(Action<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration>
{

    internal InnerCatalogManagedCrawlerDetailsFactory ManagedCrawlerDetailsFactory { get; set; }

    protected override Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration Create()
    {
        var assetsSyncConfigurationResult = CreateAssetsSyncConfiguration();
        factoryAction?.Invoke(assetsSyncConfigurationResult);

        return assetsSyncConfigurationResult;
    }

    private Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration CreateAssetsSyncConfiguration()
    {
        var assetsSyncConfigurationResult = new Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration();

        return assetsSyncConfigurationResult;
    }
    public override void CreateChildren(Humidifier.Glue.CatalogTypes.AssetsSyncConfiguration result)
    {
        base.CreateChildren(result);

        result.ManagedCrawlerDetails ??= ManagedCrawlerDetailsFactory?.Build();
    }

} // End Of Class

public static class InnerCatalogAssetsSyncConfigurationFactoryExtensions
{
    public static CombinedResult<InnerCatalogAssetsSyncConfigurationFactory, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails(this InnerCatalogAssetsSyncConfigurationFactory parentFactory, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null)
    {
        parentFactory.ManagedCrawlerDetailsFactory = new InnerCatalogManagedCrawlerDetailsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ManagedCrawlerDetailsFactory);
    }

    public static CombinedResult<InnerCatalogAssetsSyncConfigurationFactory, T1, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1>(this CombinedResult<InnerCatalogAssetsSyncConfigurationFactory, T1> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogAssetsSyncConfigurationFactory, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1>(this CombinedResult<T1, InnerCatalogAssetsSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogAssetsSyncConfigurationFactory, T1, T2, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2>(this CombinedResult<InnerCatalogAssetsSyncConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogAssetsSyncConfigurationFactory, T2, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2>(this CombinedResult<T1, InnerCatalogAssetsSyncConfigurationFactory, T2> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogAssetsSyncConfigurationFactory, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2>(this CombinedResult<T1, T2, InnerCatalogAssetsSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogAssetsSyncConfigurationFactory, T1, T2, T3, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3>(this CombinedResult<InnerCatalogAssetsSyncConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogAssetsSyncConfigurationFactory, T2, T3, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3>(this CombinedResult<T1, InnerCatalogAssetsSyncConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogAssetsSyncConfigurationFactory, T3, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3>(this CombinedResult<T1, T2, InnerCatalogAssetsSyncConfigurationFactory, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCatalogAssetsSyncConfigurationFactory, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCatalogAssetsSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogAssetsSyncConfigurationFactory, T1, T2, T3, T4, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3, T4>(this CombinedResult<InnerCatalogAssetsSyncConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogAssetsSyncConfigurationFactory, T2, T3, T4, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3, T4>(this CombinedResult<T1, InnerCatalogAssetsSyncConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogAssetsSyncConfigurationFactory, T3, T4, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCatalogAssetsSyncConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCatalogAssetsSyncConfigurationFactory, T4, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCatalogAssetsSyncConfigurationFactory, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCatalogAssetsSyncConfigurationFactory, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCatalogAssetsSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T5, subFactoryAction).T2);
}
