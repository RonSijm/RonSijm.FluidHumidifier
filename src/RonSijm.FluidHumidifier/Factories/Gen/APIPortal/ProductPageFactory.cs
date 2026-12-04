// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class ProductPageFactory(string resourceName = null, Action<Humidifier.APIPortal.ProductPage> factoryAction = null) : ResourceFactory<Humidifier.APIPortal.ProductPage>(resourceName)
{

    internal InnerProductPageDisplayContentFactory DisplayContentFactory { get; set; }

    protected override Humidifier.APIPortal.ProductPage Create()
    {
        var productPageResult = CreateProductPage();
        factoryAction?.Invoke(productPageResult);

        return productPageResult;
    }

    private Humidifier.APIPortal.ProductPage CreateProductPage()
    {
        var productPageResult = new Humidifier.APIPortal.ProductPage
        {
            GivenName = InputResourceName,
        };

        return productPageResult;
    }
    public override void CreateChildren(Humidifier.APIPortal.ProductPage result)
    {
        base.CreateChildren(result);

        result.DisplayContent ??= DisplayContentFactory?.Build();
    }

} // End Of Class

public static class ProductPageFactoryExtensions
{
    public static CombinedResult<ProductPageFactory, InnerProductPageDisplayContentFactory> WithDisplayContent(this ProductPageFactory parentFactory, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null)
    {
        parentFactory.DisplayContentFactory = new InnerProductPageDisplayContentFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.DisplayContentFactory);
    }

    public static CombinedResult<ProductPageFactory, T1, InnerProductPageDisplayContentFactory> WithDisplayContent<T1>(this CombinedResult<ProductPageFactory, T1> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, WithDisplayContent(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductPageFactory, InnerProductPageDisplayContentFactory> WithDisplayContent<T1>(this CombinedResult<T1, ProductPageFactory> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, WithDisplayContent(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ProductPageFactory, T1, T2, InnerProductPageDisplayContentFactory> WithDisplayContent<T1, T2>(this CombinedResult<ProductPageFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductPageFactory, T2, InnerProductPageDisplayContentFactory> WithDisplayContent<T1, T2>(this CombinedResult<T1, ProductPageFactory, T2> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProductPageFactory, InnerProductPageDisplayContentFactory> WithDisplayContent<T1, T2>(this CombinedResult<T1, T2, ProductPageFactory> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ProductPageFactory, T1, T2, T3, InnerProductPageDisplayContentFactory> WithDisplayContent<T1, T2, T3>(this CombinedResult<ProductPageFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductPageFactory, T2, T3, InnerProductPageDisplayContentFactory> WithDisplayContent<T1, T2, T3>(this CombinedResult<T1, ProductPageFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProductPageFactory, T3, InnerProductPageDisplayContentFactory> WithDisplayContent<T1, T2, T3>(this CombinedResult<T1, T2, ProductPageFactory, T3> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProductPageFactory, InnerProductPageDisplayContentFactory> WithDisplayContent<T1, T2, T3>(this CombinedResult<T1, T2, T3, ProductPageFactory> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ProductPageFactory, T1, T2, T3, T4, InnerProductPageDisplayContentFactory> WithDisplayContent<T1, T2, T3, T4>(this CombinedResult<ProductPageFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductPageFactory, T2, T3, T4, InnerProductPageDisplayContentFactory> WithDisplayContent<T1, T2, T3, T4>(this CombinedResult<T1, ProductPageFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProductPageFactory, T3, T4, InnerProductPageDisplayContentFactory> WithDisplayContent<T1, T2, T3, T4>(this CombinedResult<T1, T2, ProductPageFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProductPageFactory, T4, InnerProductPageDisplayContentFactory> WithDisplayContent<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ProductPageFactory, T4> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ProductPageFactory, InnerProductPageDisplayContentFactory> WithDisplayContent<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ProductPageFactory> combinedResult, Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDisplayContent(combinedResult.T5, subFactoryAction).T2);
}
