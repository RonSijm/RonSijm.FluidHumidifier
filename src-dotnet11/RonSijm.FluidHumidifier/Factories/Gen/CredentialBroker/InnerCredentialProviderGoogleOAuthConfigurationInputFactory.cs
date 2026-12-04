// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderGoogleOAuthConfigurationInputFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.GoogleOAuthConfigurationInput> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.GoogleOAuthConfigurationInput>
{

    internal InnerCredentialProviderClientAuthenticationConfigurationInputFactory ClientAuthenticationConfigurationFactory { get; set; }

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.GoogleOAuthConfigurationInput Create()
    {
        var googleOAuthConfigurationInputResult = CreateGoogleOAuthConfigurationInput();
        factoryAction?.Invoke(googleOAuthConfigurationInputResult);

        return googleOAuthConfigurationInputResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.GoogleOAuthConfigurationInput CreateGoogleOAuthConfigurationInput()
    {
        var googleOAuthConfigurationInputResult = new Humidifier.CredentialBroker.CredentialProviderTypes.GoogleOAuthConfigurationInput();

        return googleOAuthConfigurationInputResult;
    }
    public override void CreateChildren(Humidifier.CredentialBroker.CredentialProviderTypes.GoogleOAuthConfigurationInput result)
    {
        base.CreateChildren(result);

        result.ClientAuthenticationConfiguration ??= ClientAuthenticationConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerCredentialProviderGoogleOAuthConfigurationInputFactoryExtensions
{
    public static CombinedResult<InnerCredentialProviderGoogleOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration(this InnerCredentialProviderGoogleOAuthConfigurationInputFactory parentFactory, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null)
    {
        parentFactory.ClientAuthenticationConfigurationFactory = new InnerCredentialProviderClientAuthenticationConfigurationInputFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ClientAuthenticationConfigurationFactory);
    }

    public static CombinedResult<InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T1, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1>(this CombinedResult<InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T1> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1>(this CombinedResult<T1, InnerCredentialProviderGoogleOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T1, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T1, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<T1, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerCredentialProviderGoogleOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T1, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T1, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCredentialProviderGoogleOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T1, T2, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T2, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCredentialProviderGoogleOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCredentialProviderGoogleOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T5, subFactoryAction).T2);
}
