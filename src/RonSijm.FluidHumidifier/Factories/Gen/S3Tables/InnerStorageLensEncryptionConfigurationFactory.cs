// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3Tables;

public class InnerStorageLensEncryptionConfigurationFactory(Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration>
{

    protected override Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration Create()
    {
        var encryptionConfigurationResult = CreateEncryptionConfiguration();
        factoryAction?.Invoke(encryptionConfigurationResult);

        return encryptionConfigurationResult;
    }

    private Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration CreateEncryptionConfiguration()
    {
        var encryptionConfigurationResult = new Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration();

        return encryptionConfigurationResult;
    }

} // End Of Class

public static class InnerStorageLensEncryptionConfigurationFactoryExtensions
{
}
