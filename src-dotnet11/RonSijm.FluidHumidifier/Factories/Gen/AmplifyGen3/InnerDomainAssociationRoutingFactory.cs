// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerDomainAssociationRoutingFactory(Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing>
{

    internal InnerDomainAssociationAliasRoutingFactory AliasFactory { get; set; }

    internal InnerDomainAssociationRedirectRoutingFactory RedirectFactory { get; set; }

    protected override Humidifier.AmplifyGen3.DomainAssociationTypes.Routing Create()
    {
        var routingResult = CreateRouting();
        factoryAction?.Invoke(routingResult);

        return routingResult;
    }

    private Humidifier.AmplifyGen3.DomainAssociationTypes.Routing CreateRouting()
    {
        var routingResult = new Humidifier.AmplifyGen3.DomainAssociationTypes.Routing();

        return routingResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.DomainAssociationTypes.Routing result)
    {
        base.CreateChildren(result);

        result.Alias ??= AliasFactory?.Build();
        result.Redirect ??= RedirectFactory?.Build();
    }

} // End Of Class

public static class InnerDomainAssociationRoutingFactoryExtensions
{
    public static CombinedResult<InnerDomainAssociationRoutingFactory, InnerDomainAssociationAliasRoutingFactory> WithAlias(this InnerDomainAssociationRoutingFactory parentFactory, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null)
    {
        parentFactory.AliasFactory = new InnerDomainAssociationAliasRoutingFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AliasFactory);
    }

    public static CombinedResult<InnerDomainAssociationRoutingFactory, InnerDomainAssociationRedirectRoutingFactory> WithRedirect(this InnerDomainAssociationRoutingFactory parentFactory, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null)
    {
        parentFactory.RedirectFactory = new InnerDomainAssociationRedirectRoutingFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.RedirectFactory);
    }

    public static CombinedResult<InnerDomainAssociationRoutingFactory, T1, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1>(this CombinedResult<InnerDomainAssociationRoutingFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, WithAlias(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDomainAssociationRoutingFactory, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1>(this CombinedResult<T1, InnerDomainAssociationRoutingFactory> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, WithAlias(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerDomainAssociationRoutingFactory, T1, T2, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1, T2>(this CombinedResult<InnerDomainAssociationRoutingFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAlias(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDomainAssociationRoutingFactory, T2, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1, T2>(this CombinedResult<T1, InnerDomainAssociationRoutingFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAlias(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDomainAssociationRoutingFactory, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1, T2>(this CombinedResult<T1, T2, InnerDomainAssociationRoutingFactory> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAlias(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerDomainAssociationRoutingFactory, T1, T2, T3, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1, T2, T3>(this CombinedResult<InnerDomainAssociationRoutingFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAlias(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDomainAssociationRoutingFactory, T2, T3, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1, T2, T3>(this CombinedResult<T1, InnerDomainAssociationRoutingFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAlias(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDomainAssociationRoutingFactory, T3, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1, T2, T3>(this CombinedResult<T1, T2, InnerDomainAssociationRoutingFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAlias(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDomainAssociationRoutingFactory, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerDomainAssociationRoutingFactory> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAlias(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerDomainAssociationRoutingFactory, T1, T2, T3, T4, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1, T2, T3, T4>(this CombinedResult<InnerDomainAssociationRoutingFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAlias(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDomainAssociationRoutingFactory, T2, T3, T4, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1, T2, T3, T4>(this CombinedResult<T1, InnerDomainAssociationRoutingFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAlias(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDomainAssociationRoutingFactory, T3, T4, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerDomainAssociationRoutingFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAlias(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDomainAssociationRoutingFactory, T4, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerDomainAssociationRoutingFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAlias(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerDomainAssociationRoutingFactory, InnerDomainAssociationAliasRoutingFactory> WithAlias<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerDomainAssociationRoutingFactory> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAlias(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerDomainAssociationRoutingFactory, T1, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1>(this CombinedResult<InnerDomainAssociationRoutingFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, WithRedirect(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDomainAssociationRoutingFactory, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1>(this CombinedResult<T1, InnerDomainAssociationRoutingFactory> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, WithRedirect(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerDomainAssociationRoutingFactory, T1, T2, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1, T2>(this CombinedResult<InnerDomainAssociationRoutingFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRedirect(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDomainAssociationRoutingFactory, T2, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1, T2>(this CombinedResult<T1, InnerDomainAssociationRoutingFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRedirect(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDomainAssociationRoutingFactory, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1, T2>(this CombinedResult<T1, T2, InnerDomainAssociationRoutingFactory> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRedirect(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerDomainAssociationRoutingFactory, T1, T2, T3, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1, T2, T3>(this CombinedResult<InnerDomainAssociationRoutingFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRedirect(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDomainAssociationRoutingFactory, T2, T3, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1, T2, T3>(this CombinedResult<T1, InnerDomainAssociationRoutingFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRedirect(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDomainAssociationRoutingFactory, T3, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1, T2, T3>(this CombinedResult<T1, T2, InnerDomainAssociationRoutingFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRedirect(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDomainAssociationRoutingFactory, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerDomainAssociationRoutingFactory> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRedirect(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerDomainAssociationRoutingFactory, T1, T2, T3, T4, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1, T2, T3, T4>(this CombinedResult<InnerDomainAssociationRoutingFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRedirect(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDomainAssociationRoutingFactory, T2, T3, T4, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1, T2, T3, T4>(this CombinedResult<T1, InnerDomainAssociationRoutingFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRedirect(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDomainAssociationRoutingFactory, T3, T4, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerDomainAssociationRoutingFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRedirect(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDomainAssociationRoutingFactory, T4, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerDomainAssociationRoutingFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRedirect(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerDomainAssociationRoutingFactory, InnerDomainAssociationRedirectRoutingFactory> WithRedirect<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerDomainAssociationRoutingFactory> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRedirect(combinedResult.T5, subFactoryAction).T2);
}
