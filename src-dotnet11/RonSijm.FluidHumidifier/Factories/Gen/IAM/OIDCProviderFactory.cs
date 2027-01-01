// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.IAM;

public class OIDCProviderFactory(string resourceName = null, Action<Humidifier.IAM.OIDCProvider> factoryAction = null) : ResourceFactory<Humidifier.IAM.OIDCProvider>(resourceName)
{

    internal InnerOIDCProviderContextProviderFactory ContextProviderFactory { get; set; }

    protected override Humidifier.IAM.OIDCProvider Create()
    {
        var oIDCProviderResult = CreateOIDCProvider();
        factoryAction?.Invoke(oIDCProviderResult);

        return oIDCProviderResult;
    }

    private Humidifier.IAM.OIDCProvider CreateOIDCProvider()
    {
        var oIDCProviderResult = new Humidifier.IAM.OIDCProvider
        {
            GivenName = InputResourceName,
        };

        return oIDCProviderResult;
    }
    public override void CreateChildren(Humidifier.IAM.OIDCProvider result)
    {
        base.CreateChildren(result);

        result.ContextProvider ??= ContextProviderFactory?.Build();
    }

} // End Of Class

public static class OIDCProviderFactoryExtensions
{
    public static CombinedResult<OIDCProviderFactory, InnerOIDCProviderContextProviderFactory> WithContextProvider(this OIDCProviderFactory parentFactory, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null)
    {
        parentFactory.ContextProviderFactory = new InnerOIDCProviderContextProviderFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ContextProviderFactory);
    }

    public static CombinedResult<OIDCProviderFactory, T1, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1>(this CombinedResult<OIDCProviderFactory, T1> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, WithContextProvider(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, OIDCProviderFactory, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1>(this CombinedResult<T1, OIDCProviderFactory> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, WithContextProvider(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<OIDCProviderFactory, T1, T2, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1, T2>(this CombinedResult<OIDCProviderFactory, T1, T2> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithContextProvider(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, OIDCProviderFactory, T2, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1, T2>(this CombinedResult<T1, OIDCProviderFactory, T2> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithContextProvider(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, OIDCProviderFactory, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1, T2>(this CombinedResult<T1, T2, OIDCProviderFactory> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithContextProvider(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<OIDCProviderFactory, T1, T2, T3, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1, T2, T3>(this CombinedResult<OIDCProviderFactory, T1, T2, T3> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithContextProvider(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, OIDCProviderFactory, T2, T3, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1, T2, T3>(this CombinedResult<T1, OIDCProviderFactory, T2, T3> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithContextProvider(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, OIDCProviderFactory, T3, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1, T2, T3>(this CombinedResult<T1, T2, OIDCProviderFactory, T3> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithContextProvider(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, OIDCProviderFactory, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1, T2, T3>(this CombinedResult<T1, T2, T3, OIDCProviderFactory> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithContextProvider(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<OIDCProviderFactory, T1, T2, T3, T4, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1, T2, T3, T4>(this CombinedResult<OIDCProviderFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithContextProvider(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, OIDCProviderFactory, T2, T3, T4, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1, T2, T3, T4>(this CombinedResult<T1, OIDCProviderFactory, T2, T3, T4> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithContextProvider(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, OIDCProviderFactory, T3, T4, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1, T2, T3, T4>(this CombinedResult<T1, T2, OIDCProviderFactory, T3, T4> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithContextProvider(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, OIDCProviderFactory, T4, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, OIDCProviderFactory, T4> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithContextProvider(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, OIDCProviderFactory, InnerOIDCProviderContextProviderFactory> WithContextProvider<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, OIDCProviderFactory> combinedResult, Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithContextProvider(combinedResult.T5, subFactoryAction).T2);
}
