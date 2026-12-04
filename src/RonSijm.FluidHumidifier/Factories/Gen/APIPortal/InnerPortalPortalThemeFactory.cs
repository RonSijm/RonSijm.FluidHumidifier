// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerPortalPortalThemeFactory(Action<Humidifier.APIPortal.PortalTypes.PortalTheme> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.PortalTypes.PortalTheme>
{

    internal InnerPortalCustomColorsFactory CustomColorsFactory { get; set; }

    protected override Humidifier.APIPortal.PortalTypes.PortalTheme Create()
    {
        var portalThemeResult = CreatePortalTheme();
        factoryAction?.Invoke(portalThemeResult);

        return portalThemeResult;
    }

    private Humidifier.APIPortal.PortalTypes.PortalTheme CreatePortalTheme()
    {
        var portalThemeResult = new Humidifier.APIPortal.PortalTypes.PortalTheme();

        return portalThemeResult;
    }
    public override void CreateChildren(Humidifier.APIPortal.PortalTypes.PortalTheme result)
    {
        base.CreateChildren(result);

        result.CustomColors ??= CustomColorsFactory?.Build();
    }

} // End Of Class

public static class InnerPortalPortalThemeFactoryExtensions
{
    public static CombinedResult<InnerPortalPortalThemeFactory, InnerPortalCustomColorsFactory> WithCustomColors(this InnerPortalPortalThemeFactory parentFactory, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null)
    {
        parentFactory.CustomColorsFactory = new InnerPortalCustomColorsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CustomColorsFactory);
    }

    public static CombinedResult<InnerPortalPortalThemeFactory, T1, InnerPortalCustomColorsFactory> WithCustomColors<T1>(this CombinedResult<InnerPortalPortalThemeFactory, T1> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, WithCustomColors(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalPortalThemeFactory, InnerPortalCustomColorsFactory> WithCustomColors<T1>(this CombinedResult<T1, InnerPortalPortalThemeFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, WithCustomColors(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerPortalPortalThemeFactory, T1, T2, InnerPortalCustomColorsFactory> WithCustomColors<T1, T2>(this CombinedResult<InnerPortalPortalThemeFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomColors(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalPortalThemeFactory, T2, InnerPortalCustomColorsFactory> WithCustomColors<T1, T2>(this CombinedResult<T1, InnerPortalPortalThemeFactory, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomColors(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalPortalThemeFactory, InnerPortalCustomColorsFactory> WithCustomColors<T1, T2>(this CombinedResult<T1, T2, InnerPortalPortalThemeFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomColors(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerPortalPortalThemeFactory, T1, T2, T3, InnerPortalCustomColorsFactory> WithCustomColors<T1, T2, T3>(this CombinedResult<InnerPortalPortalThemeFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomColors(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalPortalThemeFactory, T2, T3, InnerPortalCustomColorsFactory> WithCustomColors<T1, T2, T3>(this CombinedResult<T1, InnerPortalPortalThemeFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomColors(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalPortalThemeFactory, T3, InnerPortalCustomColorsFactory> WithCustomColors<T1, T2, T3>(this CombinedResult<T1, T2, InnerPortalPortalThemeFactory, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomColors(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPortalPortalThemeFactory, InnerPortalCustomColorsFactory> WithCustomColors<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerPortalPortalThemeFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomColors(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerPortalPortalThemeFactory, T1, T2, T3, T4, InnerPortalCustomColorsFactory> WithCustomColors<T1, T2, T3, T4>(this CombinedResult<InnerPortalPortalThemeFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomColors(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalPortalThemeFactory, T2, T3, T4, InnerPortalCustomColorsFactory> WithCustomColors<T1, T2, T3, T4>(this CombinedResult<T1, InnerPortalPortalThemeFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomColors(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalPortalThemeFactory, T3, T4, InnerPortalCustomColorsFactory> WithCustomColors<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerPortalPortalThemeFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomColors(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPortalPortalThemeFactory, T4, InnerPortalCustomColorsFactory> WithCustomColors<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerPortalPortalThemeFactory, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomColors(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerPortalPortalThemeFactory, InnerPortalCustomColorsFactory> WithCustomColors<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerPortalPortalThemeFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CustomColors> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomColors(combinedResult.T5, subFactoryAction).T2);
}
