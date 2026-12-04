// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.OpenSearchMemory;

public class InnerSpaceEncryptionConfigurationFactory(Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration>
{

    protected override Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration Create()
    {
        var encryptionConfigurationResult = CreateEncryptionConfiguration();
        factoryAction?.Invoke(encryptionConfigurationResult);

        return encryptionConfigurationResult;
    }

    private Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration CreateEncryptionConfiguration()
    {
        var encryptionConfigurationResult = new Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration();

        return encryptionConfigurationResult;
    }

} // End Of Class

public static class InnerSpaceEncryptionConfigurationFactoryExtensions
{
}
