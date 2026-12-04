// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderOAuthDiscoveryFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery>
{

    internal InnerCredentialProviderAuthorizationServerMetadataFactory AuthorizationServerMetadataFactory { get; set; }

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery Create()
    {
        var oAuthDiscoveryResult = CreateOAuthDiscovery();
        factoryAction?.Invoke(oAuthDiscoveryResult);

        return oAuthDiscoveryResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery CreateOAuthDiscovery()
    {
        var oAuthDiscoveryResult = new Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery();

        return oAuthDiscoveryResult;
    }
    public override void CreateChildren(Humidifier.CredentialBroker.CredentialProviderTypes.OAuthDiscovery result)
    {
        base.CreateChildren(result);

        result.AuthorizationServerMetadata ??= AuthorizationServerMetadataFactory?.Build();
    }

} // End Of Class

public static class InnerCredentialProviderOAuthDiscoveryFactoryExtensions
{
    public static CombinedResult<InnerCredentialProviderOAuthDiscoveryFactory, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata(this InnerCredentialProviderOAuthDiscoveryFactory parentFactory, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null)
    {
        parentFactory.AuthorizationServerMetadataFactory = new InnerCredentialProviderAuthorizationServerMetadataFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AuthorizationServerMetadataFactory);
    }

    public static CombinedResult<InnerCredentialProviderOAuthDiscoveryFactory, T1, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1>(this CombinedResult<InnerCredentialProviderOAuthDiscoveryFactory, T1> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderOAuthDiscoveryFactory, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1>(this CombinedResult<T1, InnerCredentialProviderOAuthDiscoveryFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderOAuthDiscoveryFactory, T1, T2, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1, T2>(this CombinedResult<InnerCredentialProviderOAuthDiscoveryFactory, T1, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderOAuthDiscoveryFactory, T2, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1, T2>(this CombinedResult<T1, InnerCredentialProviderOAuthDiscoveryFactory, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderOAuthDiscoveryFactory, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1, T2>(this CombinedResult<T1, T2, InnerCredentialProviderOAuthDiscoveryFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderOAuthDiscoveryFactory, T1, T2, T3, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1, T2, T3>(this CombinedResult<InnerCredentialProviderOAuthDiscoveryFactory, T1, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderOAuthDiscoveryFactory, T2, T3, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1, T2, T3>(this CombinedResult<T1, InnerCredentialProviderOAuthDiscoveryFactory, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderOAuthDiscoveryFactory, T3, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1, T2, T3>(this CombinedResult<T1, T2, InnerCredentialProviderOAuthDiscoveryFactory, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderOAuthDiscoveryFactory, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCredentialProviderOAuthDiscoveryFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderOAuthDiscoveryFactory, T1, T2, T3, T4, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1, T2, T3, T4>(this CombinedResult<InnerCredentialProviderOAuthDiscoveryFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderOAuthDiscoveryFactory, T2, T3, T4, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1, T2, T3, T4>(this CombinedResult<T1, InnerCredentialProviderOAuthDiscoveryFactory, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderOAuthDiscoveryFactory, T3, T4, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCredentialProviderOAuthDiscoveryFactory, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderOAuthDiscoveryFactory, T4, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCredentialProviderOAuthDiscoveryFactory, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCredentialProviderOAuthDiscoveryFactory, InnerCredentialProviderAuthorizationServerMetadataFactory> WithAuthorizationServerMetadata<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCredentialProviderOAuthDiscoveryFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationServerMetadata(combinedResult.T5, subFactoryAction).T2);
}
