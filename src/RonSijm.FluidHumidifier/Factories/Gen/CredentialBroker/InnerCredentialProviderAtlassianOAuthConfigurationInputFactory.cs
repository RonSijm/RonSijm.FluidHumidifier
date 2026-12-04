// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderAtlassianOAuthConfigurationInputFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.AtlassianOAuthConfigurationInput> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.AtlassianOAuthConfigurationInput>
{

    internal InnerCredentialProviderClientAuthenticationConfigurationInputFactory ClientAuthenticationConfigurationFactory { get; set; }

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.AtlassianOAuthConfigurationInput Create()
    {
        var atlassianOAuthConfigurationInputResult = CreateAtlassianOAuthConfigurationInput();
        factoryAction?.Invoke(atlassianOAuthConfigurationInputResult);

        return atlassianOAuthConfigurationInputResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.AtlassianOAuthConfigurationInput CreateAtlassianOAuthConfigurationInput()
    {
        var atlassianOAuthConfigurationInputResult = new Humidifier.CredentialBroker.CredentialProviderTypes.AtlassianOAuthConfigurationInput();

        return atlassianOAuthConfigurationInputResult;
    }
    public override void CreateChildren(Humidifier.CredentialBroker.CredentialProviderTypes.AtlassianOAuthConfigurationInput result)
    {
        base.CreateChildren(result);

        result.ClientAuthenticationConfiguration ??= ClientAuthenticationConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerCredentialProviderAtlassianOAuthConfigurationInputFactoryExtensions
{
    public static CombinedResult<InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration(this InnerCredentialProviderAtlassianOAuthConfigurationInputFactory parentFactory, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null)
    {
        parentFactory.ClientAuthenticationConfigurationFactory = new InnerCredentialProviderClientAuthenticationConfigurationInputFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ClientAuthenticationConfigurationFactory);
    }

    public static CombinedResult<InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T1, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1>(this CombinedResult<InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T1> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1>(this CombinedResult<T1, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T1, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T1, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T2, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<T1, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T1, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T1, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T2, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T3, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T1, T2, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T2, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T3, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T4, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory, InnerCredentialProviderClientAuthenticationConfigurationInputFactory> WithClientAuthenticationConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCredentialProviderAtlassianOAuthConfigurationInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientAuthenticationConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientAuthenticationConfiguration(combinedResult.T5, subFactoryAction).T2);
}
