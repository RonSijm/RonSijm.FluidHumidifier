// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerPaymentCredentialProviderStripeConfigurationInputFactory(Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.StripeConfigurationInput> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.StripeConfigurationInput>
{

    internal InnerPaymentCredentialProviderSecretReferenceFactory RestrictedKeyConfigFactory { get; set; }

    protected override Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.StripeConfigurationInput Create()
    {
        var stripeConfigurationInputResult = CreateStripeConfigurationInput();
        factoryAction?.Invoke(stripeConfigurationInputResult);

        return stripeConfigurationInputResult;
    }

    private Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.StripeConfigurationInput CreateStripeConfigurationInput()
    {
        var stripeConfigurationInputResult = new Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.StripeConfigurationInput();

        return stripeConfigurationInputResult;
    }
    public override void CreateChildren(Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.StripeConfigurationInput result)
    {
        base.CreateChildren(result);

        result.RestrictedKeyConfig ??= RestrictedKeyConfigFactory?.Build();
    }

} // End Of Class

public static class InnerPaymentCredentialProviderStripeConfigurationInputFactoryExtensions
{
    public static CombinedResult<InnerPaymentCredentialProviderStripeConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig(this InnerPaymentCredentialProviderStripeConfigurationInputFactory parentFactory, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null)
    {
        parentFactory.RestrictedKeyConfigFactory = new InnerPaymentCredentialProviderSecretReferenceFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.RestrictedKeyConfigFactory);
    }

    public static CombinedResult<InnerPaymentCredentialProviderStripeConfigurationInputFactory, T1, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1>(this CombinedResult<InnerPaymentCredentialProviderStripeConfigurationInputFactory, T1> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPaymentCredentialProviderStripeConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1>(this CombinedResult<T1, InnerPaymentCredentialProviderStripeConfigurationInputFactory> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerPaymentCredentialProviderStripeConfigurationInputFactory, T1, T2, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1, T2>(this CombinedResult<InnerPaymentCredentialProviderStripeConfigurationInputFactory, T1, T2> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPaymentCredentialProviderStripeConfigurationInputFactory, T2, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1, T2>(this CombinedResult<T1, InnerPaymentCredentialProviderStripeConfigurationInputFactory, T2> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPaymentCredentialProviderStripeConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1, T2>(this CombinedResult<T1, T2, InnerPaymentCredentialProviderStripeConfigurationInputFactory> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerPaymentCredentialProviderStripeConfigurationInputFactory, T1, T2, T3, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1, T2, T3>(this CombinedResult<InnerPaymentCredentialProviderStripeConfigurationInputFactory, T1, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPaymentCredentialProviderStripeConfigurationInputFactory, T2, T3, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1, T2, T3>(this CombinedResult<T1, InnerPaymentCredentialProviderStripeConfigurationInputFactory, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPaymentCredentialProviderStripeConfigurationInputFactory, T3, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerPaymentCredentialProviderStripeConfigurationInputFactory, T3> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPaymentCredentialProviderStripeConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerPaymentCredentialProviderStripeConfigurationInputFactory> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerPaymentCredentialProviderStripeConfigurationInputFactory, T1, T2, T3, T4, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1, T2, T3, T4>(this CombinedResult<InnerPaymentCredentialProviderStripeConfigurationInputFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPaymentCredentialProviderStripeConfigurationInputFactory, T2, T3, T4, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerPaymentCredentialProviderStripeConfigurationInputFactory, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPaymentCredentialProviderStripeConfigurationInputFactory, T3, T4, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerPaymentCredentialProviderStripeConfigurationInputFactory, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPaymentCredentialProviderStripeConfigurationInputFactory, T4, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerPaymentCredentialProviderStripeConfigurationInputFactory, T4> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerPaymentCredentialProviderStripeConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithRestrictedKeyConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerPaymentCredentialProviderStripeConfigurationInputFactory> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRestrictedKeyConfig(combinedResult.T5, subFactoryAction).T2);
}
