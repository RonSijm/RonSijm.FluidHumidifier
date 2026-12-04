// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class InnerProfileSecretKeyFactory(Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> factoryAction = null) : SubResourceFactory<Humidifier.CloudExtensions.ProfileTypes.SecretKey>
{

    protected override Humidifier.CloudExtensions.ProfileTypes.SecretKey Create()
    {
        var secretKeyResult = CreateSecretKey();
        factoryAction?.Invoke(secretKeyResult);

        return secretKeyResult;
    }

    private Humidifier.CloudExtensions.ProfileTypes.SecretKey CreateSecretKey()
    {
        var secretKeyResult = new Humidifier.CloudExtensions.ProfileTypes.SecretKey();

        return secretKeyResult;
    }

} // End Of Class

public static class InnerProfileSecretKeyFactoryExtensions
{
}
