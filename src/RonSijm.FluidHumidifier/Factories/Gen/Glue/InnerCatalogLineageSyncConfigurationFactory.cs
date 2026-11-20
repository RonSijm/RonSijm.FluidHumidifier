// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Glue;

public class InnerCatalogLineageSyncConfigurationFactory(Action<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Glue.CatalogTypes.LineageSyncConfiguration>
{

    internal InnerCatalogManagedCrawlerDetailsFactory ManagedCrawlerDetailsFactory { get; set; }

    protected override Humidifier.Glue.CatalogTypes.LineageSyncConfiguration Create()
    {
        var lineageSyncConfigurationResult = CreateLineageSyncConfiguration();
        factoryAction?.Invoke(lineageSyncConfigurationResult);

        return lineageSyncConfigurationResult;
    }

    private Humidifier.Glue.CatalogTypes.LineageSyncConfiguration CreateLineageSyncConfiguration()
    {
        var lineageSyncConfigurationResult = new Humidifier.Glue.CatalogTypes.LineageSyncConfiguration();

        return lineageSyncConfigurationResult;
    }
    public override void CreateChildren(Humidifier.Glue.CatalogTypes.LineageSyncConfiguration result)
    {
        base.CreateChildren(result);

        result.ManagedCrawlerDetails ??= ManagedCrawlerDetailsFactory?.Build();
    }

} // End Of Class

public static class InnerCatalogLineageSyncConfigurationFactoryExtensions
{
    public static CombinedResult<InnerCatalogLineageSyncConfigurationFactory, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails(this InnerCatalogLineageSyncConfigurationFactory parentFactory, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null)
    {
        parentFactory.ManagedCrawlerDetailsFactory = new InnerCatalogManagedCrawlerDetailsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ManagedCrawlerDetailsFactory);
    }

    public static CombinedResult<InnerCatalogLineageSyncConfigurationFactory, T1, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1>(this CombinedResult<InnerCatalogLineageSyncConfigurationFactory, T1> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogLineageSyncConfigurationFactory, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1>(this CombinedResult<T1, InnerCatalogLineageSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogLineageSyncConfigurationFactory, T1, T2, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2>(this CombinedResult<InnerCatalogLineageSyncConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogLineageSyncConfigurationFactory, T2, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2>(this CombinedResult<T1, InnerCatalogLineageSyncConfigurationFactory, T2> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogLineageSyncConfigurationFactory, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2>(this CombinedResult<T1, T2, InnerCatalogLineageSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogLineageSyncConfigurationFactory, T1, T2, T3, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3>(this CombinedResult<InnerCatalogLineageSyncConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogLineageSyncConfigurationFactory, T2, T3, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3>(this CombinedResult<T1, InnerCatalogLineageSyncConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogLineageSyncConfigurationFactory, T3, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3>(this CombinedResult<T1, T2, InnerCatalogLineageSyncConfigurationFactory, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCatalogLineageSyncConfigurationFactory, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCatalogLineageSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogLineageSyncConfigurationFactory, T1, T2, T3, T4, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3, T4>(this CombinedResult<InnerCatalogLineageSyncConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogLineageSyncConfigurationFactory, T2, T3, T4, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3, T4>(this CombinedResult<T1, InnerCatalogLineageSyncConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogLineageSyncConfigurationFactory, T3, T4, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCatalogLineageSyncConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCatalogLineageSyncConfigurationFactory, T4, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCatalogLineageSyncConfigurationFactory, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCatalogLineageSyncConfigurationFactory, InnerCatalogManagedCrawlerDetailsFactory> WithManagedCrawlerDetails<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCatalogLineageSyncConfigurationFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManagedCrawlerDetails(combinedResult.T5, subFactoryAction).T2);
}
