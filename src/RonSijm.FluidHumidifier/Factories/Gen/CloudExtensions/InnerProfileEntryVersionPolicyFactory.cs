// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class InnerProfileEntryVersionPolicyFactory(Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> factoryAction = null) : SubResourceFactory<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy>
{

    protected override Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy Create()
    {
        var versionPolicyResult = CreateVersionPolicy();
        factoryAction?.Invoke(versionPolicyResult);

        return versionPolicyResult;
    }

    private Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy CreateVersionPolicy()
    {
        var versionPolicyResult = new Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy();

        return versionPolicyResult;
    }

} // End Of Class

public static class InnerProfileEntryVersionPolicyFactoryExtensions
{
}
