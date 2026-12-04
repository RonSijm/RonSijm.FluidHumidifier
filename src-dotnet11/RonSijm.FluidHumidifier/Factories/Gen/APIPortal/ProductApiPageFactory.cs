// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class ProductApiPageFactory(string resourceName = null, Action<Humidifier.APIPortal.ProductApiPage> factoryAction = null) : ResourceFactory<Humidifier.APIPortal.ProductApiPage>(resourceName)
{

    internal InnerProductApiPageDisplayContentFactory DisplayContentFactory { get; set; }

    protected override Humidifier.APIPortal.ProductApiPage Create()
    {
        var productApiPageResult = CreateProductApiPage();
        factoryAction?.Invoke(productApiPageResult);

        return productApiPageResult;
    }

    private Humidifier.APIPortal.ProductApiPage CreateProductApiPage()
    {
        var productApiPageResult = new Humidifier.APIPortal.ProductApiPage
        {
            GivenName = InputResourceName,
        };

        return productApiPageResult;
    }
    public override void CreateChildren(Humidifier.APIPortal.ProductApiPage result)
    {
        base.CreateChildren(result);

        result.DisplayContent ??= DisplayContentFactory?.Build();
    }

} // End Of Class

public static class ProductApiPageFactoryExtensions
{
    public static CombinedResult<ProductApiPageFactory, InnerProductApiPageDisplayContentFactory> WithDisplayContent(this ProductApiPageFactory parentFactory, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null)
    {
        parentFactory.DisplayContentFactory = new InnerProductApiPageDisplayContentFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.DisplayContentFactory);
    }

    public static CombinedResult<ProductApiPageFactory, T1, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1>(this CombinedResult<ProductApiPageFactory, T1> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, WithDisplayContent(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductApiPageFactory, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1>(this CombinedResult<T1, ProductApiPageFactory> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, WithDisplayContent(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ProductApiPageFactory, T1, T2, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1, T2>(this CombinedResult<ProductApiPageFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductApiPageFactory, T2, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1, T2>(this CombinedResult<T1, ProductApiPageFactory, T2> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProductApiPageFactory, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1, T2>(this CombinedResult<T1, T2, ProductApiPageFactory> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ProductApiPageFactory, T1, T2, T3, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1, T2, T3>(this CombinedResult<ProductApiPageFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductApiPageFactory, T2, T3, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1, T2, T3>(this CombinedResult<T1, ProductApiPageFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProductApiPageFactory, T3, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1, T2, T3>(this CombinedResult<T1, T2, ProductApiPageFactory, T3> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProductApiPageFactory, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1, T2, T3>(this CombinedResult<T1, T2, T3, ProductApiPageFactory> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ProductApiPageFactory, T1, T2, T3, T4, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1, T2, T3, T4>(this CombinedResult<ProductApiPageFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductApiPageFactory, T2, T3, T4, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1, T2, T3, T4>(this CombinedResult<T1, ProductApiPageFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProductApiPageFactory, T3, T4, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1, T2, T3, T4>(this CombinedResult<T1, T2, ProductApiPageFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProductApiPageFactory, T4, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ProductApiPageFactory, T4> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ProductApiPageFactory, InnerProductApiPageDisplayContentFactory> WithDisplayContent<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ProductApiPageFactory> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T5, subFactoryAction).T2);
}
