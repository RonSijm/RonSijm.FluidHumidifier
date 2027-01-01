// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ObservabilityAdmin;

public class InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory(Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration>
{

    protected override Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration Create()
    {
        var profilesBackupConfigurationResult = CreateProfilesBackupConfiguration();
        factoryAction?.Invoke(profilesBackupConfigurationResult);

        return profilesBackupConfigurationResult;
    }

    private Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration CreateProfilesBackupConfiguration()
    {
        var profilesBackupConfigurationResult = new Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration();

        return profilesBackupConfigurationResult;
    }

} // End Of Class

public static class InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactoryExtensions
{
}
