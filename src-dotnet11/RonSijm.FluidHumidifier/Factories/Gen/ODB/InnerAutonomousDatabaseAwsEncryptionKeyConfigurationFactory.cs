// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration>
{

    protected override Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration Create()
    {
        var awsEncryptionKeyConfigurationResult = CreateAwsEncryptionKeyConfiguration();
        factoryAction?.Invoke(awsEncryptionKeyConfigurationResult);

        return awsEncryptionKeyConfigurationResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration CreateAwsEncryptionKeyConfiguration()
    {
        var awsEncryptionKeyConfigurationResult = new Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration();

        return awsEncryptionKeyConfigurationResult;
    }

} // End Of Class

public static class InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactoryExtensions
{
}
