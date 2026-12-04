// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerPortalEndpointConfigurationFactory(Action<Humidifier.APIPortal.PortalTypes.EndpointConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.PortalTypes.EndpointConfiguration>
{

    internal InnerPortalACMManagedFactory ACMManagedFactory { get; set; }

    protected override Humidifier.APIPortal.PortalTypes.EndpointConfiguration Create()
    {
        var endpointConfigurationResult = CreateEndpointConfiguration();
        factoryAction?.Invoke(endpointConfigurationResult);

        return endpointConfigurationResult;
    }

    private Humidifier.APIPortal.PortalTypes.EndpointConfiguration CreateEndpointConfiguration()
    {
        var endpointConfigurationResult = new Humidifier.APIPortal.PortalTypes.EndpointConfiguration();

        return endpointConfigurationResult;
    }
    public override void CreateChildren(Humidifier.APIPortal.PortalTypes.EndpointConfiguration result)
    {
        base.CreateChildren(result);

        result.ACMManaged ??= ACMManagedFactory?.Build();
    }

} // End Of Class

public static class InnerPortalEndpointConfigurationFactoryExtensions
{
    public static CombinedResult<InnerPortalEndpointConfigurationFactory, InnerPortalACMManagedFactory> WithACMManaged(this InnerPortalEndpointConfigurationFactory parentFactory, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null)
    {
        parentFactory.ACMManagedFactory = new InnerPortalACMManagedFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ACMManagedFactory);
    }

    public static CombinedResult<InnerPortalEndpointConfigurationFactory, T1, InnerPortalACMManagedFactory> WithACMManaged<T1>(this CombinedResult<InnerPortalEndpointConfigurationFactory, T1> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, WithACMManaged(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalEndpointConfigurationFactory, InnerPortalACMManagedFactory> WithACMManaged<T1>(this CombinedResult<T1, InnerPortalEndpointConfigurationFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, WithACMManaged(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerPortalEndpointConfigurationFactory, T1, T2, InnerPortalACMManagedFactory> WithACMManaged<T1, T2>(this CombinedResult<InnerPortalEndpointConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithACMManaged(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalEndpointConfigurationFactory, T2, InnerPortalACMManagedFactory> WithACMManaged<T1, T2>(this CombinedResult<T1, InnerPortalEndpointConfigurationFactory, T2> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithACMManaged(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalEndpointConfigurationFactory, InnerPortalACMManagedFactory> WithACMManaged<T1, T2>(this CombinedResult<T1, T2, InnerPortalEndpointConfigurationFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithACMManaged(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerPortalEndpointConfigurationFactory, T1, T2, T3, InnerPortalACMManagedFactory> WithACMManaged<T1, T2, T3>(this CombinedResult<InnerPortalEndpointConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithACMManaged(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalEndpointConfigurationFactory, T2, T3, InnerPortalACMManagedFactory> WithACMManaged<T1, T2, T3>(this CombinedResult<T1, InnerPortalEndpointConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithACMManaged(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalEndpointConfigurationFactory, T3, InnerPortalACMManagedFactory> WithACMManaged<T1, T2, T3>(this CombinedResult<T1, T2, InnerPortalEndpointConfigurationFactory, T3> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithACMManaged(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPortalEndpointConfigurationFactory, InnerPortalACMManagedFactory> WithACMManaged<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerPortalEndpointConfigurationFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithACMManaged(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerPortalEndpointConfigurationFactory, T1, T2, T3, T4, InnerPortalACMManagedFactory> WithACMManaged<T1, T2, T3, T4>(this CombinedResult<InnerPortalEndpointConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithACMManaged(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPortalEndpointConfigurationFactory, T2, T3, T4, InnerPortalACMManagedFactory> WithACMManaged<T1, T2, T3, T4>(this CombinedResult<T1, InnerPortalEndpointConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithACMManaged(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPortalEndpointConfigurationFactory, T3, T4, InnerPortalACMManagedFactory> WithACMManaged<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerPortalEndpointConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithACMManaged(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPortalEndpointConfigurationFactory, T4, InnerPortalACMManagedFactory> WithACMManaged<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerPortalEndpointConfigurationFactory, T4> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithACMManaged(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerPortalEndpointConfigurationFactory, InnerPortalACMManagedFactory> WithACMManaged<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerPortalEndpointConfigurationFactory> combinedResult, Action<Humidifier.APIPortal.PortalTypes.ACMManaged> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithACMManaged(combinedResult.T5, subFactoryAction).T2);
}
