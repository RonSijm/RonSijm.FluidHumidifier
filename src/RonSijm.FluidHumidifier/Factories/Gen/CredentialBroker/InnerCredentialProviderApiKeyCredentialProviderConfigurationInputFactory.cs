// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeyCredentialProviderConfigurationInput> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeyCredentialProviderConfigurationInput>
{

    internal InnerCredentialProviderApiKeySecretInputFactory ApiKeySecretInputFactory { get; set; }

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeyCredentialProviderConfigurationInput Create()
    {
        var apiKeyCredentialProviderConfigurationInputResult = CreateApiKeyCredentialProviderConfigurationInput();
        factoryAction?.Invoke(apiKeyCredentialProviderConfigurationInputResult);

        return apiKeyCredentialProviderConfigurationInputResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeyCredentialProviderConfigurationInput CreateApiKeyCredentialProviderConfigurationInput()
    {
        var apiKeyCredentialProviderConfigurationInputResult = new Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeyCredentialProviderConfigurationInput();

        return apiKeyCredentialProviderConfigurationInputResult;
    }
    public override void CreateChildren(Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeyCredentialProviderConfigurationInput result)
    {
        base.CreateChildren(result);

        result.ApiKeySecretInput ??= ApiKeySecretInputFactory?.Build();
    }

} // End Of Class

public static class InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactoryExtensions
{
    public static CombinedResult<InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput(this InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory parentFactory, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null)
    {
        parentFactory.ApiKeySecretInputFactory = new InnerCredentialProviderApiKeySecretInputFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ApiKeySecretInputFactory);
    }

    public static CombinedResult<InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T1, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1>(this CombinedResult<InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T1> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1>(this CombinedResult<T1, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T1, T2, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1, T2>(this CombinedResult<InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T1, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T2, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1, T2>(this CombinedResult<T1, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1, T2>(this CombinedResult<T1, T2, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T1, T2, T3, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1, T2, T3>(this CombinedResult<InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T1, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T2, T3, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1, T2, T3>(this CombinedResult<T1, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T3, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1, T2, T3>(this CombinedResult<T1, T2, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T1, T2, T3, T4, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1, T2, T3, T4>(this CombinedResult<InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T2, T3, T4, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1, T2, T3, T4>(this CombinedResult<T1, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T3, T4, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T4, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory, InnerCredentialProviderApiKeySecretInputFactory> WithApiKeySecretInput<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCredentialProviderApiKeyCredentialProviderConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ApiKeySecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiKeySecretInput(combinedResult.T5, subFactoryAction).T2);
}
