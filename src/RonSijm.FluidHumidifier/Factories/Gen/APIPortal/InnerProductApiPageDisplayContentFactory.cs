// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerProductApiPageDisplayContentFactory(Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.ProductApiPageTypes.DisplayContent>
{

    internal InnerProductApiPageDisplayContentOverridesFactory OverridesFactory { get; set; }

    protected override Humidifier.APIPortal.ProductApiPageTypes.DisplayContent Create()
    {
        var displayContentResult = CreateDisplayContent();
        factoryAction?.Invoke(displayContentResult);

        return displayContentResult;
    }

    private Humidifier.APIPortal.ProductApiPageTypes.DisplayContent CreateDisplayContent()
    {
        var displayContentResult = new Humidifier.APIPortal.ProductApiPageTypes.DisplayContent();

        return displayContentResult;
    }
    public override void CreateChildren(Humidifier.APIPortal.ProductApiPageTypes.DisplayContent result)
    {
        base.CreateChildren(result);

        result.Overrides ??= OverridesFactory?.Build();
    }

} // End Of Class

public static class InnerProductApiPageDisplayContentFactoryExtensions
{
    public static CombinedResult<InnerProductApiPageDisplayContentFactory, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides(this InnerProductApiPageDisplayContentFactory parentFactory, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null)
    {
        parentFactory.OverridesFactory = new InnerProductApiPageDisplayContentOverridesFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.OverridesFactory);
    }

    public static CombinedResult<InnerProductApiPageDisplayContentFactory, T1, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1>(this CombinedResult<InnerProductApiPageDisplayContentFactory, T1> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, WithOverrides(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProductApiPageDisplayContentFactory, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1>(this CombinedResult<T1, InnerProductApiPageDisplayContentFactory> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, WithOverrides(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerProductApiPageDisplayContentFactory, T1, T2, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1, T2>(this CombinedResult<InnerProductApiPageDisplayContentFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOverrides(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProductApiPageDisplayContentFactory, T2, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1, T2>(this CombinedResult<T1, InnerProductApiPageDisplayContentFactory, T2> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOverrides(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProductApiPageDisplayContentFactory, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1, T2>(this CombinedResult<T1, T2, InnerProductApiPageDisplayContentFactory> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOverrides(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerProductApiPageDisplayContentFactory, T1, T2, T3, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1, T2, T3>(this CombinedResult<InnerProductApiPageDisplayContentFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOverrides(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProductApiPageDisplayContentFactory, T2, T3, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1, T2, T3>(this CombinedResult<T1, InnerProductApiPageDisplayContentFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOverrides(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProductApiPageDisplayContentFactory, T3, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1, T2, T3>(this CombinedResult<T1, T2, InnerProductApiPageDisplayContentFactory, T3> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOverrides(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProductApiPageDisplayContentFactory, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerProductApiPageDisplayContentFactory> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOverrides(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerProductApiPageDisplayContentFactory, T1, T2, T3, T4, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1, T2, T3, T4>(this CombinedResult<InnerProductApiPageDisplayContentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOverrides(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProductApiPageDisplayContentFactory, T2, T3, T4, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1, T2, T3, T4>(this CombinedResult<T1, InnerProductApiPageDisplayContentFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOverrides(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProductApiPageDisplayContentFactory, T3, T4, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerProductApiPageDisplayContentFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOverrides(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProductApiPageDisplayContentFactory, T4, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerProductApiPageDisplayContentFactory, T4> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOverrides(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerProductApiPageDisplayContentFactory, InnerProductApiPageDisplayContentOverridesFactory> WithOverrides<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerProductApiPageDisplayContentFactory> combinedResult, Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOverrides(combinedResult.T5, subFactoryAction).T2);
}
