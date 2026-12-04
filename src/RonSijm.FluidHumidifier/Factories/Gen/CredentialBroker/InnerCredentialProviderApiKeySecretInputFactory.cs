// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderApiKeySecretInputFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput>
{

    internal InnerCredentialProviderSecretReferenceFactory ApiKeySecretReferenceFactory { get; set; }

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput Create()
    {
        var apiKeySecretInputResult = CreateApiKeySecretInput();
        factoryAction?.Invoke(apiKeySecretInputResult);

        return apiKeySecretInputResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput CreateApiKeySecretInput()
    {
        var apiKeySecretInputResult = new Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput();

        return apiKeySecretInputResult;
    }
    public override void CreateChildren(Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput result)
    {
        base.CreateChildren(result);

        result.ApiKeySecretReference ??= ApiKeySecretReferenceFactory?.Build();
    }

} // End Of Class

public static class InnerCredentialProviderApiKeySecretInputFactoryExtensions
{
    public static CombinedResult<InnerCredentialProviderApiKeySecretInputFactory, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference(this InnerCredentialProviderApiKeySecretInputFactory parentFactory, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null)
    {
        parentFactory.ApiKeySecretReferenceFactory = new InnerCredentialProviderSecretReferenceFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ApiKeySecretReferenceFactory);
    }

    public static CombinedResult<InnerCredentialProviderApiKeySecretInputFactory, T1, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1>(this CombinedResult<InnerCredentialProviderApiKeySecretInputFactory, T1> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderApiKeySecretInputFactory, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1>(this CombinedResult<T1, InnerCredentialProviderApiKeySecretInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderApiKeySecretInputFactory, T1, T2, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1, T2>(this CombinedResult<InnerCredentialProviderApiKeySecretInputFactory, T1, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderApiKeySecretInputFactory, T2, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1, T2>(this CombinedResult<T1, InnerCredentialProviderApiKeySecretInputFactory, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderApiKeySecretInputFactory, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1, T2>(this CombinedResult<T1, T2, InnerCredentialProviderApiKeySecretInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderApiKeySecretInputFactory, T1, T2, T3, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1, T2, T3>(this CombinedResult<InnerCredentialProviderApiKeySecretInputFactory, T1, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderApiKeySecretInputFactory, T2, T3, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1, T2, T3>(this CombinedResult<T1, InnerCredentialProviderApiKeySecretInputFactory, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderApiKeySecretInputFactory, T3, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1, T2, T3>(this CombinedResult<T1, T2, InnerCredentialProviderApiKeySecretInputFactory, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderApiKeySecretInputFactory, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCredentialProviderApiKeySecretInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderApiKeySecretInputFactory, T1, T2, T3, T4, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1, T2, T3, T4>(this CombinedResult<InnerCredentialProviderApiKeySecretInputFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderApiKeySecretInputFactory, T2, T3, T4, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1, T2, T3, T4>(this CombinedResult<T1, InnerCredentialProviderApiKeySecretInputFactory, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderApiKeySecretInputFactory, T3, T4, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCredentialProviderApiKeySecretInputFactory, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderApiKeySecretInputFactory, T4, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCredentialProviderApiKeySecretInputFactory, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCredentialProviderApiKeySecretInputFactory, InnerCredentialProviderSecretReferenceFactory> WithApiKeySecretReference<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCredentialProviderApiKeySecretInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretReference(combinedResult.T5, subFactoryAction).T2);
}
