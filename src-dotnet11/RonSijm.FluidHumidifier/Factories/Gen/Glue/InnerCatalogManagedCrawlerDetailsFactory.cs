// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Glue;

public class InnerCatalogManagedCrawlerDetailsFactory(Action<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails> factoryAction = null) : SubResourceFactory<Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails>
{

    internal InnerCatalogErrorDetailFactory ErrorFactory { get; set; }

    protected override Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails Create()
    {
        var managedCrawlerDetailsResult = CreateManagedCrawlerDetails();
        factoryAction?.Invoke(managedCrawlerDetailsResult);

        return managedCrawlerDetailsResult;
    }

    private Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails CreateManagedCrawlerDetails()
    {
        var managedCrawlerDetailsResult = new Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails();

        return managedCrawlerDetailsResult;
    }
    public override void CreateChildren(Humidifier.Glue.CatalogTypes.ManagedCrawlerDetails result)
    {
        base.CreateChildren(result);

        result.Error ??= ErrorFactory?.Build();
    }

} // End Of Class

public static class InnerCatalogManagedCrawlerDetailsFactoryExtensions
{
    public static CombinedResult<InnerCatalogManagedCrawlerDetailsFactory, InnerCatalogErrorDetailFactory> WithError(this InnerCatalogManagedCrawlerDetailsFactory parentFactory, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null)
    {
        parentFactory.ErrorFactory = new InnerCatalogErrorDetailFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ErrorFactory);
    }

    public static CombinedResult<InnerCatalogManagedCrawlerDetailsFactory, T1, InnerCatalogErrorDetailFactory> WithError<T1>(this CombinedResult<InnerCatalogManagedCrawlerDetailsFactory, T1> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, WithError(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogManagedCrawlerDetailsFactory, InnerCatalogErrorDetailFactory> WithError<T1>(this CombinedResult<T1, InnerCatalogManagedCrawlerDetailsFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, WithError(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogManagedCrawlerDetailsFactory, T1, T2, InnerCatalogErrorDetailFactory> WithError<T1, T2>(this CombinedResult<InnerCatalogManagedCrawlerDetailsFactory, T1, T2> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithError(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogManagedCrawlerDetailsFactory, T2, InnerCatalogErrorDetailFactory> WithError<T1, T2>(this CombinedResult<T1, InnerCatalogManagedCrawlerDetailsFactory, T2> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithError(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogManagedCrawlerDetailsFactory, InnerCatalogErrorDetailFactory> WithError<T1, T2>(this CombinedResult<T1, T2, InnerCatalogManagedCrawlerDetailsFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithError(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogManagedCrawlerDetailsFactory, T1, T2, T3, InnerCatalogErrorDetailFactory> WithError<T1, T2, T3>(this CombinedResult<InnerCatalogManagedCrawlerDetailsFactory, T1, T2, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithError(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogManagedCrawlerDetailsFactory, T2, T3, InnerCatalogErrorDetailFactory> WithError<T1, T2, T3>(this CombinedResult<T1, InnerCatalogManagedCrawlerDetailsFactory, T2, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithError(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogManagedCrawlerDetailsFactory, T3, InnerCatalogErrorDetailFactory> WithError<T1, T2, T3>(this CombinedResult<T1, T2, InnerCatalogManagedCrawlerDetailsFactory, T3> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithError(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCatalogManagedCrawlerDetailsFactory, InnerCatalogErrorDetailFactory> WithError<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCatalogManagedCrawlerDetailsFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithError(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCatalogManagedCrawlerDetailsFactory, T1, T2, T3, T4, InnerCatalogErrorDetailFactory> WithError<T1, T2, T3, T4>(this CombinedResult<InnerCatalogManagedCrawlerDetailsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithError(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCatalogManagedCrawlerDetailsFactory, T2, T3, T4, InnerCatalogErrorDetailFactory> WithError<T1, T2, T3, T4>(this CombinedResult<T1, InnerCatalogManagedCrawlerDetailsFactory, T2, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithError(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCatalogManagedCrawlerDetailsFactory, T3, T4, InnerCatalogErrorDetailFactory> WithError<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCatalogManagedCrawlerDetailsFactory, T3, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithError(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCatalogManagedCrawlerDetailsFactory, T4, InnerCatalogErrorDetailFactory> WithError<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCatalogManagedCrawlerDetailsFactory, T4> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithError(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCatalogManagedCrawlerDetailsFactory, InnerCatalogErrorDetailFactory> WithError<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCatalogManagedCrawlerDetailsFactory> combinedResult, Action<Humidifier.Glue.CatalogTypes.ErrorDetail> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithError(combinedResult.T5, subFactoryAction).T2);
}
