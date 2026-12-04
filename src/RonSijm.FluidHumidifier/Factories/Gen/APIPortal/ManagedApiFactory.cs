// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class ManagedApiFactory(string resourceName = null, Action<Humidifier.APIPortal.ManagedApi> factoryAction = null) : ResourceFactory<Humidifier.APIPortal.ManagedApi>(resourceName)
{

    internal InnerManagedApiApiSignatureFactory ApiSignatureFactory { get; set; }

    protected override Humidifier.APIPortal.ManagedApi Create()
    {
        var managedApiResult = CreateManagedApi();
        factoryAction?.Invoke(managedApiResult);

        return managedApiResult;
    }

    private Humidifier.APIPortal.ManagedApi CreateManagedApi()
    {
        var managedApiResult = new Humidifier.APIPortal.ManagedApi
        {
            GivenName = InputResourceName,
        };

        return managedApiResult;
    }
    public override void CreateChildren(Humidifier.APIPortal.ManagedApi result)
    {
        base.CreateChildren(result);

        result.ApiSignature ??= ApiSignatureFactory?.Build();
    }

} // End Of Class

public static class ManagedApiFactoryExtensions
{
    public static CombinedResult<ManagedApiFactory, InnerManagedApiApiSignatureFactory> WithApiSignature(this ManagedApiFactory parentFactory, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null)
    {
        parentFactory.ApiSignatureFactory = new InnerManagedApiApiSignatureFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ApiSignatureFactory);
    }

    public static CombinedResult<ManagedApiFactory, T1, InnerManagedApiApiSignatureFactory> WithApiSignature<T1>(this CombinedResult<ManagedApiFactory, T1> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, WithApiSignature(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ManagedApiFactory, InnerManagedApiApiSignatureFactory> WithApiSignature<T1>(this CombinedResult<T1, ManagedApiFactory> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, WithApiSignature(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ManagedApiFactory, T1, T2, InnerManagedApiApiSignatureFactory> WithApiSignature<T1, T2>(this CombinedResult<ManagedApiFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithApiSignature(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ManagedApiFactory, T2, InnerManagedApiApiSignatureFactory> WithApiSignature<T1, T2>(this CombinedResult<T1, ManagedApiFactory, T2> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithApiSignature(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ManagedApiFactory, InnerManagedApiApiSignatureFactory> WithApiSignature<T1, T2>(this CombinedResult<T1, T2, ManagedApiFactory> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithApiSignature(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ManagedApiFactory, T1, T2, T3, InnerManagedApiApiSignatureFactory> WithApiSignature<T1, T2, T3>(this CombinedResult<ManagedApiFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiSignature(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ManagedApiFactory, T2, T3, InnerManagedApiApiSignatureFactory> WithApiSignature<T1, T2, T3>(this CombinedResult<T1, ManagedApiFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiSignature(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ManagedApiFactory, T3, InnerManagedApiApiSignatureFactory> WithApiSignature<T1, T2, T3>(this CombinedResult<T1, T2, ManagedApiFactory, T3> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiSignature(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ManagedApiFactory, InnerManagedApiApiSignatureFactory> WithApiSignature<T1, T2, T3>(this CombinedResult<T1, T2, T3, ManagedApiFactory> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiSignature(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ManagedApiFactory, T1, T2, T3, T4, InnerManagedApiApiSignatureFactory> WithApiSignature<T1, T2, T3, T4>(this CombinedResult<ManagedApiFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiSignature(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ManagedApiFactory, T2, T3, T4, InnerManagedApiApiSignatureFactory> WithApiSignature<T1, T2, T3, T4>(this CombinedResult<T1, ManagedApiFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiSignature(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ManagedApiFactory, T3, T4, InnerManagedApiApiSignatureFactory> WithApiSignature<T1, T2, T3, T4>(this CombinedResult<T1, T2, ManagedApiFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiSignature(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ManagedApiFactory, T4, InnerManagedApiApiSignatureFactory> WithApiSignature<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ManagedApiFactory, T4> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiSignature(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ManagedApiFactory, InnerManagedApiApiSignatureFactory> WithApiSignature<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ManagedApiFactory> combinedResult, Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiSignature(combinedResult.T5, subFactoryAction).T2);
}
