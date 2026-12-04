// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class ProductDisplayOrderFactory(string resourceName = null, Action<Humidifier.APIPortal.ProductDisplayOrder> factoryAction = null) : ResourceFactory<Humidifier.APIPortal.ProductDisplayOrder>(resourceName)
{

    internal List<InnerProductDisplayOrderSectionFactory> ContentsFactories { get; set; } = [];

    protected override Humidifier.APIPortal.ProductDisplayOrder Create()
    {
        var productDisplayOrderResult = CreateProductDisplayOrder();
        factoryAction?.Invoke(productDisplayOrderResult);

        return productDisplayOrderResult;
    }

    private Humidifier.APIPortal.ProductDisplayOrder CreateProductDisplayOrder()
    {
        var productDisplayOrderResult = new Humidifier.APIPortal.ProductDisplayOrder
        {
            GivenName = InputResourceName,
        };

        return productDisplayOrderResult;
    }
    public override void CreateChildren(Humidifier.APIPortal.ProductDisplayOrder result)
    {
        base.CreateChildren(result);

        result.Contents = ContentsFactories.Any() ? ContentsFactories.Select(x => x.Build()).ToList() : null;
    }

} // End Of Class

public static class ProductDisplayOrderFactoryExtensions
{
    public static CombinedResult<ProductDisplayOrderFactory, InnerProductDisplayOrderSectionFactory> WithContents(this ProductDisplayOrderFactory parentFactory, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null)
    {
        var factory = new InnerProductDisplayOrderSectionFactory(subFactoryAction);
        parentFactory.ContentsFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<ProductDisplayOrderFactory, T1, InnerProductDisplayOrderSectionFactory> WithContents<T1>(this CombinedResult<ProductDisplayOrderFactory, T1> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, WithContents(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductDisplayOrderFactory, InnerProductDisplayOrderSectionFactory> WithContents<T1>(this CombinedResult<T1, ProductDisplayOrderFactory> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, WithContents(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ProductDisplayOrderFactory, T1, T2, InnerProductDisplayOrderSectionFactory> WithContents<T1, T2>(this CombinedResult<ProductDisplayOrderFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithContents(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductDisplayOrderFactory, T2, InnerProductDisplayOrderSectionFactory> WithContents<T1, T2>(this CombinedResult<T1, ProductDisplayOrderFactory, T2> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithContents(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProductDisplayOrderFactory, InnerProductDisplayOrderSectionFactory> WithContents<T1, T2>(this CombinedResult<T1, T2, ProductDisplayOrderFactory> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithContents(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ProductDisplayOrderFactory, T1, T2, T3, InnerProductDisplayOrderSectionFactory> WithContents<T1, T2, T3>(this CombinedResult<ProductDisplayOrderFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithContents(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductDisplayOrderFactory, T2, T3, InnerProductDisplayOrderSectionFactory> WithContents<T1, T2, T3>(this CombinedResult<T1, ProductDisplayOrderFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithContents(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProductDisplayOrderFactory, T3, InnerProductDisplayOrderSectionFactory> WithContents<T1, T2, T3>(this CombinedResult<T1, T2, ProductDisplayOrderFactory, T3> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithContents(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProductDisplayOrderFactory, InnerProductDisplayOrderSectionFactory> WithContents<T1, T2, T3>(this CombinedResult<T1, T2, T3, ProductDisplayOrderFactory> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithContents(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ProductDisplayOrderFactory, T1, T2, T3, T4, InnerProductDisplayOrderSectionFactory> WithContents<T1, T2, T3, T4>(this CombinedResult<ProductDisplayOrderFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithContents(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductDisplayOrderFactory, T2, T3, T4, InnerProductDisplayOrderSectionFactory> WithContents<T1, T2, T3, T4>(this CombinedResult<T1, ProductDisplayOrderFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithContents(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProductDisplayOrderFactory, T3, T4, InnerProductDisplayOrderSectionFactory> WithContents<T1, T2, T3, T4>(this CombinedResult<T1, T2, ProductDisplayOrderFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithContents(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProductDisplayOrderFactory, T4, InnerProductDisplayOrderSectionFactory> WithContents<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ProductDisplayOrderFactory, T4> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithContents(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ProductDisplayOrderFactory, InnerProductDisplayOrderSectionFactory> WithContents<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ProductDisplayOrderFactory> combinedResult, Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithContents(combinedResult.T5, subFactoryAction).T2);
}
