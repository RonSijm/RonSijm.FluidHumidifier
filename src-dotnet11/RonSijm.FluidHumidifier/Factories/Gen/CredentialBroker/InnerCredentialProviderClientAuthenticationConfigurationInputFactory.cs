// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderClientAuthenticationConfigurationInputFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput>
{

    internal InnerCredentialProviderClientSecretInputFactory ClientSecretFactory { get; set; }

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput Create()
    {
        var clientAuthenticationConfigurationInputResult = CreateClientAuthenticationConfigurationInput();
        factoryAction?.Invoke(clientAuthenticationConfigurationInputResult);

        return clientAuthenticationConfigurationInputResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput CreateClientAuthenticationConfigurationInput()
    {
        var clientAuthenticationConfigurationInputResult = new Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput();

        return clientAuthenticationConfigurationInputResult;
    }
    public override void CreateChildren(Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput result)
    {
        base.CreateChildren(result);

        result.ClientSecret ??= ClientSecretFactory?.Build();
    }

} // End Of Class

public static class InnerCredentialProviderClientAuthenticationConfigurationInputFactoryExtensions
{
    public static CombinedResult<InnerCredentialProviderClientAuthenticationConfigurationInputFactory, InnerCredentialProviderClientSecretInputFactory> WithClientSecret(this InnerCredentialProviderClientAuthenticationConfigurationInputFactory parentFactory, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null)
    {
        parentFactory.ClientSecretFactory = new InnerCredentialProviderClientSecretInputFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ClientSecretFactory);
    }

    public static CombinedResult<InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T1, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1>(this CombinedResult<InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T1> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientSecret(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1>(this CombinedResult<T1, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientSecret(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T1, T2, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1, T2>(this CombinedResult<InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T1, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientSecret(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T2, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1, T2>(this CombinedResult<T1, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientSecret(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1, T2>(this CombinedResult<T1, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientSecret(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T1, T2, T3, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1, T2, T3>(this CombinedResult<InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T1, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecret(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T2, T3, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1, T2, T3>(this CombinedResult<T1, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecret(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T3, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1, T2, T3>(this CombinedResult<T1, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecret(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecret(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T1, T2, T3, T4, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1, T2, T3, T4>(this CombinedResult<InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecret(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T2, T3, T4, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1, T2, T3, T4>(this CombinedResult<T1, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecret(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T3, T4, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecret(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T4, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecret(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory, InnerCredentialProviderClientSecretInputFactory> WithClientSecret<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecret(combinedResult.T5, subFactoryAction).T2);
}
