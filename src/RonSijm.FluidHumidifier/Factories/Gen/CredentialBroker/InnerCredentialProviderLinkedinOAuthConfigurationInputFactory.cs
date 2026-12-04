// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderLinkedinOAuthConfigurationInputFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.LinkedinOAuthConfigurationInput> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.LinkedinOAuthConfigurationInput>
{

    internal InnerCredentialProviderClientAuthenticationConfigurationInputFactory ClientAuthenticationConfigurationFactory { get; set; }

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.LinkedinOAuthConfigurationInput Create()
    {
        var linkedinOAuthConfigurationInputResult = CreateLinkedinOAuthConfigurationInput();
        factoryAction?.Invoke(linkedinOAuthConfigurationInputResult);

        return linkedinOAuthConfigurationInputResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.LinkedinOAuthConfigurationInput CreateLinkedinOAuthConfigurationInput()
    {
        var linkedinOAuthConfigurationInputResult = new Humidifier.CredentialBroker.CredentialProviderTypes.LinkedinOAuthConfigurationInput();

        return linkedinOAuthConfigurationInputResult;
    }
    public override void CreateChildren(Humidifier.CredentialBroker.CredentialProviderTypes.LinkedinOAuthConfigurationInput result)
    {
        base.CreateChildren(result);

        result.ClientAuthenticationConfiguration ??= ClientAuthenticationConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerCredentialProviderLinkedinOAuthConfigurationInputFactoryExtensions
{
    public static CombinedResult<InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration(this InnerCredentialProviderLinkedinOAuthConfigurationInputFactory parentFactory, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null)
    {
        parentFactory.ClientAuthenticationConfigurationFactory = new InnerCredentialProviderClientAuthenticationConfigurationInputFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ClientAuthenticationConfigurationFactory);
    }

    public static CombinedResult<InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T1, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1>(this CombinedResult<InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T1> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1>(this CombinedResult<T1, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T1, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T1, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<T1, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T1, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T1, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T1, T2, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T2, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCredentialProviderLinkedinOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T5, subFactoryAction).T2);
}
