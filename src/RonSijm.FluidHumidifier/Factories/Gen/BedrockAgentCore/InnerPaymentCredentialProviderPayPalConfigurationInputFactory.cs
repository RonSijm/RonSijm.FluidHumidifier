// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerPaymentCredentialProviderPayPalConfigurationInputFactory(Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.PayPalConfigurationInput> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.PayPalConfigurationInput>
{

    internal InnerPaymentCredentialProviderSecretReferenceFactory ClientSecretConfigFactory { get; set; }

    protected override Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.PayPalConfigurationInput Create()
    {
        var payPalConfigurationInputResult = CreatePayPalConfigurationInput();
        factoryAction?.Invoke(payPalConfigurationInputResult);

        return payPalConfigurationInputResult;
    }

    private Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.PayPalConfigurationInput CreatePayPalConfigurationInput()
    {
        var payPalConfigurationInputResult = new Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.PayPalConfigurationInput();

        return payPalConfigurationInputResult;
    }
    public override void CreateChildren(Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.PayPalConfigurationInput result)
    {
        base.CreateChildren(result);

        result.ClientSecretConfig ??= ClientSecretConfigFactory?.Build();
    }

} // End Of Class

public static class InnerPaymentCredentialProviderPayPalConfigurationInputFactoryExtensions
{
    public static CombinedResult<InnerPaymentCredentialProviderPayPalConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig(this InnerPaymentCredentialProviderPayPalConfigurationInputFactory parentFactory, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null)
    {
        parentFactory.ClientSecretConfigFactory = new InnerPaymentCredentialProviderSecretReferenceFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ClientSecretConfigFactory);
    }

    public static CombinedResult<InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T1, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1>(this CombinedResult<InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T1> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1>(this CombinedResult<T1, InnerPaymentCredentialProviderPayPalConfigurationInputFactory> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T1, T2, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1, T2>(this CombinedResult<InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T1, T2> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T2, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1, T2>(this CombinedResult<T1, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T2> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1, T2>(this CombinedResult<T1, T2, InnerPaymentCredentialProviderPayPalConfigurationInputFactory> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T1, T2, T3, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1, T2, T3>(this CombinedResult<InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T1, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T2, T3, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1, T2, T3>(this CombinedResult<T1, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T3, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T3> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerPaymentCredentialProviderPayPalConfigurationInputFactory> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T1, T2, T3, T4, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1, T2, T3, T4>(this CombinedResult<InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T2, T3, T4, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T3, T4, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T4, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, T4> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerPaymentCredentialProviderPayPalConfigurationInputFactory, InnerPaymentCredentialProviderSecretReferenceFactory> WithClientSecretConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerPaymentCredentialProviderPayPalConfigurationInputFactory> combinedResult, Action<Humidifier.BedrockAgentCore.PaymentCredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretConfig(combinedResult.T5, subFactoryAction).T2);
}
