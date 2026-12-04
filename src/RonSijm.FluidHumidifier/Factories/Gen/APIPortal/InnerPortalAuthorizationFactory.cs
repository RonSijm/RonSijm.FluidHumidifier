// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerPortalAuthorizationFactory(Action<Humidifier.APIPortal.PortalTypes.Authorization> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.PortalTypes.Authorization>
{

    internal InnerPortalAuthorizationConfigFactory AuthorizationConfigFactory { get; set; }

    protected override Humidifier.APIPortal.PortalTypes.Authorization Create()
    {
        var authorizationResult = CreateAuthorization();
        factoryAction?.Invoke(authorizationResult);

        return authorizationResult;
    }

    private Humidifier.APIPortal.PortalTypes.Authorization CreateAuthorization()
    {
        var authorizationResult = new Humidifier.APIPortal.PortalTypes.Authorization();

        return authorizationResult;
    }
    public override void CreateChildren(Humidifier.APIPortal.PortalTypes.Authorization result)
    {
        base.CreateChildren(result);

        result.AuthorizationConfig ??= AuthorizationConfigFactory?.Build();
    }

} // End Of Class

public static class InnerPortalAuthorizationFactoryExtensions
{
    public static CombinedResult<InnerPortalAuthorizationFactory, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig(this InnerPortalAuthorizationFactory parentFactory, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null)
    {
        parentFactory.AuthorizationConfigFactory = new InnerPortalAuthorizationConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AuthorizationConfigFactory);
    }

    public static CombinedResult<InnerPortalAuthorizationFactory, T1, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1>(this CombinedResult<InnerPortalAuthorizationFactory, T1> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalAuthorizationFactory, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1>(this CombinedResult<T1, InnerPortalAuthorizationFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerPortalAuthorizationFactory, T1, T2, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1, T2>(this CombinedResult<InnerPortalAuthorizationFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalAuthorizationFactory, T2, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1, T2>(this CombinedResult<T1, InnerPortalAuthorizationFactory, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalAuthorizationFactory, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1, T2>(this CombinedResult<T1, T2, InnerPortalAuthorizationFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerPortalAuthorizationFactory, T1, T2, T3, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1, T2, T3>(this CombinedResult<InnerPortalAuthorizationFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalAuthorizationFactory, T2, T3, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1, T2, T3>(this CombinedResult<T1, InnerPortalAuthorizationFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalAuthorizationFactory, T3, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerPortalAuthorizationFactory, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPortalAuthorizationFactory, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerPortalAuthorizationFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerPortalAuthorizationFactory, T1, T2, T3, T4, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1, T2, T3, T4>(this CombinedResult<InnerPortalAuthorizationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalAuthorizationFactory, T2, T3, T4, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerPortalAuthorizationFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalAuthorizationFactory, T3, T4, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerPortalAuthorizationFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPortalAuthorizationFactory, T4, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerPortalAuthorizationFactory, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerPortalAuthorizationFactory, InnerPortalAuthorizationConfigFactory> WithAuthorizationConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerPortalAuthorizationFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationConfig(combinedResult.T5, subFactoryAction).T2);
}
