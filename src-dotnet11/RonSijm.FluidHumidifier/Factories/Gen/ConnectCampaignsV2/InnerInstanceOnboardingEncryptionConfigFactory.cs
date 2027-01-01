// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ConnectCampaignsV2;

public class InnerInstanceOnboardingEncryptionConfigFactory(Action<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig> factoryAction = null) : SubResourceFactory<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig>
{

    protected override Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig Create()
    {
        var encryptionConfigResult = CreateEncryptionConfig();
        factoryAction?.Invoke(encryptionConfigResult);

        return encryptionConfigResult;
    }

    private Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig CreateEncryptionConfig()
    {
        var encryptionConfigResult = new Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig();

        return encryptionConfigResult;
    }

} // End Of Class

public static class InnerInstanceOnboardingEncryptionConfigFactoryExtensions
{
}
