// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class PortalFactory(string resourceName = null, Action<Humidifier.APIPortal.Portal> factoryAction = null) : ResourceFactory<Humidifier.APIPortal.Portal>(resourceName)
{

    internal InnerPortalAuthorizationFactory AuthorizationFactory { get; set; }

    internal InnerPortalPortalContentFactory PortalContentFactory { get; set; }

    internal InnerPortalEndpointConfigurationFactory EndpointConfigurationFactory { get; set; }

    protected override Humidifier.APIPortal.Portal Create()
    {
        var portalResult = CreatePortal();
        factoryAction?.Invoke(portalResult);

        return portalResult;
    }

    private Humidifier.APIPortal.Portal CreatePortal()
    {
        var portalResult = new Humidifier.APIPortal.Portal
        {
            GivenName = InputResourceName,
        };

        return portalResult;
    }
    public override void CreateChildren(Humidifier.APIPortal.Portal result)
    {
        base.CreateChildren(result);

        result.Authorization ??= AuthorizationFactory?.Build();
        result.PortalContent ??= PortalContentFactory?.Build();
        result.EndpointConfiguration ??= EndpointConfigurationFactory?.Build();
    }

} // End Of Class

public static class PortalFactoryExtensions
{
    public static CombinedResult<PortalFactory, InnerPortalAuthorizationFactory> WithAuthorization(this PortalFactory parentFactory, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null)
    {
        parentFactory.AuthorizationFactory = new InnerPortalAuthorizationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AuthorizationFactory);
    }

    public static CombinedResult<PortalFactory, InnerPortalPortalContentFactory> WithPortalContent(this PortalFactory parentFactory, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null)
    {
        parentFactory.PortalContentFactory = new InnerPortalPortalContentFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.PortalContentFactory);
    }

    public static CombinedResult<PortalFactory, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration(this PortalFactory parentFactory, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null)
    {
        parentFactory.EndpointConfigurationFactory = new InnerPortalEndpointConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.EndpointConfigurationFactory);
    }

    public static CombinedResult<PortalFactory, T1, InnerPortalAuthorizationFactory> WithAuthorization<T1>(this CombinedResult<PortalFactory, T1> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, WithAuthorization(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PortalFactory, InnerPortalAuthorizationFactory> WithAuthorization<T1>(this CombinedResult<T1, PortalFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, WithAuthorization(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<PortalFactory, T1, T2, InnerPortalAuthorizationFactory> WithAuthorization<T1, T2>(this CombinedResult<PortalFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthorization(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PortalFactory, T2, InnerPortalAuthorizationFactory> WithAuthorization<T1, T2>(this CombinedResult<T1, PortalFactory, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthorization(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PortalFactory, InnerPortalAuthorizationFactory> WithAuthorization<T1, T2>(this CombinedResult<T1, T2, PortalFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthorization(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<PortalFactory, T1, T2, T3, InnerPortalAuthorizationFactory> WithAuthorization<T1, T2, T3>(this CombinedResult<PortalFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorization(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PortalFactory, T2, T3, InnerPortalAuthorizationFactory> WithAuthorization<T1, T2, T3>(this CombinedResult<T1, PortalFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorization(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PortalFactory, T3, InnerPortalAuthorizationFactory> WithAuthorization<T1, T2, T3>(this CombinedResult<T1, T2, PortalFactory, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorization(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PortalFactory, InnerPortalAuthorizationFactory> WithAuthorization<T1, T2, T3>(this CombinedResult<T1, T2, T3, PortalFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorization(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<PortalFactory, T1, T2, T3, T4, InnerPortalAuthorizationFactory> WithAuthorization<T1, T2, T3, T4>(this CombinedResult<PortalFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorization(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PortalFactory, T2, T3, T4, InnerPortalAuthorizationFactory> WithAuthorization<T1, T2, T3, T4>(this CombinedResult<T1, PortalFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorization(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PortalFactory, T3, T4, InnerPortalAuthorizationFactory> WithAuthorization<T1, T2, T3, T4>(this CombinedResult<T1, T2, PortalFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorization(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PortalFactory, T4, InnerPortalAuthorizationFactory> WithAuthorization<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, PortalFactory, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorization(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, PortalFactory, InnerPortalAuthorizationFactory> WithAuthorization<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, PortalFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.Authorization> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorization(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<PortalFactory, T1, InnerPortalPortalContentFactory> WithPortalContent<T1>(this CombinedResult<PortalFactory, T1> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, WithPortalContent(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PortalFactory, InnerPortalPortalContentFactory> WithPortalContent<T1>(this CombinedResult<T1, PortalFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, WithPortalContent(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<PortalFactory, T1, T2, InnerPortalPortalContentFactory> WithPortalContent<T1, T2>(this CombinedResult<PortalFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPortalContent(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PortalFactory, T2, InnerPortalPortalContentFactory> WithPortalContent<T1, T2>(this CombinedResult<T1, PortalFactory, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPortalContent(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PortalFactory, InnerPortalPortalContentFactory> WithPortalContent<T1, T2>(this CombinedResult<T1, T2, PortalFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPortalContent(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<PortalFactory, T1, T2, T3, InnerPortalPortalContentFactory> WithPortalContent<T1, T2, T3>(this CombinedResult<PortalFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPortalContent(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PortalFactory, T2, T3, InnerPortalPortalContentFactory> WithPortalContent<T1, T2, T3>(this CombinedResult<T1, PortalFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPortalContent(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PortalFactory, T3, InnerPortalPortalContentFactory> WithPortalContent<T1, T2, T3>(this CombinedResult<T1, T2, PortalFactory, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPortalContent(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PortalFactory, InnerPortalPortalContentFactory> WithPortalContent<T1, T2, T3>(this CombinedResult<T1, T2, T3, PortalFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPortalContent(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<PortalFactory, T1, T2, T3, T4, InnerPortalPortalContentFactory> WithPortalContent<T1, T2, T3, T4>(this CombinedResult<PortalFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPortalContent(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PortalFactory, T2, T3, T4, InnerPortalPortalContentFactory> WithPortalContent<T1, T2, T3, T4>(this CombinedResult<T1, PortalFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPortalContent(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PortalFactory, T3, T4, InnerPortalPortalContentFactory> WithPortalContent<T1, T2, T3, T4>(this CombinedResult<T1, T2, PortalFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPortalContent(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PortalFactory, T4, InnerPortalPortalContentFactory> WithPortalContent<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, PortalFactory, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPortalContent(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, PortalFactory, InnerPortalPortalContentFactory> WithPortalContent<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, PortalFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.PortalContent> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPortalContent(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<PortalFactory, T1, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1>(this CombinedResult<PortalFactory, T1> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PortalFactory, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1>(this CombinedResult<T1, PortalFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<PortalFactory, T1, T2, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1, T2>(this CombinedResult<PortalFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PortalFactory, T2, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1, T2>(this CombinedResult<T1, PortalFactory, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PortalFactory, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1, T2>(this CombinedResult<T1, T2, PortalFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<PortalFactory, T1, T2, T3, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1, T2, T3>(this CombinedResult<PortalFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PortalFactory, T2, T3, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1, T2, T3>(this CombinedResult<T1, PortalFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PortalFactory, T3, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, PortalFactory, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PortalFactory, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, PortalFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<PortalFactory, T1, T2, T3, T4, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1, T2, T3, T4>(this CombinedResult<PortalFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PortalFactory, T2, T3, T4, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, PortalFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PortalFactory, T3, T4, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, PortalFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PortalFactory, T4, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, PortalFactory, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, PortalFactory, InnerPortalEndpointConfigurationFactory> WithEndpointConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, PortalFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEndpointConfiguration(combinedResult.T5, subFactoryAction).T2);
}
