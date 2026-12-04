// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerPortalPortalContentFactory(Action<Humidifier.APIPortal.PortalTypes.PortalContent> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.PortalTypes.PortalContent>
{

    internal InnerPortalPortalThemeFactory ThemeFactory { get; set; }

    protected override Humidifier.APIPortal.PortalTypes.PortalContent Create()
    {
        var portalContentResult = CreatePortalContent();
        factoryAction?.Invoke(portalContentResult);

        return portalContentResult;
    }

    private Humidifier.APIPortal.PortalTypes.PortalContent CreatePortalContent()
    {
        var portalContentResult = new Humidifier.APIPortal.PortalTypes.PortalContent();

        return portalContentResult;
    }
    public override void CreateChildren(Humidifier.APIPortal.PortalTypes.PortalContent result)
    {
        base.CreateChildren(result);

        result.Theme ??= ThemeFactory?.Build();
    }

} // End Of Class

public static class InnerPortalPortalContentFactoryExtensions
{
    public static CombinedResult<InnerPortalPortalContentFactory, InnerPortalPortalThemeFactory> WithTheme(this InnerPortalPortalContentFactory parentFactory, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null)
    {
        parentFactory.ThemeFactory = new InnerPortalPortalThemeFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ThemeFactory);
    }

    public static CombinedResult<InnerPortalPortalContentFactory, T1, InnerPortalPortalThemeFactory> WithTheme<T1>(this CombinedResult<InnerPortalPortalContentFactory, T1> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, WithTheme(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalPortalContentFactory, InnerPortalPortalThemeFactory> WithTheme<T1>(this CombinedResult<T1, InnerPortalPortalContentFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, WithTheme(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerPortalPortalContentFactory, T1, T2, InnerPortalPortalThemeFactory> WithTheme<T1, T2>(this CombinedResult<InnerPortalPortalContentFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTheme(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalPortalContentFactory, T2, InnerPortalPortalThemeFactory> WithTheme<T1, T2>(this CombinedResult<T1, InnerPortalPortalContentFactory, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTheme(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalPortalContentFactory, InnerPortalPortalThemeFactory> WithTheme<T1, T2>(this CombinedResult<T1, T2, InnerPortalPortalContentFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTheme(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerPortalPortalContentFactory, T1, T2, T3, InnerPortalPortalThemeFactory> WithTheme<T1, T2, T3>(this CombinedResult<InnerPortalPortalContentFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTheme(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalPortalContentFactory, T2, T3, InnerPortalPortalThemeFactory> WithTheme<T1, T2, T3>(this CombinedResult<T1, InnerPortalPortalContentFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTheme(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalPortalContentFactory, T3, InnerPortalPortalThemeFactory> WithTheme<T1, T2, T3>(this CombinedResult<T1, T2, InnerPortalPortalContentFactory, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTheme(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPortalPortalContentFactory, InnerPortalPortalThemeFactory> WithTheme<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerPortalPortalContentFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTheme(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerPortalPortalContentFactory, T1, T2, T3, T4, InnerPortalPortalThemeFactory> WithTheme<T1, T2, T3, T4>(this CombinedResult<InnerPortalPortalContentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTheme(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalPortalContentFactory, T2, T3, T4, InnerPortalPortalThemeFactory> WithTheme<T1, T2, T3, T4>(this CombinedResult<T1, InnerPortalPortalContentFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTheme(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalPortalContentFactory, T3, T4, InnerPortalPortalThemeFactory> WithTheme<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerPortalPortalContentFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTheme(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPortalPortalContentFactory, T4, InnerPortalPortalThemeFactory> WithTheme<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerPortalPortalContentFactory, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTheme(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerPortalPortalContentFactory, InnerPortalPortalThemeFactory> WithTheme<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerPortalPortalContentFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalTheme> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTheme(combinedResult.T5, subFactoryAction).T2);
}
