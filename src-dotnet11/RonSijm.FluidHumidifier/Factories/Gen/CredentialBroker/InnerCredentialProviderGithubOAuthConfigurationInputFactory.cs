// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderGithubOAuthConfigurationInputFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.GithubOAuthConfigurationInput> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.GithubOAuthConfigurationInput>
{

    internal InnerCredentialProviderClientAuthenticationConfigurationInputFactory ClientAuthenticationConfigurationFactory { get; set; }

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.GithubOAuthConfigurationInput Create()
    {
        var githubOAuthConfigurationInputResult = CreateGithubOAuthConfigurationInput();
        factoryAction?.Invoke(githubOAuthConfigurationInputResult);

        return githubOAuthConfigurationInputResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.GithubOAuthConfigurationInput CreateGithubOAuthConfigurationInput()
    {
        var githubOAuthConfigurationInputResult = new Humidifier.CredentialBroker.CredentialProviderTypes.GithubOAuthConfigurationInput();

        return githubOAuthConfigurationInputResult;
    }
    public override void CreateChildren(Humidifier.CredentialBroker.CredentialProviderTypes.GithubOAuthConfigurationInput result)
    {
        base.CreateChildren(result);

        result.ClientAuthenticationConfiguration ??= ClientAuthenticationConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerCredentialProviderGithubOAuthConfigurationInputFactoryExtensions
{
    public static CombinedResult<InnerCredentialProviderGithubOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration(this InnerCredentialProviderGithubOAuthConfigurationInputFactory parentFactory, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null)
    {
        parentFactory.ClientAuthenticationConfigurationFactory = new InnerCredentialProviderClientAuthenticationConfigurationInputFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ClientAuthenticationConfigurationFactory);
    }

    public static CombinedResult<InnerCredentialProviderGithubOAuthConfigurationInputFactory, T1, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1>(this CombinedResult<InnerCredentialProviderGithubOAuthConfigurationInputFactory, T1> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderGithubOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1>(this CombinedResult<T1, InnerCredentialProviderGithubOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderGithubOAuthConfigurationInputFactory, T1, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<InnerCredentialProviderGithubOAuthConfigurationInputFactory, T1, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderGithubOAuthConfigurationInputFactory, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<T1, InnerCredentialProviderGithubOAuthConfigurationInputFactory, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderGithubOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerCredentialProviderGithubOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderGithubOAuthConfigurationInputFactory, T1, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<InnerCredentialProviderGithubOAuthConfigurationInputFactory, T1, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderGithubOAuthConfigurationInputFactory, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerCredentialProviderGithubOAuthConfigurationInputFactory, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderGithubOAuthConfigurationInputFactory, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerCredentialProviderGithubOAuthConfigurationInputFactory, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderGithubOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCredentialProviderGithubOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderGithubOAuthConfigurationInputFactory, T1, T2, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerCredentialProviderGithubOAuthConfigurationInputFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderGithubOAuthConfigurationInputFactory, T2, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerCredentialProviderGithubOAuthConfigurationInputFactory, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderGithubOAuthConfigurationInputFactory, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCredentialProviderGithubOAuthConfigurationInputFactory, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderGithubOAuthConfigurationInputFactory, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCredentialProviderGithubOAuthConfigurationInputFactory, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCredentialProviderGithubOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCredentialProviderGithubOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T5, subFactoryAction).T2);
}
