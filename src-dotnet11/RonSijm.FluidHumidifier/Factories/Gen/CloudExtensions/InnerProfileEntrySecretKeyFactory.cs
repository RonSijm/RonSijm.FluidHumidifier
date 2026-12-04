// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class InnerProfileEntrySecretKeyFactory(Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> factoryAction = null) : SubResourceFactory<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey>
{

    protected override Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey Create()
    {
        var secretKeyResult = CreateSecretKey();
        factoryAction?.Invoke(secretKeyResult);

        return secretKeyResult;
    }

    private Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey CreateSecretKey()
    {
        var secretKeyResult = new Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey();

        return secretKeyResult;
    }

} // End Of Class

public static class InnerProfileEntrySecretKeyFactoryExtensions
{
}
