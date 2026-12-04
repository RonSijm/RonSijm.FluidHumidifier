// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory(Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.AmazonPayConfigurationInput> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.AmazonPayConfigurationInput>
{

    internal InnerPaymentCredentialProviderSecretReferenceFactory AuthorizationTokenConfigFactory { get; set; }

    protected override Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.AmazonPayConfigurationInput Create()
    {
        var amazonPayConfigurationInputResult = CreateAmazonPayConfigurationInput();
        factoryAction?.Invoke(amazonPayConfigurationInputResult);

        return amazonPayConfigurationInputResult;
    }

    private Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.AmazonPayConfigurationInput CreateAmazonPayConfigurationInput()
    {
        var amazonPayConfigurationInputResult = new Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.AmazonPayConfigurationInput();

        return amazonPayConfigurationInputResult;
    }
    public override void CreateChildren(Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.AmazonPayConfigurationInput result)
    {
        base.CreateChildren(result);

        result.AuthorizationTokenConfig ??= AuthorizationTokenConfigFactory?.Build();
    }

} // End Of Class

public static class InnerPaymentCredentialProviderAmazonPayConfigurationInputFactoryExtensions
{
    public static CombinedResult<InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig(this InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory parentFactory, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null)
    {
        parentFactory.AuthorizationTokenConfigFactory = new InnerPaymentCredentialProviderSecretReferenceFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AuthorizationTokenConfigFactory);
    }

    public static CombinedResult<InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T1, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1>(this CombinedResult<InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T1> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1>(this CombinedResult<T1, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T1, T2, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1, T2>(this CombinedResult<InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T1, T2> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T2, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1, T2>(this CombinedResult<T1, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T2> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1, T2>(this CombinedResult<T1, T2, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T1, T2, T3, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1, T2, T3>(this CombinedResult<InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T1, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T2, T3, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1, T2, T3>(this CombinedResult<T1, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T3, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T3> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T1, T2, T3, T4, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1, T2, T3, T4>(this CombinedResult<InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T2, T3, T4, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T3, T4, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T4, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, T4> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithAuthorizationTokenConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerPaymentCredentialProviderAmazonPayConfigurationInputFactory> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthorizationTokenConfig(combinedResult.T5, subFactoryAction).T2);
}
