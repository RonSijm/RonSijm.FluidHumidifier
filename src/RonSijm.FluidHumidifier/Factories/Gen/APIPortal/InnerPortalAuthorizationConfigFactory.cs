// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerPortalAuthorizationConfigFactory(Action<Humidifier.APIPortal.PortalTypes.AuthorizationConfig> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.PortalTypes.AuthorizationConfig>
{

    internal InnerPortalCognitoConfigFactory CognitoConfigFactory { get; set; }

    protected override Humidifier.APIPortal.PortalTypes.AuthorizationConfig Create()
    {
        var authorizationConfigResult = CreateAuthorizationConfig();
        factoryAction?.Invoke(authorizationConfigResult);

        return authorizationConfigResult;
    }

    private Humidifier.APIPortal.PortalTypes.AuthorizationConfig CreateAuthorizationConfig()
    {
        var authorizationConfigResult = new Humidifier.APIPortal.PortalTypes.AuthorizationConfig();

        return authorizationConfigResult;
    }
    public override void CreateChildren(Humidifier.APIPortal.PortalTypes.AuthorizationConfig result)
    {
        base.CreateChildren(result);

        result.CognitoConfig ??= CognitoConfigFactory?.Build();
    }

} // End Of Class

public static class InnerPortalAuthorizationConfigFactoryExtensions
{
    public static CombinedResult<InnerPortalAuthorizationConfigFactory, InnerPortalCognitoConfigFactory> WithCognitoConfig(this InnerPortalAuthorizationConfigFactory parentFactory, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null)
    {
        parentFactory.CognitoConfigFactory = new InnerPortalCognitoConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CognitoConfigFactory);
    }

    public static CombinedResult<InnerPortalAuthorizationConfigFactory, T1, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1>(this CombinedResult<InnerPortalAuthorizationConfigFactory, T1> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCognitoConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalAuthorizationConfigFactory, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1>(this CombinedResult<T1, InnerPortalAuthorizationConfigFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCognitoConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerPortalAuthorizationConfigFactory, T1, T2, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1, T2>(this CombinedResult<InnerPortalAuthorizationConfigFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCognitoConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalAuthorizationConfigFactory, T2, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1, T2>(this CombinedResult<T1, InnerPortalAuthorizationConfigFactory, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCognitoConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalAuthorizationConfigFactory, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1, T2>(this CombinedResult<T1, T2, InnerPortalAuthorizationConfigFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCognitoConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerPortalAuthorizationConfigFactory, T1, T2, T3, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1, T2, T3>(this CombinedResult<InnerPortalAuthorizationConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCognitoConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalAuthorizationConfigFactory, T2, T3, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1, T2, T3>(this CombinedResult<T1, InnerPortalAuthorizationConfigFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCognitoConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalAuthorizationConfigFactory, T3, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerPortalAuthorizationConfigFactory, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCognitoConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPortalAuthorizationConfigFactory, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerPortalAuthorizationConfigFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCognitoConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerPortalAuthorizationConfigFactory, T1, T2, T3, T4, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1, T2, T3, T4>(this CombinedResult<InnerPortalAuthorizationConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCognitoConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalAuthorizationConfigFactory, T2, T3, T4, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerPortalAuthorizationConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCognitoConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalAuthorizationConfigFactory, T3, T4, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerPortalAuthorizationConfigFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCognitoConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPortalAuthorizationConfigFactory, T4, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerPortalAuthorizationConfigFactory, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCognitoConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerPortalAuthorizationConfigFactory, InnerPortalCognitoConfigFactory> WithCognitoConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerPortalAuthorizationConfigFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCognitoConfig(combinedResult.T5, subFactoryAction).T2);
}
