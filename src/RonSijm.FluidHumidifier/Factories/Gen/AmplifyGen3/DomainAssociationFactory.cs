// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class DomainAssociationFactory(string resourceName = null, Action<Humidifier.AmplifyGen3.DomainAssociation> factoryAction = null) : ResourceFactory<Humidifier.AmplifyGen3.DomainAssociation>(resourceName)
{

    internal InnerDomainAssociationRoutingFactory RoutingFactory { get; set; }

    protected override Humidifier.AmplifyGen3.DomainAssociation Create()
    {
        var domainAssociationResult = CreateDomainAssociation();
        factoryAction?.Invoke(domainAssociationResult);

        return domainAssociationResult;
    }

    private Humidifier.AmplifyGen3.DomainAssociation CreateDomainAssociation()
    {
        var domainAssociationResult = new Humidifier.AmplifyGen3.DomainAssociation
        {
            GivenName = InputResourceName,
        };

        return domainAssociationResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.DomainAssociation result)
    {
        base.CreateChildren(result);

        result.Routing ??= RoutingFactory?.Build();
    }

} // End Of Class

public static class DomainAssociationFactoryExtensions
{
    public static CombinedResult<DomainAssociationFactory, InnerDomainAssociationRoutingFactory> WithRouting(this DomainAssociationFactory parentFactory, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null)
    {
        parentFactory.RoutingFactory = new InnerDomainAssociationRoutingFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.RoutingFactory);
    }

    public static CombinedResult<DomainAssociationFactory, T1, InnerDomainAssociationRoutingFactory> WithRouting<T1>(this CombinedResult<DomainAssociationFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, WithRouting(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, DomainAssociationFactory, InnerDomainAssociationRoutingFactory> WithRouting<T1>(this CombinedResult<T1, DomainAssociationFactory> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, WithRouting(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<DomainAssociationFactory, T1, T2, InnerDomainAssociationRoutingFactory> WithRouting<T1, T2>(this CombinedResult<DomainAssociationFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRouting(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, DomainAssociationFactory, T2, InnerDomainAssociationRoutingFactory> WithRouting<T1, T2>(this CombinedResult<T1, DomainAssociationFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRouting(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, DomainAssociationFactory, InnerDomainAssociationRoutingFactory> WithRouting<T1, T2>(this CombinedResult<T1, T2, DomainAssociationFactory> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRouting(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<DomainAssociationFactory, T1, T2, T3, InnerDomainAssociationRoutingFactory> WithRouting<T1, T2, T3>(this CombinedResult<DomainAssociationFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRouting(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, DomainAssociationFactory, T2, T3, InnerDomainAssociationRoutingFactory> WithRouting<T1, T2, T3>(this CombinedResult<T1, DomainAssociationFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRouting(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, DomainAssociationFactory, T3, InnerDomainAssociationRoutingFactory> WithRouting<T1, T2, T3>(this CombinedResult<T1, T2, DomainAssociationFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRouting(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, DomainAssociationFactory, InnerDomainAssociationRoutingFactory> WithRouting<T1, T2, T3>(this CombinedResult<T1, T2, T3, DomainAssociationFactory> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRouting(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<DomainAssociationFactory, T1, T2, T3, T4, InnerDomainAssociationRoutingFactory> WithRouting<T1, T2, T3, T4>(this CombinedResult<DomainAssociationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRouting(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, DomainAssociationFactory, T2, T3, T4, InnerDomainAssociationRoutingFactory> WithRouting<T1, T2, T3, T4>(this CombinedResult<T1, DomainAssociationFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRouting(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, DomainAssociationFactory, T3, T4, InnerDomainAssociationRoutingFactory> WithRouting<T1, T2, T3, T4>(this CombinedResult<T1, T2, DomainAssociationFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRouting(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, DomainAssociationFactory, T4, InnerDomainAssociationRoutingFactory> WithRouting<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, DomainAssociationFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRouting(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, DomainAssociationFactory, InnerDomainAssociationRoutingFactory> WithRouting<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, DomainAssociationFactory> combinedResult, Action<Humidifier.AmplifyGen3.DomainAssociationTypes.Routing> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRouting(combinedResult.T5, subFactoryAction).T2);
}
