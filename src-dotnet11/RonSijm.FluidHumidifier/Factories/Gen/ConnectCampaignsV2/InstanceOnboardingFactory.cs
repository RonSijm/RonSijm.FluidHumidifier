// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ConnectCampaignsV2;

public class InstanceOnboardingFactory(string resourceName = null, Action<Humidifier.ConnectCampaignsV2.InstanceOnboarding> factoryAction = null) : ResourceFactory<Humidifier.ConnectCampaignsV2.InstanceOnboarding>(resourceName)
{

    internal InnerInstanceOnboardingEncryptionConfigFactory EncryptionConfigFactory { get; set; }

    protected override Humidifier.ConnectCampaignsV2.InstanceOnboarding Create()
    {
        var instanceOnboardingResult = CreateInstanceOnboarding();
        factoryAction?.Invoke(instanceOnboardingResult);

        return instanceOnboardingResult;
    }

    private Humidifier.ConnectCampaignsV2.InstanceOnboarding CreateInstanceOnboarding()
    {
        var instanceOnboardingResult = new Humidifier.ConnectCampaignsV2.InstanceOnboarding
        {
            GivenName = InputResourceName,
        };

        return instanceOnboardingResult;
    }
    public override void CreateChildren(Humidifier.ConnectCampaignsV2.InstanceOnboarding result)
    {
        base.CreateChildren(result);

        result.EncryptionConfig ??= EncryptionConfigFactory?.Build();
    }

} // End Of Class

public static class InstanceOnboardingFactoryExtensions
{
    public static CombinedResult<InstanceOnboardingFactory, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig(this InstanceOnboardingFactory parentFactory, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null)
    {
        parentFactory.EncryptionConfigFactory = new InnerInstanceOnboardingEncryptionConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.EncryptionConfigFactory);
    }

    public static CombinedResult<InstanceOnboardingFactory, T1, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1>(this CombinedResult<InstanceOnboardingFactory, T1> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InstanceOnboardingFactory, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1>(this CombinedResult<T1, InstanceOnboardingFactory> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InstanceOnboardingFactory, T1, T2, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1, T2>(this CombinedResult<InstanceOnboardingFactory, T1, T2> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InstanceOnboardingFactory, T2, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1, T2>(this CombinedResult<T1, InstanceOnboardingFactory, T2> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InstanceOnboardingFactory, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1, T2>(this CombinedResult<T1, T2, InstanceOnboardingFactory> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InstanceOnboardingFactory, T1, T2, T3, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1, T2, T3>(this CombinedResult<InstanceOnboardingFactory, T1, T2, T3> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InstanceOnboardingFactory, T2, T3, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1, T2, T3>(this CombinedResult<T1, InstanceOnboardingFactory, T2, T3> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InstanceOnboardingFactory, T3, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1, T2, T3>(this CombinedResult<T1, T2, InstanceOnboardingFactory, T3> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InstanceOnboardingFactory, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InstanceOnboardingFactory> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InstanceOnboardingFactory, T1, T2, T3, T4, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1, T2, T3, T4>(this CombinedResult<InstanceOnboardingFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InstanceOnboardingFactory, T2, T3, T4, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1, T2, T3, T4>(this CombinedResult<T1, InstanceOnboardingFactory, T2, T3, T4> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InstanceOnboardingFactory, T3, T4, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InstanceOnboardingFactory, T3, T4> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InstanceOnboardingFactory, T4, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InstanceOnboardingFactory, T4> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InstanceOnboardingFactory, InnerInstanceOnboardingEncryptionConfigFactory> WithEncryptionConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InstanceOnboardingFactory> combinedResult, Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfig(combinedResult.T5, subFactoryAction).T2);
}
