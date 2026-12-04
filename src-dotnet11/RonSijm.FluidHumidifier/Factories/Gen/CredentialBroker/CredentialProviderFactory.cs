// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class CredentialProviderFactory(string resourceName = null, Action<Humidifier.CredentialBroker.CredentialProvider> factoryAction = null) : ResourceFactory<Humidifier.CredentialBroker.CredentialProvider>(resourceName)
{

    internal InnerCredentialProviderCredentialProviderConfigurationInputFactory ProviderConfigurationInputFactory { get; set; }

    protected override Humidifier.CredentialBroker.CredentialProvider Create()
    {
        var credentialProviderResult = CreateCredentialProvider();
        factoryAction?.Invoke(credentialProviderResult);

        return credentialProviderResult;
    }

    private Humidifier.CredentialBroker.CredentialProvider CreateCredentialProvider()
    {
        var credentialProviderResult = new Humidifier.CredentialBroker.CredentialProvider
        {
            GivenName = InputResourceName,
        };

        return credentialProviderResult;
    }
    public override void CreateChildren(Humidifier.CredentialBroker.CredentialProvider result)
    {
        base.CreateChildren(result);

        result.ProviderConfigurationInput ??= ProviderConfigurationInputFactory?.Build();
    }

} // End Of Class

public static class CredentialProviderFactoryExtensions
{
    public static CombinedResult<CredentialProviderFactory, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput(this CredentialProviderFactory parentFactory, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null)
    {
        parentFactory.ProviderConfigurationInputFactory = new InnerCredentialProviderCredentialProviderConfigurationInputFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ProviderConfigurationInputFactory);
    }

    public static CombinedResult<CredentialProviderFactory, T1, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1>(this CombinedResult<CredentialProviderFactory, T1> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, CredentialProviderFactory, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1>(this CombinedResult<T1, CredentialProviderFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<CredentialProviderFactory, T1, T2, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1, T2>(this CombinedResult<CredentialProviderFactory, T1, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, CredentialProviderFactory, T2, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1, T2>(this CombinedResult<T1, CredentialProviderFactory, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, CredentialProviderFactory, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1, T2>(this CombinedResult<T1, T2, CredentialProviderFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<CredentialProviderFactory, T1, T2, T3, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1, T2, T3>(this CombinedResult<CredentialProviderFactory, T1, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, CredentialProviderFactory, T2, T3, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1, T2, T3>(this CombinedResult<T1, CredentialProviderFactory, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, CredentialProviderFactory, T3, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1, T2, T3>(this CombinedResult<T1, T2, CredentialProviderFactory, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, CredentialProviderFactory, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1, T2, T3>(this CombinedResult<T1, T2, T3, CredentialProviderFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<CredentialProviderFactory, T1, T2, T3, T4, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1, T2, T3, T4>(this CombinedResult<CredentialProviderFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, CredentialProviderFactory, T2, T3, T4, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1, T2, T3, T4>(this CombinedResult<T1, CredentialProviderFactory, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, CredentialProviderFactory, T3, T4, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1, T2, T3, T4>(this CombinedResult<T1, T2, CredentialProviderFactory, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, CredentialProviderFactory, T4, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, CredentialProviderFactory, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, CredentialProviderFactory, InnerCredentialProviderCredentialProviderConfigurationInputFactory> WithProviderConfigurationInput<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, CredentialProviderFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CredentialProviderConfigurationInput> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfigurationInput(combinedResult.T5, subFactoryAction).T2);
}
