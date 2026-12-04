// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderSlackOAuthConfigurationInputFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.SlackOAuthConfigurationInput> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.SlackOAuthConfigurationInput>
{

    internal InnerCredentialProviderClientAuthenticationConfigurationInputFactory ClientAuthenticationConfigurationFactory { get; set; }

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.SlackOAuthConfigurationInput Create()
    {
        var slackOAuthConfigurationInputResult = CreateSlackOAuthConfigurationInput();
        factoryAction?.Invoke(slackOAuthConfigurationInputResult);

        return slackOAuthConfigurationInputResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.SlackOAuthConfigurationInput CreateSlackOAuthConfigurationInput()
    {
        var slackOAuthConfigurationInputResult = new Humidifier.CredentialBroker.CredentialProviderTypes.SlackOAuthConfigurationInput();

        return slackOAuthConfigurationInputResult;
    }
    public override void CreateChildren(Humidifier.CredentialBroker.CredentialProviderTypes.SlackOAuthConfigurationInput result)
    {
        base.CreateChildren(result);

        result.ClientAuthenticationConfiguration ??= ClientAuthenticationConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerCredentialProviderSlackOAuthConfigurationInputFactoryExtensions
{
    public static CombinedResult<InnerCredentialProviderSlackOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration(this InnerCredentialProviderSlackOAuthConfigurationInputFactory parentFactory, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null)
    {
        parentFactory.ClientAuthenticationConfigurationFactory = new InnerCredentialProviderClientAuthenticationConfigurationInputFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ClientAuthenticationConfigurationFactory);
    }

    public static CombinedResult<InnerCredentialProviderSlackOAuthConfigurationInputFactory, T1, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1>(this CombinedResult<InnerCredentialProviderSlackOAuthConfigurationInputFactory, T1> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderSlackOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1>(this CombinedResult<T1, InnerCredentialProviderSlackOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderSlackOAuthConfigurationInputFactory, T1, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<InnerCredentialProviderSlackOAuthConfigurationInputFactory, T1, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderSlackOAuthConfigurationInputFactory, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<T1, InnerCredentialProviderSlackOAuthConfigurationInputFactory, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderSlackOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerCredentialProviderSlackOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderSlackOAuthConfigurationInputFactory, T1, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<InnerCredentialProviderSlackOAuthConfigurationInputFactory, T1, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderSlackOAuthConfigurationInputFactory, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerCredentialProviderSlackOAuthConfigurationInputFactory, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderSlackOAuthConfigurationInputFactory, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerCredentialProviderSlackOAuthConfigurationInputFactory, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderSlackOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCredentialProviderSlackOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderSlackOAuthConfigurationInputFactory, T1, T2, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerCredentialProviderSlackOAuthConfigurationInputFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderSlackOAuthConfigurationInputFactory, T2, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerCredentialProviderSlackOAuthConfigurationInputFactory, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderSlackOAuthConfigurationInputFactory, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCredentialProviderSlackOAuthConfigurationInputFactory, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderSlackOAuthConfigurationInputFactory, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCredentialProviderSlackOAuthConfigurationInputFactory, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCredentialProviderSlackOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCredentialProviderSlackOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T5, subFactoryAction).T2);
}
